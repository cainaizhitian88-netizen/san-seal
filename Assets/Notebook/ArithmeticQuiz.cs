using System;
using System.Collections.Generic;
using System.Globalization;

internal enum QuizDifficulty { Easy, Standard, Hard }

internal sealed class ArithmeticQuestion
{
    public string Expression { get; }
    public string[] Choices { get; }
    public int CorrectIndex { get; }

    public ArithmeticQuestion(string expression, string correct, string firstDistractor, string secondDistractor, Random random)
    {
        Expression = expression;
        Choices = new[] { correct, firstDistractor, secondDistractor };
        for (int i = Choices.Length - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (Choices[i], Choices[j]) = (Choices[j], Choices[i]);
        }
        CorrectIndex = Array.IndexOf(Choices, correct);
    }
}

internal sealed class ArithmeticQuiz
{
    public const int QuestionCount = 5;
    public const int GradeCount = 6;
    public const int DifficultyCount = 3;

    private static readonly string[] DifficultyNames = { "やさしい", "ふつう", "むずかしい" };
    private static readonly string[,] Topics =
    {
        { "10までの たしざん", "くり上がりの たしざん", "くり下がりの ひきざん" },
        { "2けたの たし算", "くり下がりのある ひき算", "かけ算の九九" },
        { "2けた×1けたの かけ算", "わり切れる わり算", "あまりのある わり算" },
        { "2けたの数でわる わり算", "小数のたし算", "かっこを使う計算" },
        { "小数のかけ算", "小数のわり算", "分母がちがう分数のたし算" },
        { "分数×整数のふくしゅう", "分数×分数のかけ算", "分数÷分数のわり算" }
    };

    private readonly ArithmeticQuestion[] questions = new ArithmeticQuestion[QuestionCount];
    private int currentIndex;

    public int QuestionNumber => currentIndex + 1;
    public int CorrectCount { get; private set; }
    public bool Answered => CorrectCount > currentIndex;
    public bool Complete => CorrectCount == QuestionCount;
    public ArithmeticQuestion Current => questions[currentIndex];

    public ArithmeticQuiz(int grade, QuizDifficulty difficulty, Random random)
    {
        if (grade < 1 || grade > GradeCount)
            throw new ArgumentOutOfRangeException(nameof(grade));
        if ((int)difficulty < 0 || (int)difficulty >= DifficultyCount)
            throw new ArgumentOutOfRangeException(nameof(difficulty));

        // 5問の中で、同じ式が続いたり繰り返されたりしないようにする。
        var usedExpressions = new HashSet<string>();
        for (int i = 0; i < questions.Length; i++)
        {
            ArithmeticQuestion next;
            do
                next = MakeQuestion(grade, difficulty, random);
            while (!usedExpressions.Add(next.Expression));
            questions[i] = next;
        }
    }

    public static string DifficultyName(QuizDifficulty difficulty) => DifficultyNames[(int)difficulty];
    public static string Topic(int grade, QuizDifficulty difficulty) => Topics[grade - 1, (int)difficulty];

    public bool TryAnswer(int option)
    {
        if (Answered || option != Current.CorrectIndex)
            return false;

        CorrectCount++;
        return true;
    }

    public void Advance()
    {
        if (Answered && !Complete)
            currentIndex++;
    }

    private static ArithmeticQuestion MakeQuestion(int grade, QuizDifficulty difficulty, Random rng)
    {
        return grade switch
        {
            1 => FirstGrade(difficulty, rng),
            2 => SecondGrade(difficulty, rng),
            3 => ThirdGrade(difficulty, rng),
            4 => FourthGrade(difficulty, rng),
            5 => FifthGrade(difficulty, rng),
            _ => SixthGrade(difficulty, rng)
        };
    }

    private static ArithmeticQuestion FirstGrade(QuizDifficulty difficulty, Random rng)
    {
        if (difficulty == QuizDifficulty.Easy)
        {
            int a = rng.Next(1, 10);
            int b = rng.Next(1, 11 - a);
            return Numbers($"{a} ＋ {b}", a + b, 1, rng);
        }
        if (difficulty == QuizDifficulty.Standard)
        {
            int a = rng.Next(2, 10);
            int b = rng.Next(11 - a, 10);
            return Numbers($"{a} ＋ {b}", a + b, 1, rng);
        }

        int left = rng.Next(11, 19);
        int right = rng.Next(left % 10 + 1, 10);
        return Numbers($"{left} － {right}", left - right, 1, rng);
    }

    private static ArithmeticQuestion SecondGrade(QuizDifficulty difficulty, Random rng)
    {
        if (difficulty == QuizDifficulty.Easy)
        {
            int tens = rng.Next(1, 9);
            int ones = rng.Next(0, 10);
            int a = 10 * tens + ones;
            int b = 10 * rng.Next(1, 10 - tens) + rng.Next(0, 10 - ones);
            return Numbers($"{a} ＋ {b}", a + b, 10, rng);
        }
        if (difficulty == QuizDifficulty.Standard)
        {
            int tens = rng.Next(2, 10);
            int ones = rng.Next(0, 9);
            int a = 10 * tens + ones;
            int b = 10 * rng.Next(1, tens) + rng.Next(ones + 1, 10);
            return Numbers($"{a} － {b}", a - b, 10, rng);
        }

        int factor = rng.Next(2, 10);
        int multiplier = rng.Next(2, 10);
        return Numbers($"{factor} × {multiplier}", factor * multiplier, factor, rng);
    }

