using UnityEngine;
using UnityEngine.EventSystems;

public class UIPage : MonoBehaviour
{
    [Tooltip("Default UI element to focus (for controller navigation)")]
    public GameObject defaultSelected;
    public virtual void Open()
    {
        gameObject.SetActive(true);
        SetDefaultSelection();
    }

    public virtual void Close()
    {
        gameObject.SetActive(false);
    }

    public void SetSelectedUIToDefault()
    {
        SetDefaultSelection();
    }

    private void SetDefaultSelection()
    {
        if (defaultSelected != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(defaultSelected);
        }
    }
}
