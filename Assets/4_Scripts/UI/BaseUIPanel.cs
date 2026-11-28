using UnityEngine;

public abstract class BaseUIPanel : MonoBehaviour
{
    [Header("Base Panel Settings")]
    [SerializeField] protected PanelType _panelType;
    public PanelType PanelType => _panelType;

    public virtual void ShowPanel()
    {
        gameObject.SetActive(true);
    }

    public virtual void HidePanel()
    {
        gameObject.SetActive(false);
    }
}
