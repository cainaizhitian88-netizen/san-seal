using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

internal sealed class NotebookView
{
    private const int AlbumStickerSize = 76;
    private const int TrayStickerSize = 36;
    private const int RewardStickerSize = 132;
    private const float ContentTop = 108f;
    private const uint Paper = 0xfffaf7;
    private const int MaxAnswerParticles = 34;
    private const float PageTurnDuration = 0.58f;
    private const float StickerPressDuration = 0.44f;

    private static readonly Color Plum = NotebookArt.Ink(0x56384d);
    private static readonly Color Muted = NotebookArt.Ink(0x795669);
    private static readonly Color Rose = NotebookArt.Ink(0x933d65);
    private static readonly Color Blush = NotebookArt.Ink(0xf3d8e5);
    private static readonly Color TabHighlight = NotebookArt.Ink(0xf2b6d2);
    private static readonly Color TabIdle = NotebookArt.Ink(0xfaeaf4);
    private static readonly Color Soft = NotebookArt.Ink(0xf9edf2);
    private static readonly Color Cream = NotebookArt.Ink(Paper);
    private static readonly Color Retry = NotebookArt.Ink(0x934c45);
    private static readonly Color VividPink = NotebookArt.Ink(0xe90075);
    private static readonly uint[] RarityFills = { 0xf5d7e4, 0xe5d8f2, 0xf6e4b7 };
    private static readonly uint[] RarityInks = { 0x914065, 0x674284, 0x76501e };
    private static readonly uint[] RewardSparkles = { 0xf88fbb, 0xb68ce8, 0xf6ca62 };
    private static readonly int[] RewardParticleCounts = { 20, 27, MaxAnswerParticles };
    private static readonly AnimationCurve StickerPress = new AnimationCurve(
        new Keyframe(0f, -0.20f), new Keyframe(0.22f, 0.50f), new Keyframe(0.55f, -0.24f),
        new Keyframe(0.78f, 0.08f), new Keyframe(1f, 0f));

    private readonly Font gameFont = Resources.Load<Font>("NotebookFonts/Corporate-Logo-Medium-ver3");
    private readonly NotebookArt art;
    private readonly Image[] glints;
    private readonly RectTransform quizScreen;
    private readonly RectTransform albumScreen;
    private readonly RectTransform courses;
    private readonly RectTransform question;
    private readonly RectTransform reward;
    private readonly Text topic;
    private readonly Text courseName;
    private readonly Text questionCount;
    private readonly Text expression;
    private readonly Text rewardName;
    private readonly Text rewardRarity;
    private readonly Image rewardSticker;
    private readonly StickerSurface rewardSurface;
    private readonly Image rewardStamp;
    private readonly Text hintRarity;
    private readonly Image hintStamp;
    private readonly Image[] marks = new Image[ArithmeticQuiz.QuestionCount];
    private readonly Image[] trayIcons = new Image[StickerCatalog.Kinds.Length * StickerCatalog.Rarities.Length];
    private readonly Text[] trayCounts = new Text[StickerCatalog.Kinds.Length * StickerCatalog.Rarities.Length];
    private readonly Text collectionCount;
    private readonly Text albumStatus;
    private readonly Text saveStatus;
    private readonly RectTransform feedbackLayer;
    private readonly Text feedbackLabel;
    private readonly CanvasGroup feedbackMessage;
    private readonly CelebrationParticle[] particles = new CelebrationParticle[MaxAnswerParticles];
    private readonly CanvasGroup turningPage;
    private readonly List<(RectTransform Sticker, float Start)> stickerPresses = new List<(RectTransform, float)>();
    private Vector2 celebrationOrigin;
    private float feedbackStart;
    private float pageTurnStart;
    private int particleCount;

    private struct CelebrationParticle
    {
        public Image Image;
        public Vector2 Offset;
        public Vector2 Velocity;
        public float Lifetime;
        public float Rotation;
    }

    public Control QuizTab { get; }
    public Control AlbumTab { get; }
    public Control StartQuiz { get; }
    public Control ChooseCourse { get; }
    public Control NextQuestion { get; }
    public Control RewardAlbum { get; }
    public Control RewardCourse { get; }
    public Control[] Grades { get; } = new Control[ArithmeticQuiz.GradeCount];
    public Control[] Difficulties { get; } = new Control[ArithmeticQuiz.DifficultyCount];
    public Control[] Answers { get; } = new Control[3];
    public Control[] Tray { get; } = new Control[StickerCatalog.Kinds.Length * StickerCatalog.Rarities.Length];
    public RectTransform StickerPage { get; }

