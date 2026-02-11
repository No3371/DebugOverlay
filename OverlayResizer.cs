using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class OverlayResizer : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    Vector2 begined, dragging, ended, beginedOffsetMax, beginedThis;
    public RectTransform target;
    void Start ()
    {
        target.offsetMax = new (-(target.parent as RectTransform).rect.width, target.offsetMin.y);
        // DebugOverlay.Instance?.GetOrAddItem<DebugButton>("dbg_close").Setup("Collapse", () => { target.offsetMax = new (-(target.parent as RectTransform).rect.width, target.offsetMin.y); });
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        begined = eventData.position;
        beginedOffsetMax = target.offsetMax;
        beginedThis = (this.transform as RectTransform).anchoredPosition;
    }

    public void OnDrag(PointerEventData eventData)
    {
        dragging = eventData.position;
        var dragged = dragging - begined;
        target.offsetMax = new (ClampOverlayWidth(target.offsetMax.x, dragged), target.offsetMin.y);
        (this.transform as RectTransform).anchoredPosition = beginedThis + dragged * Vector2.up;
        // DebugOverlay.Instance?.GetOrAddItem<DebugNamedLabel>("dbg_drag").Setup("Dragging", dragging.ToString());
    }

    float ClampOverlayWidth (float x, Vector2 dragged)
    {
        x = beginedOffsetMax.x + dragged.x;
        var min = -(target.parent as RectTransform).rect.width;
        var max = -144;
        if (x > max) x = max;
        else if (x < min + 72) x = min;
        return x;
    }
}
