using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Menu : MonoBehaviour
{
   [Header("References")]
    [SerializeField] TextMeshProUGUI _currencyText;
    [SerializeField] Animator animator;

    private bool _isMenuOpen = true;

    public void ToggleMenu()
    {
        _isMenuOpen = !_isMenuOpen;
        animator.SetBool("isMenuOpen", _isMenuOpen);
    }

    private void OnGUI()
    {
        _currencyText.text = LevelManager.Instance.currency.ToString();
    }
}
