using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class FloatingJoystick : Joystick
{
    protected override void Start()
    {
        base.Start();
        background.gameObject.SetActive(false);
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        base.OnPointerDown(eventData);
        background.anchoredPosition = ScreenPointToAnchoredPosition(eventData.position);
        background.gameObject.SetActive(true);
        Debug.Log($"Pointer Down at: {eventData.position}"); // Debug
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        base.OnPointerUp(eventData);
        background.gameObject.SetActive(false);
        Debug.Log("Pointer Up"); // Debug
    }

    public override void OnDrag(PointerEventData eventData)
    {
        base.OnDrag(eventData);
        Vector2 direction = (eventData.position - RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, background.position));
        input = (direction.magnitude > handleRange) ? direction.normalized : direction / handleRange;
        ClampJoystick();
        handle.anchoredPosition = input * handleRange * background.sizeDelta / canvas.scaleFactor;

        Debug.Log($"Dragging at: {eventData.position}, Input: {input}"); // Debug
    }

    private void ClampJoystick()
    {
        if (input.magnitude > 1)
        {
            input = input.normalized;
        }
    }
}