    private static ArithmeticQuestion ThirdGrade(QuizDifficulty difficulty, Random rng)
    {
        if (difficulty == QuizDifficulty.Easy)
        {
            int factor = rng.Next(11, 100);
            int multiplier = rng.Next(2, 10);
            return Numbers($"{factor} × {multiplier}", factor * multiplier, 10, rng);
        }

        int divisor = rng.Next(2, 10);
        int quotient = rng.Next(2, 10);
        if (difficulty == QuizDifficulty.Standard)
            return Numbers($"{divisor * quotient} ÷ {divisor}", quotient, 1, rng);

        int remainder = rng.Next(1, divisor);
        return new ArithmeticQuestion($"{divisor * quotient + remainder} ÷ {divisor}",
            $"{quotient} あまり {remainder}", $"{quotient + 1} あまり {remainder}",
            $"{quotient} あまり {remainder - 1}", rng);
    }

    private static ArithmeticQuestion FourthGrade(QuizDifficulty difficulty, Random rng)
    {
        if (difficulty == QuizDifficulty.Easy)
        {
            int divisor = rng.Next(12, 50);
            int quotient = rng.Next(2, 20);
            return Numbers($"{divisor * quotient} ÷ {divisor}", quotient, 1, rng);
        }
        if (difficulty == QuizDifficulty.Standard)
        {
            decimal a = rng.Next(15, 499) / 100m;
            decimal b = rng.Next(15, 299) / 100m;
            return Numbers($"{Number(a)} ＋ {Number(b)}", a + b, 0.1m, rng);
        }

        int first = rng.Next(2, 10);
        int second = rng.Next(2, 10);
        int factor = rng.Next(2, 10);
        int product = (first + second) * factor;
        return new ArithmeticQuestion($"（{first} ＋ {second}） × {factor}", Number(product),
            Number(first + second * factor), Number(product + factor), rng);
    }

    private static ArithmeticQuestion FifthGrade(QuizDifficulty difficulty, Random rng)
    {
        if (difficulty == QuizDifficulty.Easy)
        {
            decimal a = rng.Next(11, 40) / 10m;
            decimal b = rng.Next(11, 30) / 10m;
            return Numbers($"{Number(a)} × {Number(b)}", a * b, 0.1m, rng);
        }
        if (difficulty == QuizDifficulty.Standard)
        {
            decimal divisor = rng.Next(11, 30) / 10m;
            decimal quotient = rng.Next(11, 44) / 10m;
            return Numbers($"{Number(divisor * quotient)} ÷ {Number(divisor)}", quotient, 0.1m, rng);
        }

        int firstDenominator = rng.Next(2, 9);
        int secondDenominator = firstDenominator + rng.Next(1, 4);
        int aNumerator = rng.Next(1, firstDenominator);
        int bNumerator = rng.Next(1, secondDenominator);
        return Fractions($"{aNumerator}/{firstDenominator} ＋ {bNumerator}/{secondDenominator}",
            aNumerator * secondDenominator + bNumerator * firstDenominator, firstDenominator * secondDenominator, rng);
    }

    private static ArithmeticQuestion SixthGrade(QuizDifficulty difficulty, Random rng)
    {
        int aDenominator = rng.Next(3, 9);
        int aNumerator = rng.Next(1, aDenominator);
        if (difficulty == QuizDifficulty.Easy)
        {
            int multiplier = rng.Next(2, 7);
            return Fractions($"{aNumerator}/{aDenominator} × {multiplier}", aNumerator * multiplier, aDenominator, rng);
        }

        int bDenominator = rng.Next(3, 9);
        int bNumerator = rng.Next(2, bDenominator);
        if (difficulty == QuizDifficulty.Standard)
            return Fractions($"{aNumerator}/{aDenominator} × {bNumerator}/{bDenominator}",
                aNumerator * bNumerator, aDenominator * bDenominator, rng);

        return Fractions($"{aNumerator}/{aDenominator} ÷ {bNumerator}/{bDenominator}",
            aNumerator * bDenominator, aDenominator * bNumerator, rng);
    }

    private static ArithmeticQuestion Numbers(string expression, decimal correct, decimal step, Random rng)
    {
        decimal lowerOrHigher = correct - step >= 0 ? correct - step : correct + 2 * step;
        return new ArithmeticQuestion(expression, Number(correct), Number(correct + step), Number(lowerOrHigher), rng);
    }

    private static string Number(decimal value) => value.ToString("0.##", CultureInfo.InvariantCulture);

    private static ArithmeticQuestion Fractions(string expression, int numerator, int denominator, Random rng)
    {
        // すべて約分して表示し、表記だけが異なる同じ答えを作らない。
        return new ArithmeticQuestion(expression, Fraction(numerator, denominator), Fraction(numerator + 1, denominator),
            Fraction(numerator, denominator + 1), rng);
    }

    private static string Fraction(int numerator, int denominator)
    {
        int a = numerator;
        int b = denominator;
        while (b != 0)
            (a, b) = (b, a % b);
        return denominator == a ? (numerator / a).ToString() : $"{numerator / a}/{denominator / a}";
    }
}