    public NotebookView(RectTransform canvas, NotebookArt art)
    {
        this.art = art;
        Image desk = Panel(canvas, "机の背景", 0, 0, 0, 0, 0xf3d8e3);
        Stretch(desk.rectTransform);
        desk.type = Image.Type.Simple;
        desk.sprite = null;
        if (art.Wallpaper != null)
            AddWallpaper(desk.rectTransform, "きらきら壁紙", 1);
        else
            DotPaper(desk.rectTransform, 0xffedf5);

        RectTransform stage = Rect(canvas, "手帳のレイアウト", 0, 0, 1440, 810);
        stage.anchorMin = stage.anchorMax = stage.pivot = new Vector2(0.5f, 0.5f);
        stage.anchoredPosition = Vector2.zero;

        RectTransform header = Panel(stage, "見出し", 40, 20, 1360, 74, Paper).rectTransform;
        header.GetComponent<Image>().color = new Color(Cream.r, Cream.g, Cream.b, 0.91f);
        Icon(header, "ハートの表紙", art.Sticker(StickerKind.Heart), 19, 11, 53);
        MakeTitleLogo(header);
        Icon(header, "表紙のリボン", art.Sticker(StickerKind.Ribbon), 354, 15, 46);
        Image logoGlintLeft = Icon(header, "ロゴのきらめき", art.Sparkle, 70, 9, 15);
        Image logoGlintRight = Icon(header, "ロゴのきらめき", art.Sparkle, 310, 8, 24);
        Image logoGlintSmall = Icon(header, "ロゴのきらめき", art.Sparkle, 334, 45, 13);
        logoGlintLeft.color = logoGlintRight.color = logoGlintSmall.color = NotebookArt.Ink(0xeb92bf);
        glints = new[]
        {
            Icon(stage, "机のきらめき", art.Sparkle, 1048, 576, 37),
            Icon(stage, "机のきらめき", art.Sparkle, 1216, 666, 22),
            Icon(stage, "机のきらめき", art.Sparkle, 1324, 551, 45),
            Icon(stage, "机のきらめき", art.Sparkle, 19, 681, 23),
            Icon(stage, "机のきらめき", art.Sparkle, 965, 576, 20),
            Icon(stage, "机のきらめき", art.Sparkle, 1396, 326, 25),
            Icon(stage, "机のきらめき", art.Sparkle, 739, 764, 23),
            logoGlintLeft, logoGlintRight, logoGlintSmall
        };
        saveStatus = Label(header, "シールは この端末に自動保存されます。", 915, 0, 407, 74, 17, Muted, TextAnchor.MiddleRight);

        quizScreen = Rect(stage, "算数クイズ画面", 0, 0, 1440, 810);
        RectTransform quizCard = Sheet(quizScreen, "クイズの紙", 55, ContentTop, 905, 614, Paper);
        courses = Rect(quizCard, "コース選択", 0, 0, 905, 612);
        Label(courses, "算数クイズ", 43, 27, 800, 58, 42, Plum);
        Label(courses, "学年をえらぼう", 45, 105, 600, 31, 22, Muted);
        for (int i = 0; i < Grades.Length; i++)
            Grades[i] = MakeButton(courses, (i + 1) + "年生", 45 + 137 * i, 149, 126, 55, Soft, Plum, 22);

        Label(courses, "むずかしさをえらぼう", 45, 249, 600, 34, 22, Muted);
        for (int i = 0; i < Difficulties.Length; i++)
        {
            QuizDifficulty difficulty = (QuizDifficulty)i;
            StickerRarity rarity = StickerCatalog.Rarities[i];
            Difficulties[i] = MakeButton(courses, ArithmeticQuiz.DifficultyName(difficulty), 45 + i * 275, 296, 258, 55,
                Soft, Plum, 22);
            Label(courses, StickerCatalog.Name(rarity), 45 + i * 275, 356, 258, 33, 17, RarityInk(rarity), TextAnchor.MiddleCenter);
        }
        topic = Label(courses, "", 46, 420, 804, 38, 24, Plum);
        StartQuiz = MakeButton(courses, "5問 はじめる", 45, 492, 805, 60, Rose, Color.white, 24);

        question = Rect(quizCard, "出題", 0, 0, 905, 612);
        courseName = Label(question, "", 43, 25, 640, 54, 35, Plum);
        questionCount = Label(question, "", 665, 32, 185, 44, 23, Muted, TextAnchor.MiddleRight);
        for (int i = 0; i < marks.Length; i++)
            marks[i] = Panel(question, "進みぐあい", 44 + 164 * i, 101, 154, 7, 0xf3d8e5, 4f);

        Label(question, "こたえを えらぼう", 40, 153, 825, 35, 23, Muted, TextAnchor.MiddleCenter);
        expression = Label(question, "", 34, 191, 837, 120, 58, Plum, TextAnchor.MiddleCenter);
        for (int i = 0; i < Answers.Length; i++)
            Answers[i] = MakeButton(question, "こたえ" + (i + 1), 54 + i * 269, 349, 260, 75, Soft, Plum, 32);

        ChooseCourse = MakeButton(question, "コースを選び直す", 44, 528, 203, 47, Soft, Plum, 18);
        NextQuestion = MakeButton(question, "つぎの問題", 323, 508, 260, 59, Rose, Color.white, 23);

        reward = Rect(quizCard, "ごほうびの画面", 0, 0, 905, 612);
        Label(reward, "5問 できたね！", 45, 37, 815, 75, 45, Plum, TextAnchor.MiddleCenter);
        rewardStamp = Panel(reward, "ごほうびの台紙", 332, 134, 241, 218, 0xf5d7e4);
        rewardSticker = Icon(reward, "ごほうびの絵", art.Sticker(StickerKind.Ribbon), 0, 0, RewardStickerSize);
        rewardSticker.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rewardSticker.rectTransform.anchoredPosition = new Vector2(452.5f, -237f);
        rewardSurface = rewardSticker.gameObject.AddComponent<StickerSurface>();
        rewardRarity = Label(reward, "", 190, 361, 525, 36, 21, Rose, TextAnchor.MiddleCenter);
        rewardName = Label(reward, "", 45, 402, 815, 55, 29, Plum, TextAnchor.MiddleCenter);
        RewardAlbum = MakeButton(reward, "シール帳に はりにいく", 173, 506, 360, 61, Rose, Color.white, 23);
        RewardCourse = MakeButton(reward, "コースを選ぶ", 549, 506, 180, 61, Soft, Plum, 21);

        RectTransform quizSide = Sheet(quizScreen, "ごほうび案内", 982, ContentTop, 402, 395, 0xf9edf2);
        Label(quizSide, "ごほうび", 25, 24, 352, 45, 27, Plum, TextAnchor.MiddleCenter);
        Icon(quizSide, "ハムスター", art.Hamster, 110, 69, 182);
        Label(quizSide, "5問で シール1まい", 25, 245, 352, 45, 25, Plum, TextAnchor.MiddleCenter);
        hintStamp = Panel(quizSide, "このコースのレア度", 84, 301, 234, 49, 0xf5d7e4, 1.7f);
        hintRarity = Label(hintStamp.rectTransform, "", 0, 0, 234, 49, 21, Rose, TextAnchor.MiddleCenter);

        // 答えへのメッセージとハートを重ねる。クリックは背後のボタンに届く。
        feedbackLayer = Rect(quizScreen, "答えのエフェクト", 0, 0, 1440, 810);
        feedbackLayer.gameObject.SetActive(false);
        feedbackLabel = Label(feedbackLayer, "", 0, 0, 660, 140, 88, VividPink, TextAnchor.MiddleCenter);
        feedbackLabel.name = "画面中央のメッセージ";
        RectTransform feedbackRect = feedbackLabel.rectTransform;
        feedbackRect.anchorMin = feedbackRect.anchorMax = feedbackRect.pivot = new Vector2(0.5f, 0.5f);
        feedbackRect.anchoredPosition = Vector2.zero;
        Outline outline = feedbackLabel.gameObject.AddComponent<Outline>();
        outline.effectColor = Cream;
        outline.effectDistance = new Vector2(4.5f, -4.5f);
        feedbackMessage = feedbackLabel.gameObject.AddComponent<CanvasGroup>();
        feedbackMessage.blocksRaycasts = false;
        for (int i = 0; i < particles.Length; i++)
        {
            Image image = Icon(feedbackLayer, "とびちる飾り", art.CelebrationHeart, 0, 0, 1);
            image.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            image.gameObject.SetActive(false);
            particles[i].Image = image;
        }

        albumScreen = Rect(stage, "シール帳画面", 0, 0, 1440, 810);
        RectTransform albumCard = Sheet(albumScreen, "シール帳の台紙", 55, ContentTop, 905, 614, Paper);
        Label(albumCard, "わたしのシール帳", 43, 24, 680, 59, 40, Plum);
        collectionCount = Label(albumCard, "", 620, 35, 147, 40, 23, Muted, TextAnchor.MiddleRight);
        Icon(albumCard, "シール帳のリボン", art.Sticker(StickerKind.Ribbon), 790, 19, 70);
        Icon(albumCard, "リボンのきらめき", art.Sparkle, 852, 21, 21).color = Blush;

        Panel(albumCard, "パールを載せる縁", 43, 98, 828, 459, 0xf5d1e5);
        Panel(albumCard, "シール帳の背", 43, 108, 20, 437, 0xf3cfdf, 2);
        Image page = Panel(albumCard, "シールを貼る紙", 53, 108, 807, 437, 0xfffdfb);
        page.raycastTarget = true;
        StickerPage = page.rectTransform;
        if (art.Wallpaper != null)
        {
            // 紙の角まで色がはみ出さないよう、淡い壁紙を丸い内枠で切り取る。
            page.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            AddWallpaper(StickerPage, "紙の淡いきらめき", 0.22f);
        }
        DotPaper(StickerPage, 0xe8cbdc);

        // 開いたときだけ、手帳の背を軸に薄い紙をめくる。
        RectTransform leaf = Panel(albumCard, "めくれるページ", 53, 108, 807, 437, 0xfff4f8).rectTransform;
        leaf.pivot = new Vector2(0f, 0.5f);
        leaf.anchoredPosition = new Vector2(53f, -326.5f);
        DotPaper(leaf, 0xecc4d9);
        Panel(leaf, "折り返しの光", 747, 0, 60, 437, 0xf9dce9, 0.95f);
        Panel(leaf, "紙の端の光", 785, 0, 22, 437, 0xfffffa, 1.4f);
        turningPage = leaf.gameObject.AddComponent<CanvasGroup>();
        turningPage.blocksRaycasts = false;
        turningPage.gameObject.SetActive(false);

        PearlLine(albumCard, 67, 100, 771, 12);
        PearlLine(albumCard, 67, 541, 771, 12);
        for (int i = 0; i < 4; i++)
        {
            Panel(albumCard, "手帳のリング", 35, 149 + i * 103, 29, 9, 0xd8afc3, 3);
            Icon(albumCard, "手帳の留め具", art.Pearl, 29, 143 + i * 103, 17);
        }
        albumStatus = Label(albumCard, "", 44, 553, 819, 33, 19, Muted);

        RectTransform trayCard = Sheet(albumScreen, "シールトレー", 982, ContentTop, 402, 614, 0xf9edf2);
        Label(trayCard, "もらったシール", 24, 25, 353, 43, 28, Plum);
        Icon(trayCard, "トレーのハート", art.Sticker(StickerKind.Heart), 337, 21, 40);
        Label(trayCard, "えらんだシールを紙に貼れます。", 25, 72, 350, 33, 18, Muted);
        PearlLine(trayCard, 25, 105, 351, 9);
        foreach (StickerRarity rarity in StickerCatalog.Rarities)
        {
            float y = 118 + 132 * (int)rarity;
            Label(trayCard, StickerCatalog.Name(rarity), 24, y, 350, 31, 20, RarityInk(rarity));
            foreach (StickerKind kind in StickerCatalog.Kinds)
            {
                int slot = StickerCatalog.Slot(kind, rarity);
                Control entry = MakeButton(trayCard, StickerCatalog.Name(rarity) + " " + StickerCatalog.Name(kind),
                    24 + (int)kind * 72, y + 36, 65, 77, Cream, Plum, 16, false);
                float size = TrayStickerSize * StickerScale(rarity);
                trayIcons[slot] = Icon(entry.Root, "シールの絵", art.Sticker(kind), (65 - size) * 0.5f, (54 - size) * 0.5f, size);
                if (rarity != StickerRarity.Normal)
                {
                    StickerSurface surface = ApplyStickerFinish(trayIcons[slot], rarity);
                    entry.Root.gameObject.AddComponent<NotebookPointer>().Enter = _ =>
                    {
                        if (entry.Button.IsInteractable())
                            surface.PlayShine();
                    };
                }
                trayCounts[slot] = Label(entry.Root, "", 0, 54, 65, 22, 16, Plum, TextAnchor.MiddleCenter);
                Tray[slot] = entry;
            }
        }
        Label(trayCard, "ドラッグで移動。右クリックではがす。", 25, 550, 350, 38, 16, Muted);

        RectTransform tabs = Sheet(stage, "画面切り替え", 40, 734, 1360, 63, 0xfff2f8);
        QuizTab = MakeNavigationTab(tabs, "勉強", 10, "勉強のえんぴつ", art.Pencil);
        AlbumTab = MakeNavigationTab(tabs, "シール帳", 685, "シール帳のぷっくりハート", art.CelebrationHeart);

        SetAlbumOpen(false);
        ShowCourse(1, QuizDifficulty.Easy);
    }

