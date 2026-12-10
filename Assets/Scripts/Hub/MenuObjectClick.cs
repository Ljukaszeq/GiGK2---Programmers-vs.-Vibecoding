using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class MenuObjectClick : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Opcjonalne podświetlenie (np. światełko przy najechaniu)")]
    public GameObject hoverVisual;

    [Header("Akcja po kliknięciu")]
    public UnityEvent onClick;

    private void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        if (hoverVisual != null)
            hoverVisual.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverVisual != null)
            hoverVisual.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (hoverVisual != null)
            hoverVisual.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        if (hoverVisual != null)
            hoverVisual.SetActive(false);

        onClick?.Invoke();
    }
}