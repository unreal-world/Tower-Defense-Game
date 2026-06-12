using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlaceForTower : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Color _hoverColor;
    [SerializeField] private GameObject _buildTowerUI; // Thêm reference đến UI của từng ô

    [Header("Tower Buttons")]
    [SerializeField] private Button _rangerButton;
    [SerializeField] private Button _mageButton;
    [SerializeField] private Button _guardianButton;
    [SerializeField] private Button _catapultButton;

    private Color _startColor;

    public GameObject _towerObj;
    public bool HasTower => _towerObj != null;

    private void Start()
    {
        _startColor = _spriteRenderer.color;

        if (_rangerButton != null) _rangerButton.onClick.AddListener(() => BuildTower(0));
        if (_mageButton != null) _mageButton.onClick.AddListener(() => BuildTower(1));
        if (_guardianButton != null) _guardianButton.onClick.AddListener(() => BuildTower(2));
        if (_catapultButton != null) _catapultButton.onClick.AddListener(() => BuildTower(3));
    }

    private void OnMouseEnter()
    {
        // Bỏ qua nếu chuột đang nằm trên UI
        if (UIManager.Instance != null && UIManager.Instance.IsHoveringUI())
            return;

        // Bỏ qua nếu menu BuildUI của ô vuông này đang được bật
        if (_buildTowerUI != null && _buildTowerUI.activeSelf)
            return;

        _spriteRenderer.color = _hoverColor;
    }

    private void OnMouseExit()
    {
        _spriteRenderer.color = _startColor;
    }

    private void OnMouseUpAsButton()
    {
        if (UIManager.Instance.IsHoveringUI())
            return;

        if (_towerObj != null)
        {
            // Khi bấm vào tháp đã đặt => mở/đóng UI nâng cấp thông qua BuildManager
            BaseTower baseTower = _towerObj.GetComponent<BaseTower>();
            if (baseTower != null)
            {
                BuildManager.Instance.ToggleUpgradeUI(baseTower);
                if (SelectionManager.Instance != null)
                {
                    SelectionManager.Instance.Select(baseTower);
                }
            }
            return;
        }

        // Chưa có tháp => mở UI shop chọn loại tháp,
        // sau đó người chơi chọn 1 ô => BuildManager sẽ spawn tower.
        if (_buildTowerUI != null)
        {
            _buildTowerUI.SetActive(true);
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

        BaseTower baseTower = _towerObj.GetComponent<BaseTower>();
        if (baseTower != null)
            baseTower.SetPlaceForTower(this);

        // Set reference cho UpgradeTowerManager
        UpgradeTowerManager upgradeManager = _towerObj.GetComponent<UpgradeTowerManager>();
        if (upgradeManager != null)
            upgradeManager.SetPlaceForTower(this);

        // Hide the placeholder sprite after building the tower
        if (_spriteRenderer != null)
            _spriteRenderer.enabled = false;
    }

    public void SetTowerObject(GameObject towerObject)
    {
        _towerObj = towerObject;

        BaseTower baseTower = _towerObj.GetComponent<BaseTower>();
        if (baseTower != null)
            baseTower.SetPlaceForTower(this);

        // Set reference cho UpgradeTowerManager
        UpgradeTowerManager upgradeManager = _towerObj.GetComponent<UpgradeTowerManager>();
        if (upgradeManager != null)
        {
            upgradeManager.SetPlaceForTower(this);
        }
    }

    public void ClearTower()
    {
        _towerObj = null;
        if (_spriteRenderer != null)
        {
            _spriteRenderer.enabled = true; // Hiện lại cục đất
            _spriteRenderer.color = _startColor;
        }
    }

    public void CloseBuildUI()
    {
        if (_buildTowerUI != null)
            _buildTowerUI.SetActive(false);
    }

    public void BuildTower(int towerIndex)
    {
        BuildManager.Instance.SetSelectedTower(towerIndex);
    }
}
