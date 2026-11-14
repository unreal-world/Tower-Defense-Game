using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentPanel : BaseUIPanel
{
    [SerializeField] private Button _closeBtn;
    [SerializeField] private HeroStatsUI _heroStatsUI;

    private void Awake()
    {
        if (_heroStatsUI == null)
        {
            _heroStatsUI = GetComponentInChildren<HeroStatsUI>(true);
        }
    }

    private void Start()
    {
        if (_closeBtn != null)
        {
            _closeBtn.onClick.AddListener(HidePanel);
        }
    }

    private void OnEnable()
    {
        // Lắng nghe khi quá trình kéo thả item kết thúc
        DraggableItem.OnItemDragEnd += RefreshEquipmentStats;
        UpdateHeroStatsFromEquipment();
    }

    private void OnDisable()
    {
        // Hủy lắng nghe
        DraggableItem.OnItemDragEnd -= RefreshEquipmentStats;
    }

    public override void ShowPanel()
    {
        base.ShowPanel();

        // Cập nhật lại chỉ số Hero từ các trang bị hiện có
        UpdateHeroStatsFromEquipment();
    }

    private void RefreshEquipmentStats()
    {
        // Chờ đến cuối frame để đảm bảo Hierarchy của Unity đã cập nhật xong vị trí mới của item
        StartCoroutine(RefreshDelayed());
    }

    private IEnumerator RefreshDelayed()
    {
        yield return new WaitForEndOfFrame();
        UpdateHeroStatsFromEquipment();
    }

    private void UpdateHeroStatsFromEquipment()
    {
        HeroManager hero = FindObjectOfType<HeroManager>(true);
        if (hero != null)
        {
            hero.UpdateEquipmentStats();
        }

        if (_heroStatsUI != null)
        {
            _heroStatsUI.UpdateStats();
        }
    }
}