    public void SetAlbumOpen(bool open)
    {
        bool opening = open && !albumScreen.gameObject.activeSelf;
        if (open)
            StopAnswerFeedback();
        quizScreen.gameObject.SetActive(!open);
        albumScreen.gameObject.SetActive(open);
        if (opening)
        {
            pageTurnStart = Time.unscaledTime;
            AnimatePageTurn(0f);
            turningPage.gameObject.SetActive(true);
        }
        if (!open)
            turningPage.gameObject.SetActive(false);
        QuizTab.Tint(open ? TabIdle : TabHighlight, open ? Plum : Rose);
        AlbumTab.Tint(open ? TabHighlight : TabIdle, open ? Rose : Plum);
    }

    public void Animate(float seconds)
    {
        // 光の濃さをゆっくり変えて、きらめきが穏やかに呼吸するようにする。
        for (int i = 0; i < glints.Length; i++)
        {
            float wave = (1 + Mathf.Sin(seconds * 1.65f + i * 1.12f)) * 0.5f;
            Color tint = glints[i].color;
            tint.a = Mathf.Lerp(0.23f, 0.92f, wave);
            glints[i].color = tint;
        }

        if (feedbackLayer.gameObject.activeSelf)
            AnimateAnswerFeedback(seconds - feedbackStart);
        if (turningPage.gameObject.activeSelf)
            AnimatePageTurn(seconds - pageTurnStart);
        AnimateStickerPlacement(seconds);
    }

