using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentPanel : BaseUIPanel
{
    [SerializeField] private Button _closeBtn;
    [SerializeField] private HeroStatsUI _heroStatsUI;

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
        Debug.Log("[EquipmentPanel] Đang cập nhật chỉ số Hero từ trang bị...");
        HeroManager hero = FindObjectOfType<HeroManager>(true);
        if (hero != null)
        {
            hero.UpdateEquipmentStats();
        }
        else
        {
            Debug.LogWarning("[EquipmentPanel] Không tìm thấy HeroManager trong Scene!");
        }

        if (_heroStatsUI != null)
        {
            _heroStatsUI.UpdateStats();
            Debug.Log("[EquipmentPanel] UI chỉ số đã được yêu cầu cập nhật.");
        }
        else
        {
            Debug.LogWarning("[EquipmentPanel] _heroStatsUI chưa được gán trong Inspector!");
        }
    }
}
