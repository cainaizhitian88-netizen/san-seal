using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Sprites;
using UnityEngine.UI;

// 水面とラメの動きはシールごとに持ち、マテリアルはレア度ごとに共有する。
internal sealed class StickerSurface : BaseMeshEffect, IPointerEnterHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private StickerRarity rarity;
    private int? dragPointer;
    private float sweep = 1f;
    private float tilt;
    private float tiltVelocity;
    private float dragTilt;
    private float wave;
    private float phase;

    public void SetFinish(StickerRarity value, Material material)
    {
        rarity = value;
        ResetMotion();
        graphic.material = material;
        graphic.SetVerticesDirty();
    }

    public void OnPointerEnter(PointerEventData eventData) => PlayShine();

    public void PlayShine()
    {
        if (rarity == StickerRarity.Normal)
            return;

        sweep = 0f;
        graphic.SetVerticesDirty();
    }

    public void NudgeWater(float strength)
    {
        if (rarity != StickerRarity.Special)
            return;

        tiltVelocity = Mathf.Clamp(tiltVelocity + strength * 7f, -10f, 10f);
        wave = Mathf.Max(wave, Mathf.Clamp01(Mathf.Abs(strength)));
        graphic.SetVerticesDirty();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (rarity != StickerRarity.Special || dragPointer.HasValue || eventData.button != PointerEventData.InputButton.Left)
            return;

        dragPointer = eventData.pointerId;
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragPointer != eventData.pointerId)
            return;

        float screenWidth = Mathf.Max(1f, graphic.rectTransform.rect.width * graphic.canvas.scaleFactor);
        Vector2 travel = eventData.delta / screenWidth;
        dragTilt = Mathf.Clamp(-travel.x * 4f, -1f, 1f);
        tiltVelocity = Mathf.Clamp(tiltVelocity - travel.x * 24f, -10f, 10f);
        wave = Mathf.Max(wave, Mathf.Clamp01(travel.magnitude * 3.9f));
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dragPointer == eventData.pointerId)
            dragPointer = null;
    }

    private void Update()
    {
        if (sweep < 1f || dragPointer.HasValue || wave > 0f || tilt != 0f || tiltVelocity != 0f)
            Advance(Mathf.Min(Time.unscaledDeltaTime, 0.04f));
    }

    private void Advance(float dt)
    {
        sweep = Mathf.Min(1f, sweep + dt / 0.84f);
        float targetTilt = dragPointer.HasValue ? dragTilt : 0f;
        tiltVelocity += (targetTilt - tilt) * 36f * dt;
        tiltVelocity *= Mathf.Exp(-4.6f * dt);
        tilt = Mathf.Clamp(tilt + tiltVelocity * dt, -1.1f, 1.1f);
        dragTilt *= Mathf.Exp(-8f * dt);
        wave *= Mathf.Exp(-2.7f * dt);
        phase = Mathf.Repeat(phase + dt * 13f, 2f * Mathf.PI);
        if (!dragPointer.HasValue && wave + Mathf.Abs(tilt) + Mathf.Abs(tiltVelocity) < 0.012f)
            tilt = tiltVelocity = wave = phase = 0f;

        graphic.SetVerticesDirty();
    }

    public override void ModifyMesh(VertexHelper vertices)
    {
        if (!IsActive() || rarity == StickerRarity.Normal)
            return;

        var image = (Image)graphic;
        Sprite sprite = image.overrideSprite;
        if (sprite == null)
            return;

        Vector4 area = DataUtility.GetOuterUV(sprite);
        float width = area.z - area.x;
        float height = area.w - area.y;
        for (int i = 0; i < vertices.currentVertCount; i++)
        {
            UIVertex vertex = default;
            vertices.PopulateUIVertex(ref vertex, i);
            // シート全体のUVと、シール一枚の中での位置を別に渡す。
            vertex.uv1 = new Vector4((vertex.uv0.x - area.x) / width, (vertex.uv0.y - area.y) / height, tilt, wave);
            vertex.uv2 = new Vector4(phase, sweep, width, height);
            vertices.SetUIVertex(vertex, i);
        }
    }

    protected override void OnDisable()
    {
        ResetMotion();
        base.OnDisable();
    }

    private void ResetMotion()
    {
        dragPointer = null;
        sweep = 1f;
        tilt = tiltVelocity = dragTilt = wave = phase = 0f;
    }
}