    private void AnimatePageTurn(float elapsed)
    {
        float progress = Mathf.Clamp01(elapsed / PageTurnDuration);
        turningPage.transform.localRotation = Quaternion.Euler(0f, Mathf.SmoothStep(-5f, -90f, progress), 0f);
        turningPage.alpha = 1f - Mathf.InverseLerp(0.55f, 1f, progress);
        if (progress >= 1f)
            turningPage.gameObject.SetActive(false);
    }

    public void PlayStickerPlacement(RectTransform sticker)
    {
        stickerPresses.Add((sticker, Time.unscaledTime));
        ScalePressedSticker(sticker, 0f);
        sticker.GetComponent<StickerSurface>()?.NudgeWater(0.4f);
    }

    private void AnimateStickerPlacement(float seconds)
    {
        for (int i = stickerPresses.Count - 1; i >= 0; i--)
        {
            var (sticker, start) = stickerPresses[i];
            float progress = Mathf.Clamp01((seconds - start) / StickerPressDuration);
            if (sticker != null)
                ScalePressedSticker(sticker, progress);
            if (sticker == null || progress >= 1f)
                stickerPresses.RemoveAt(i);
        }
    }

    private static void ScalePressedSticker(RectTransform sticker, float progress)
    {
        float press = StickerPress.Evaluate(progress);
        sticker.localScale = new Vector3(1f + 0.45f * press, 1f - 0.62f * press, 1f);
    }

