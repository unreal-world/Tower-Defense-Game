using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemTestSpawner : MonoBehaviour
{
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

    private void OnEnable()
    {
        LevelManager.OnFirstWaveStarted += HideTestButton;
    }

    private void OnDisable()
    {
        LevelManager.OnFirstWaveStarted -= HideTestButton;
    }

    private void HideTestButton()
    {
        if (_testBtn != null)
            _testBtn.gameObject.SetActive(false);
    }

    private void SpawnRandomItemInItemZone()
    {
        if (_itemZone == null)
        {
            return;
        }

        if (_itemPrefabs == null || _itemPrefabs.Count == 0)
        {
            return;
        }

        // Tìm tất cả các InventorySlot con của ItemZone (kể cả khi slot đang bị deactive)
        InventorySlot[] slots = _itemZone.GetComponentsInChildren<InventorySlot>(true);

        InventorySlot emptySlot = null;
        foreach (var slot in slots)
        {
            // Kiểm tra xem slot này đã chứa DraggableItem nào chưa (tìm cả các item đang deactive)
            if (slot.GetComponentInChildren<DraggableItem>(true) == null)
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
                // Sử dụng overload Instantiate(prefab, parent, instantiateInWorldSpace: false) để giữ UI scale/anchors chuẩn xác
                GameObject spawnedItem = Instantiate(randomPrefab, emptySlot.transform, false);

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
    }
}
