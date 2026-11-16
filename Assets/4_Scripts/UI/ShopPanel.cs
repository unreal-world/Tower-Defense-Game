using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopPanel : BaseUIPanel
{
    [Header("UI References")]
    [SerializeField] private Button _closeBtn;
    [SerializeField] private Transform _gridContainer;

    [Header("Shop Item Prefabs")]
    [SerializeField] private List<GameObject> _itemPrefabs = new List<GameObject>();

    private bool _isLoaded = false;

    private void Awake()
    {
        if (_gridContainer == null)
        {
            GridLayoutGroup grid = GetComponentInChildren<GridLayoutGroup>(true);
            if (grid != null)
                _gridContainer = grid.transform;
        }
    }

    private void Start()
    {
        if (_closeBtn != null)
        {
            _closeBtn.onClick.AddListener(HidePanel);
        }

        LoadShopItems();
    }

    public override void ShowPanel()
    {
        base.ShowPanel();
        LoadShopItems();
    }

    public void LoadShopItems()
    {
        if (_isLoaded || _gridContainer == null || _itemPrefabs == null || _itemPrefabs.Count == 0)
            return;

        int count = Mathf.Min(_gridContainer.childCount, _itemPrefabs.Count);
        for (int i = 0; i < count; i++)
        {
            GameObject prefab = _itemPrefabs[i];
            if (prefab == null) continue;

            Transform slot = _gridContainer.GetChild(i);
            GameObject itemObj = Instantiate(prefab, slot, false);
            itemObj.name = prefab.name;

            DraggableItem draggable = itemObj.GetComponent<DraggableItem>();
            if (draggable != null)
                draggable.enabled = false;
        }

        _isLoaded = true;
    }
}
