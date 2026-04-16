using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    private bool _isHoveringUI;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public void SetHoveringState(bool state)
    {
        _isHoveringUI = state;
    }

    public bool IsHoveringUI()
    {
        if (_isHoveringUI) return true;

        if (EventSystem.current != null)
        {
            return EventSystem.current.IsPointerOverGameObject();
        }

        return false;
    }
}