    public void PlayCorrectAnswerEffect(int choice, StickerRarity? rewardRarity = null)
    {
        if (rewardRarity.HasValue)
        {
            int tier = (int)rewardRarity.Value;
            EmitParticles(rewardSticker.rectTransform, RewardParticleCounts[tier], false, rewardRarity);
        }
        else
            EmitParticles(Answers[choice].Root, 18, false);

        ShowAnswerFeedback("せいかい！");
    }

    private void EmitParticles(RectTransform source, int count, bool retry, StickerRarity? rewardRarity = null)
    {
        bool roundComplete = rewardRarity.HasValue;
        celebrationOrigin = feedbackLayer.InverseTransformPoint(source.TransformPoint(source.rect.center));
        particleCount = count;
        int sparkleInterval = roundComplete ? 4 - (int)rewardRarity.Value : 4;
        Color sparkleColor = roundComplete ? NotebookArt.Ink(RewardSparkles[(int)rewardRarity.Value]) : NotebookArt.Ink(0xed72b1);

        for (int i = 0; i < particles.Length; i++)
        {
            ref CelebrationParticle particle = ref particles[i];
            bool emitted = i < particleCount;
            particle.Image.gameObject.SetActive(emitted);
            if (!emitted)
                continue;

            // ボタンからは上に、中央の文字とごほうびからは周囲に広がる。
            float angle = i / (float)(particleCount - 1) * (roundComplete || retry ? 343f : 158f) + 10f;
            angle = (angle + Random.Range(-10f, 10f)) * Mathf.Deg2Rad;
            var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            bool sparkle = !retry && i % sparkleInterval == sparkleInterval - 1;
            bool pearl = rewardRarity == StickerRarity.Special && i % 6 == 5;
            bool smallDecoration = sparkle || pearl;
            float size = smallDecoration ? Random.Range(16f, 31f) : Random.Range(25f, 48f);
            particle.Offset = retry ? Vector2.Scale(direction, new Vector2(182f, 54f)) : direction * (roundComplete ? 76f : 23f);
            particle.Velocity = direction * Random.Range(retry ? 115f : 210f, retry ? 220f : 415f);
            particle.Lifetime = Random.Range(0.68f, 0.91f) + (roundComplete ? 0.14f : 0f);
            particle.Rotation = Random.Range(40f, 105f) * (i % 2 == 0 ? 1 : -1);
            particle.Image.rectTransform.sizeDelta = Vector2.one * size;
            particle.Image.sprite = pearl ? art.Pearl : sparkle ? art.Sparkle : retry || i % 3 == 1 ? art.OutlineHeart : art.CelebrationHeart;
            particle.Image.color = sparkle && !pearl ? sparkleColor : Color.white;
        }
    }

    private void ShowAnswerFeedback(string message)
    {
        feedbackLabel.text = message;
        feedbackStart = Time.unscaledTime;
        AnimateAnswerFeedback(0);
        feedbackLayer.gameObject.SetActive(true);
    }

    private void AnimateAnswerFeedback(float elapsed)
    {
        // 中央の文字が消えるのに合わせて、背後の計算式を表示し直す。
        feedbackMessage.alpha = 1f - Mathf.InverseLerp(0.58f, 0.85f, elapsed);
        feedbackLabel.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.84f, 1f, Mathf.Clamp01(elapsed / 0.13f));
        if (question.gameObject.activeSelf)
            expression.color = new Color(Plum.r, Plum.g, Plum.b, Mathf.InverseLerp(0.77f, 0.85f, elapsed));

        bool playing = false;
        for (int i = 0; i < particleCount; i++)
        {
            ref CelebrationParticle particle = ref particles[i];
            float progress = Mathf.Clamp01(elapsed / particle.Lifetime);
            if (progress >= 1f)
            {
                particle.Image.gameObject.SetActive(false);
                continue;
            }

            playing = true;
            // 飛び出す勢いを落としながら下に弧を描き、後半で薄くする。
            float travel = elapsed / (1f + 1.65f * elapsed);
            Vector2 fall = Vector2.down * (56f * elapsed * elapsed);
            RectTransform rect = particle.Image.rectTransform;
            rect.anchoredPosition = celebrationOrigin + particle.Offset + particle.Velocity * travel + fall;
            rect.localRotation = Quaternion.Euler(0, 0, particle.Rotation * (progress - 0.25f));
            rect.localScale = Vector3.one * (0.62f + 0.45f * Mathf.Sin(Mathf.PI * progress));
            Color tint = particle.Image.color;
            tint.a = Mathf.Min(Mathf.Lerp(0.35f, 1f, progress * 12f), 1f - Mathf.InverseLerp(0.48f, 1f, progress));
            particle.Image.color = tint;
        }

