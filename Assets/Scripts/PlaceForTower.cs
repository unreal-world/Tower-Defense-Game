using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaceForTower : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Color _hoverColor;
    [SerializeField] private GameObject _buildUI; // Thêm reference đến UI của từng ô

    public GameObject _towerObj;
    private RangerTower _rangerTower;
    private Color _startColor;

    private void Start()
    {
        _startColor = _spriteRenderer.color;
    }

    private void OnMouseEnter()
    {
        // Bỏ qua nếu chuột đang nằm trên UI
        if (UIManager.Instance != null && UIManager.Instance.IsHoveringUI()) 
            return;

        // Bỏ qua nếu menu BuildUI của ô vuông này đang được bật
        if (_buildUI != null && _buildUI.activeSelf) 
            return;

        _spriteRenderer.color = _hoverColor;
    }

    private void OnMouseExit()
    {
        _spriteRenderer.color = _startColor;
    }

    private void OnMouseDown()
    {
        if (UIManager.Instance.IsHoveringUI())
            return;
        
        if (_towerObj != null)
        {
            // Khi bấm vào tháp đã đặt => đóng trạng thái chờ chọn tháp (nếu có)
            BuildManager.Instance.CancelPlacement();
            _rangerTower.OpenUpgradeUI();
            return;
        }
        
        // Chưa có tháp => mở UI shop chọn loại tháp,
        // sau đó người chơi chọn 1 ô => BuildManager sẽ spawn tower.
        if (_buildUI != null) 
        {
            _buildUI.SetActive(true);
            _spriteRenderer.color = _startColor; // Cụp hiệu ứng sáng hover ngay khi vừa bật UI
        }
            
        BuildManager.Instance.RequestPlacement(this);
    }

    public void PlaceTowerFromSelection(Tower towerToBuild)
    {
        if (towerToBuild == null)
            return;

        if (_towerObj != null)
            return;

        _towerObj = Instantiate(towerToBuild.prefab, transform.position, Quaternion.identity);
        _rangerTower = _towerObj.GetComponent<RangerTower>();

        // Set reference cho UpgradeTowerManager
        UpgradeTowerManager upgradeManager = _towerObj.GetComponent<UpgradeTowerManager>();
        if (upgradeManager != null)
            upgradeManager.SetPlaceForTower(this);

        // Hide the placeholder sprite after building the tower
        if (_spriteRenderer != null)
            _spriteRenderer.enabled = false;
    }

    public bool HasTower => _towerObj != null;

    public void SetTowerObject(GameObject towerObject)
    {
        _towerObj = towerObject;
        _rangerTower = _towerObj.GetComponent<RangerTower>();
        
        // Set reference cho UpgradeTowerManager
        UpgradeTowerManager upgradeManager = _towerObj.GetComponent<UpgradeTowerManager>();
        if (upgradeManager != null)
        {
            upgradeManager.SetPlaceForTower(this);
        }
    }

    public void CloseBuildUI()
    {
        if (_buildUI != null) 
            _buildUI.SetActive(false);
    }

    // Hàm này sẽ dùng để gán vào sự kiện On Click() của 4 Nút trên giao diện
    public void BuildTower(int towerIndex)
    {
        BuildManager.Instance.SetSelectedTower(towerIndex);
    }
}
