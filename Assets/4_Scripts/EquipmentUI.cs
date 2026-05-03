using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentUI : MonoBehaviour
{
    [SerializeField] private Button _closeBtn;

    private void Start()
    {
        _closeBtn.onClick.AddListener(Hide);
    }

    public void Show() => gameObject.SetActive(true);

    private void Hide() => gameObject.SetActive(false);
}