        if (!playing && feedbackMessage.alpha <= 0f)
            StopAnswerFeedback();
    }

    private void StopAnswerFeedback()
    {
        feedbackLayer.gameObject.SetActive(false);
        for (int i = 0; i < particleCount; i++)
            particles[i].Image.gameObject.SetActive(false);
        particleCount = 0;
        expression.color = Plum;
    }

    public void ShowCourse(int grade, QuizDifficulty difficulty)
    {
        StopAnswerFeedback();
        SetQuizContent(courses);
        for (int i = 0; i < Grades.Length; i++)
            MarkSelected(Grades[i], i == grade - 1);

        for (int i = 0; i < Difficulties.Length; i++)
            MarkSelected(Difficulties[i], i == (int)difficulty);

        topic.text = ArithmeticQuiz.Topic(grade, difficulty);
        StickerRarity rarity = StickerCatalog.Rarities[(int)difficulty];
        hintStamp.color = RarityFill(rarity);
        hintRarity.color = RarityInk(rarity);
        hintRarity.text = StickerCatalog.Name(rarity);
    }

    public void ShowQuestion(ArithmeticQuiz quiz, int grade, QuizDifficulty difficulty, int wrongChoice = -1)
    {
        if (!quiz.Answered)
            StopAnswerFeedback();
        SetQuizContent(question);
        courseName.text = $"{grade}年生 ・ {ArithmeticQuiz.DifficultyName(difficulty)}";
        questionCount.text = $"{quiz.QuestionNumber} / {ArithmeticQuiz.QuestionCount} 問";
        for (int i = 0; i < marks.Length; i++)
            marks[i].color = i < quiz.CorrectCount ? Rose : Blush;

        ArithmeticQuestion current = quiz.Current;
        expression.text = current.Expression + " ＝ " + (quiz.Answered ? current.Choices[current.CorrectIndex] : "？");
        for (int i = 0; i < Answers.Length; i++)
        {
            Control answer = Answers[i];
            answer.Caption.text = current.Choices[i];
            answer.Button.interactable = !quiz.Answered;
            Color background = i == wrongChoice ? NotebookArt.Ink(0xf9dfd8)
                : quiz.Answered && i == current.CorrectIndex ? NotebookArt.Ink(0xe6eedc) : Soft;
            answer.Tint(background, i == wrongChoice ? Retry : Plum);
        }
        NextQuestion.Root.gameObject.SetActive(quiz.Answered);
        if (wrongChoice >= 0)
        {
            EmitParticles(feedbackLabel.rectTransform, 12, true);
            ShowAnswerFeedback("もういちど！");
        }
    }

    public void ShowReward(StickerKind kind, StickerRarity rarity)
    {
        SetQuizContent(reward);
        rewardStamp.color = RarityFill(rarity);
        rewardSticker.sprite = art.Sticker(kind);
        rewardSticker.rectTransform.sizeDelta = Vector2.one * (RewardStickerSize * StickerScale(rarity));
        rewardSurface.SetFinish(rarity, art.StickerFinish(rarity));
        rewardSurface.PlayShine();
        rewardSurface.NudgeWater(0.5f);
        rewardRarity.color = RarityInk(rarity);
        rewardRarity.text = StickerCatalog.Name(rarity);
        rewardName.text = $"{StickerCatalog.Name(kind)}のシールを もらったよ！";
    }

    public void ShowAlbum(NotebookProgress progress, StickerKind? selectedKind, StickerRarity selectedRarity, string notice = null)
    {
        collectionCount.text = $"{progress.Data.stickers.Count} まい";
        foreach (StickerRarity rarity in StickerCatalog.Rarities)
        foreach (StickerKind kind in StickerCatalog.Kinds)
        {
            int slot = StickerCatalog.Slot(kind, rarity);
            int count = progress.Count(kind, rarity);
            bool selected = selectedKind == kind && selectedRarity == rarity;
            Tray[slot].Button.interactable = count > 0;
            Tray[slot].Tint(selected ? RarityFill(rarity) : Cream, Plum);
            trayIcons[slot].color = new Color(1f, 1f, 1f, count > 0 ? 1f : 0.34f);
            trayCounts[slot].color = selected ? RarityInk(rarity) : Muted;
            trayCounts[slot].text = count > 0 ? $"×{count}" : "・";
        }

        albumStatus.text = notice ?? (selectedKind.HasValue
            ? $"{StickerCatalog.Name(selectedKind.Value)}（{StickerCatalog.Name(selectedRarity)}）を すきな場所に貼ろう。"
            : "算数クイズでシールを集めて、手帳を飾ろう。");
    }

    public void ShowSaved(bool saved)
    {
        saveStatus.text = saved ? "この端末に保存しました。" : "シールの保存ができませんでした。";
    }

    public Image AddSticker(StickerPlacement sticker)
    {
        float size = AlbumStickerSize * StickerScale(sticker.rarity);
        Image icon = Icon(StickerPage, StickerCatalog.Name(sticker.kind) + "のシール", art.Sticker(sticker.kind), 0, 0, size);
        icon.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        icon.raycastTarget = true;
        if (sticker.rarity != StickerRarity.Normal)
            ApplyStickerFinish(icon, sticker.rarity);
        PositionSticker(icon.rectTransform, sticker);
        return icon;
    }

    private StickerSurface ApplyStickerFinish(Image image, StickerRarity rarity)
    {
        StickerSurface surface = image.gameObject.AddComponent<StickerSurface>();
        surface.SetFinish(rarity, art.StickerFinish(rarity));
        return surface;
    }

    private static float StickerScale(StickerRarity rarity) => 1f + 0.25f * (int)rarity;

    public void PositionSticker(RectTransform target, StickerPlacement sticker)
    {
        Vector2 point = ClampSticker(new Vector2(sticker.x, sticker.y), sticker.rarity);
        Vector2 size = StickerPage.rect.size;
        target.anchoredPosition = new Vector2(point.x * size.x, (point.y - 1) * size.y);
    }

    public Vector2 ClampSticker(Vector2 point, StickerRarity rarity)
    {
        Vector2 size = StickerPage.rect.size;
        float padding = AlbumStickerSize * StickerScale(rarity) * 0.5f + 5f;
        return new Vector2(Mathf.Clamp(point.x, padding / size.x, 1 - padding / size.x),
            Mathf.Clamp(point.y, padding / size.y, 1 - padding / size.y));
    }

    private void SetQuizContent(RectTransform active)
    {
        courses.gameObject.SetActive(active == courses);
        question.gameObject.SetActive(active == question);
        reward.gameObject.SetActive(active == reward);
    }

    private static void MarkSelected(Control control, bool selected) => control.Tint(selected ? Blush : Soft, selected ? Rose : Plum);
    private static Color RarityFill(StickerRarity rarity) => NotebookArt.Ink(RarityFills[(int)rarity]);
    private static Color RarityInk(StickerRarity rarity) => NotebookArt.Ink(RarityInks[(int)rarity]);

    private RectTransform Sheet(RectTransform parent, string name, float x, float y, float w, float h, uint color)
    {
        Image shadow = Panel(parent, "紙の影", x, y + 6, w, h, 0xd097b4);
        shadow.color = new Color(shadow.color.r, shadow.color.g, shadow.color.b, 0.27f);
        Image rim = Panel(parent, "つやのある表紙のふち", x - 2, y - 2, w + 4, h + 4, 0xffe8f2);
        rim.color = new Color(rim.color.r, rim.color.g, rim.color.b, 0.56f);
        Image sheet = Panel(parent, name, x, y, w, h, color);
        sheet.color = new Color(sheet.color.r, sheet.color.g, sheet.color.b, 0.9f);
        return sheet.rectTransform;
    }

    internal sealed class Control
    {
        private readonly Image fill;
        public Button Button { get; }
        public RectTransform Root => (RectTransform)Button.transform;
        public Text Caption { get; }

        public Control(Button button, Text caption)
        {
            Button = button;
            Caption = caption;
            fill = button.GetComponent<Image>();
        }

        public void Tint(Color background, Color ink)
        {
            fill.color = background;
            if (Caption != null)
                Caption.color = ink;
        }
    }

    private Control MakeButton(RectTransform parent, string title, float x, float y, float w, float h, Color fill,
        Color ink, int textSize, bool label = true)
    {
        RectTransform rect = Rect(parent, title, x, y, w, h);
        rect.gameObject.AddComponent<Image>();
        Button button = rect.gameObject.AddComponent<Button>();
        StyleButton(button, fill);
        Text caption = label ? Label(rect, title, 0, 0, w, h, textSize, ink, TextAnchor.MiddleCenter) : null;
        return new Control(button, caption);
    }

    private Control MakeNavigationTab(RectTransform parent, string title, float x, string iconName, Sprite icon)
    {
        const float width = 665f;
        const float height = 50f;
        const float iconSize = 43f;
        const float gap = 10f;
        Image shadow = Panel(parent, "タブの影", x, 9, width, height, 0xbc799c, 1.26f);
        shadow.color = new Color(shadow.color.r, shadow.color.g, shadow.color.b, 0.34f);
        Control tab = MakeButton(parent, title, x, 6, width, height, TabIdle, Plum, 25);
        tab.Button.image.pixelsPerUnitMultiplier = 1.26f;

        Image gloss = Panel(tab.Root, "タブの光沢", 1, 1, width - 2, height - 2, 0xffffff, 1.26f);
        gloss.sprite = art.TabGloss;
        Icon(tab.Root, "パール", art.Pearl, 16, 18, 13);
        Icon(tab.Root, "小さなパール", art.Pearl, 31, 21, 8);
        Icon(tab.Root, "タブのきらめき", art.Sparkle, width - 36, 14, 19);
        Icon(tab.Root, "小さなきらめき", art.Sparkle, width - 50, 25, 9);

        float captionWidth = Mathf.Ceil(tab.Caption.preferredWidth) + 4f;
        float start = (width - iconSize - gap - captionWidth) * 0.5f;
        Icon(tab.Root, iconName, icon, start, (height - iconSize) * 0.5f, iconSize);
        Position(tab.Caption.rectTransform, tab.Root, start + iconSize + gap, 0, captionWidth, height);
        tab.Caption.alignment = TextAnchor.MiddleLeft;
        tab.Caption.rectTransform.SetAsLastSibling();
        return tab;
    }

    private void MakeTitleLogo(RectTransform header)
    {
        Text logo = Label(header, "さん！しーる", 84, 0, 320, 73, 52, Color.white);
        logo.name = "ロゴ";
        logo.gameObject.AddComponent<NotebookLogoInk>();

        Outline border = logo.gameObject.AddComponent<Outline>();
        border.effectColor = NotebookArt.Ink(0xfffffa);
        border.effectDistance = new Vector2(3.4f, -3.4f);

        Shadow depth = logo.gameObject.AddComponent<Shadow>();
        depth.effectColor = NotebookArt.Ink(0xd45b98);
        depth.effectDistance = new Vector2(0.6f, -3.3f);
    }

    private void StyleButton(Button button, Color fill)
    {
        Image image = button.GetComponent<Image>();
        StylePanel(image, 0xffffff, 1.55f);
        image.color = fill;
        image.raycastTarget = true;
        button.targetGraphic = image;
        ColorBlock colors = ColorBlock.defaultColorBlock;
        colors.highlightedColor = new Color(1, 0.96f, 0.98f);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = new Color(0.88f, 0.81f, 0.85f);
        colors.disabledColor = new Color(0.85f, 0.82f, 0.85f, 0.6f);
        button.colors = colors;
    }

    private Text Label(RectTransform parent, string content, float x, float y, float w, float h, int size,
        Color color, TextAnchor align = TextAnchor.MiddleLeft)
    {
        Text text = Rect(parent, "Label", x, y, w, h).gameObject.AddComponent<Text>();
        text.font = gameFont;
        text.text = content;
        text.fontSize = size;
        text.color = color;
        text.alignment = align;
        // 日本語フォントの行の高さが枠を超えても、見出しの文字を表示する。
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private Image Panel(RectTransform parent, string name, float x, float y, float w, float h, uint color, float cornerScale = 1)
    {
        Image image = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
        StylePanel(image, color, cornerScale);
        return image;
    }

    private void StylePanel(Image image, uint color, float cornerScale)
    {
        image.color = NotebookArt.Ink(color);
        image.sprite = art.Round;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = cornerScale;
        image.raycastTarget = false;
    }

    private static Image Icon(RectTransform parent, string name, Sprite sprite, float x, float y, float size)
    {
        Image image = Rect(parent, name, x, y, size, size).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;
        return image;
    }

    private void DotPaper(RectTransform parent, uint color)
    {
        Image image = Rect(parent, "Paper pattern", 0, 0, 0, 0).gameObject.AddComponent<Image>();
        Stretch(image.rectTransform);
        image.color = NotebookArt.Ink(color);
        image.sprite = art.Dots;
        image.type = Image.Type.Tiled;
        image.raycastTarget = false;
    }

    private void PearlLine(RectTransform parent, float x, float y, float width, float size)
    {
        Image trim = Rect(parent, "パールのふち", x, y, width, size).gameObject.AddComponent<Image>();
        trim.sprite = art.Pearl;
        trim.type = Image.Type.Tiled;
        trim.pixelsPerUnitMultiplier = art.Pearl.rect.width / size;
        trim.raycastTarget = false;
    }

    private void AddWallpaper(RectTransform parent, string name, float opacity)
    {
        var image = Rect(parent, name, 0, 0, 0, 0).gameObject.AddComponent<RawImage>();
        image.texture = art.Wallpaper;
        image.color = new Color(1, 1, 1, opacity);
        image.raycastTarget = false;
        image.rectTransform.pivot = new Vector2(0.5f, 0.5f);

        // 縦横比を保ったまま、画面やシール紙の端まで壁紙で覆う。
        var fit = image.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectRatio = (float)art.Wallpaper.width / art.Wallpaper.height;
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
    }

    private static RectTransform Rect(RectTransform parent, string name, float x, float y, float w, float h)
    {
        var element = new GameObject(name, typeof(RectTransform)) { layer = parent.gameObject.layer };
        var rect = (RectTransform)element.transform;
        Position(rect, parent, x, y, w, h);
        return rect;
    }

    private static void Position(RectTransform rect, RectTransform parent, float x, float y, float w, float h)
    {
        rect.SetParent(parent, false);
        rect.localScale = Vector3.one;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
        rect.sizeDelta = new Vector2(w, h);
        rect.anchoredPosition = new Vector2(x, -y);
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}
