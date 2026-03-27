using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
        return _isHoveringUI;
    }
}
