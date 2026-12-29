using System;
using UnityEngine;
using UnityEngine.EventSystems;

internal sealed class NotebookPointer : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Action<PointerEventData> Click;
    public Action<PointerEventData> Enter;
    public Action<PointerEventData> Begin;
    public Action<PointerEventData> Drag;
    public Action<PointerEventData> End;

    public void OnPointerClick(PointerEventData eventData) => Click?.Invoke(eventData);

    public void OnPointerEnter(PointerEventData eventData) => Enter?.Invoke(eventData);

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            Begin?.Invoke(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            Drag?.Invoke(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            End?.Invoke(eventData);
    }
}
