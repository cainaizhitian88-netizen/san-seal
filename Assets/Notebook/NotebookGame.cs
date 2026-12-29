using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// クイズの正誤判定と、手に入れたシールの表示・保存をつなぐ。
[RequireComponent(typeof(Canvas))]
public sealed class NotebookGame : MonoBehaviour
{
    [SerializeField] private GameObject[] trailPrototype;

    private readonly System.Random random = new System.Random();
    private NotebookProgress progress;
    private NotebookArt art;
    private NotebookView view;
    private ArithmeticQuiz quiz;
    private int grade = 1;
    private QuizDifficulty difficulty;
    private StickerKind? selectedKind;
    private StickerRarity selectedRarity;

    private void Start()
    {
        GetComponent<Canvas>().additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2;

        // 初回の4マス実習はシーンに残し、本編の再生時に隠す。
        if (trailPrototype != null)
            foreach (GameObject original in trailPrototype)
                if (original != null)
                    original.SetActive(false);

        progress = new NotebookProgress(NotebookSave.Read());
        art = new NotebookArt();
        view = new NotebookView((RectTransform)transform, art);
        view.QuizTab.Button.onClick.AddListener(() => view.SetAlbumOpen(false));
        view.AlbumTab.Button.onClick.AddListener(OpenAlbum);
        view.StartQuiz.Button.onClick.AddListener(StartQuiz);
        view.ChooseCourse.Button.onClick.AddListener(ShowCourse);
        view.NextQuestion.Button.onClick.AddListener(NextQuestion);
        view.RewardAlbum.Button.onClick.AddListener(OpenAlbum);
        view.RewardCourse.Button.onClick.AddListener(ShowCourse);

        for (int i = 0; i < view.Grades.Length; i++)
        {
            int choice = i + 1;
            view.Grades[i].Button.onClick.AddListener(() => { grade = choice; ShowCourse(); });
        }
        for (int i = 0; i < view.Difficulties.Length; i++)
        {
            QuizDifficulty choice = (QuizDifficulty)i;
            view.Difficulties[i].Button.onClick.AddListener(() => { difficulty = choice; ShowCourse(); });
        }
        for (int i = 0; i < view.Answers.Length; i++)
        {
            int choice = i;
            view.Answers[i].Button.onClick.AddListener(() => Answer(choice));
        }
        foreach (StickerRarity rarity in StickerCatalog.Rarities)
        foreach (StickerKind kind in StickerCatalog.Kinds)
            view.Tray[StickerCatalog.Slot(kind, rarity)].Button.onClick.AddListener(() => SelectSticker(kind, rarity));

        view.StickerPage.gameObject.AddComponent<NotebookPointer>().Click = PlaceSticker;
        foreach (StickerPlacement sticker in progress.Data.stickers)
            AddStickerToPage(sticker);
        view.ShowAlbum(progress, selectedKind, selectedRarity);
    }

    private void ShowCourse()
    {
        quiz = null;
        view.ShowCourse(grade, difficulty);
    }

    private void StartQuiz()
    {
        quiz = new ArithmeticQuiz(grade, difficulty, random);
        view.ShowQuestion(quiz, grade, difficulty);
    }

    private void Answer(int option)
    {
        if (quiz == null || quiz.Answered)
            return;

        bool correct = quiz.TryAnswer(option);
        if (quiz.Complete)
        {
            // 5問目の正解で1枚を渡す。ページを切り替えても追加で配らない。
            StickerRarity rarity = StickerCatalog.Rarities[(int)difficulty];
            StickerKind kind = progress.Earn(rarity);
            selectedKind = kind;
            selectedRarity = rarity;
            view.ShowReward(kind, rarity);
            view.PlayCorrectAnswerEffect(option, rarity);
            Save();
            return;
        }

        view.ShowQuestion(quiz, grade, difficulty, correct ? -1 : option);
        if (correct)
            view.PlayCorrectAnswerEffect(option);
    }

    private void NextQuestion()
    {
        if (quiz == null || !quiz.Answered || quiz.Complete)
            return;

        quiz.Advance();
        view.ShowQuestion(quiz, grade, difficulty);
    }

    private void OpenAlbum()
    {
        view.ShowAlbum(progress, selectedKind, selectedRarity);
        view.SetAlbumOpen(true);
    }

    private void SelectSticker(StickerKind kind, StickerRarity rarity)
    {
        if (progress.Count(kind, rarity) == 0)
            return;

        selectedKind = kind;
        selectedRarity = rarity;
        view.ShowAlbum(progress, selectedKind, selectedRarity);
    }

    private void PlaceSticker(PointerEventData pointer)
    {
        if (pointer.button != PointerEventData.InputButton.Left || !selectedKind.HasValue)
            return;

        Vector2 point = view.ClampSticker(PagePoint(pointer.position, pointer.pressEventCamera), selectedRarity);
        StickerPlacement sticker = progress.Place(selectedKind.Value, selectedRarity, point.x, point.y);
        if (sticker == null)
            return;

        Image image = AddStickerToPage(sticker);
        view.PlayStickerPlacement(image.rectTransform);
        if (progress.Count(sticker.kind, sticker.rarity) == 0)
            selectedKind = null;
        view.ShowAlbum(progress, selectedKind, selectedRarity, $"{StickerCatalog.Name(sticker.kind)}を はったよ。");
        Save();
    }

    private Image AddStickerToPage(StickerPlacement sticker)
    {
        Image image = view.AddSticker(sticker);
        NotebookPointer handler = image.gameObject.AddComponent<NotebookPointer>();
        Vector2 offset = Vector2.zero;
        handler.Click = pointer =>
        {
            if (pointer.button != PointerEventData.InputButton.Right || !progress.ReturnToInventory(sticker))
                return;

            Destroy(image.gameObject);
            selectedKind = sticker.kind;
            selectedRarity = sticker.rarity;
            view.ShowAlbum(progress, selectedKind, selectedRarity, $"{StickerCatalog.Name(sticker.kind)}を トレーに戻しました。");
            Save();
        };
        handler.Begin = pointer =>
        {
            Vector2 center = view.ClampSticker(new Vector2(sticker.x, sticker.y), sticker.rarity);
            offset = center - PagePoint(pointer.pressPosition, pointer.pressEventCamera);
            image.rectTransform.SetAsLastSibling();
            // ドラッグしたシールを手前に移し、その重なり順も保存する。
            progress.Data.stickers.Remove(sticker);
            progress.Data.stickers.Add(sticker);
        };
        handler.Drag = pointer =>
        {
            Vector2 point = view.ClampSticker(PagePoint(pointer.position, pointer.pressEventCamera) + offset, sticker.rarity);
            NotebookProgress.SetPosition(sticker, point.x, point.y);
            view.PositionSticker(image.rectTransform, sticker);
        };
        handler.End = _ => Save();
        return image;
    }

    private Vector2 PagePoint(Vector2 screenPoint, Camera eventCamera)
    {
        RectTransform page = view.StickerPage;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(page, screenPoint, eventCamera, out Vector2 local);
        Rect area = page.rect;
        return new Vector2((local.x - area.xMin) / area.width, (local.y - area.yMin) / area.height);
    }

    private void Save() => view.ShowSaved(NotebookSave.Write(progress.Data));

    private void Update() => view?.Animate(Time.unscaledTime);

    private void OnDestroy() => art?.Dispose();
}
