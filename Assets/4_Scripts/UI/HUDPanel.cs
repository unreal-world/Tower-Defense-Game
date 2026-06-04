using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HUDPanel : BaseUIPanel
{
    [Header("In-Game HUD References")]
    [SerializeField] private TextMeshProUGUI _currencyText;
    [SerializeField] private TextMeshProUGUI _levelHealthText;

    [Header("Test Spawner Configurations")]
    [SerializeField] private Button _testBtn;
    [SerializeField] private Transform _itemZone;
    [SerializeField] private List<GameObject> _itemPrefabs;

    private void Start()
    {
        if (_testBtn != null)
        {
            _testBtn.onClick.AddListener(SpawnRandomItemInItemZone);
        }
    }

    private void SpawnRandomItemInItemZone()
    {
        if (_itemZone == null)
        {
            Debug.LogError("ItemZone Transform is not assigned!");
            return;
        }

        if (_itemPrefabs == null || _itemPrefabs.Count == 0)
        {
            Debug.LogError("No item prefabs configured!");
            return;
        }

        // Tìm tất cả các InventorySlot con của ItemZone
        InventorySlot[] slots = _itemZone.GetComponentsInChildren<InventorySlot>();
        
        InventorySlot emptySlot = null;
        foreach (var slot in slots)
        {
            // Kiểm tra xem slot này đã chứa DraggableItem nào chưa
            if (slot.GetComponentInChildren<DraggableItem>() == null)
            {
                emptySlot = slot;
                break;
            }
        }

        if (emptySlot != null)
        {
            // Chọn ngẫu nhiên một item prefab từ danh sách cấu hình
            int randomIndex = Random.Range(0, _itemPrefabs.Count);
            GameObject randomPrefab = _itemPrefabs[randomIndex];

            if (randomPrefab != null)
            {
                GameObject spawnedItem = Instantiate(randomPrefab, emptySlot.transform);
                
                // Cấu hình để item tự động co giãn vừa khít với kích thước của slot
                RectTransform rectTransform = spawnedItem.GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    rectTransform.anchorMin = Vector2.zero;
                    rectTransform.anchorMax = Vector2.one;
                    rectTransform.sizeDelta = Vector2.zero;
                    rectTransform.anchoredPosition = Vector2.zero;
                }
                
                spawnedItem.transform.localPosition = Vector3.zero;
                spawnedItem.transform.localScale = Vector3.one;
                
                // Đảm bảo originalParent của item kéo thả được gán đúng về slot mới tạo
                DraggableItem draggable = spawnedItem.GetComponent<DraggableItem>();
                if (draggable != null)
                {
                    draggable.originalParent = emptySlot.transform;
                }
            }
        }
        else
        {
            Debug.LogWarning("Không còn slot trống nào trong ItemZone!");
        }
    }


    private void OnEnable()
    {
        LevelManager.OnCurrencyChanged += UpdateCurrencyText;
        LevelManager.OnHealthChanged += UpdateLevelHealthText;
    }

    private void OnDisable()
    {
        LevelManager.OnCurrencyChanged -= UpdateCurrencyText;
        LevelManager.OnHealthChanged -= UpdateLevelHealthText;
    }



    private void UpdateCurrencyText(int currency)
    {
        if (_currencyText != null)
        {
            _currencyText.text = $"Currency: {currency}";
        }
    }

    private void UpdateLevelHealthText(int health)
    {
        if (_levelHealthText != null)
        {
            _levelHealthText.text = $"Level Health: {health}";
        }
    }

}
