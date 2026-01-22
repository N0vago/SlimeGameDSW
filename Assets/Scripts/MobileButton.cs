using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class MobileButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public UnityEvent OnPointerDownEvent;
    public UnityEvent OnPointerUpEvent;

    public void OnPointerDown(PointerEventData eventData)
    {
        OnPointerDownEvent?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        OnPointerUpEvent?.Invoke();
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData != null && eventData.pointerPress != null)
            OnPointerUpEvent?.Invoke();
    }
}