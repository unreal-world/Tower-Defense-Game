using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;

    [Header("References")]
    //[SerializeField] private GameObject[] _towerPrefabs;
    [SerializeField] private Tower[] _towerPrefabs;

    private int _selectedTower = 0;
    private PlaceForTower _pendingPlaceForTower;
    private BaseTower _selectedUpgradeTower;
    private GuardianTower _towerSettingRallyPoint;
    private int _rallyModeStartFrame;

    private void Awake()
    {
        if (Instance != null)
            return;

        Instance = this;
    }

    private void Update()
    {
        // Nhận diện click chuột trái (hoặc chuột phải) để đóng giao diện
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {
            // Trạng thái chọn điểm tập kết cho tháp
            if (_towerSettingRallyPoint != null)
            {
                // Bỏ qua click chuột ở cùng frame mà người chơi vừa bấm nút Set Rally Point (tránh dính click đúp)
                if (Time.frameCount == _rallyModeStartFrame)
                    return;

                if (Input.GetMouseButtonDown(1)) // Click phải HỦY chọn
                {
                    _towerSettingRallyPoint = null;
                    return;
                }

                if (UIManager.Instance != null && UIManager.Instance.IsHoveringUI())
                    return;

                if (Camera.main != null)
                {
                    Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    bool success = _towerSettingRallyPoint.UpdateRallyPoint(mousePos);
                    
                    if (success)
                    {
                        // Đặt cờ thành công => đóng UI và thoát trạng thái Rally
                        _towerSettingRallyPoint.CloseUpgradeUI();
                        _towerSettingRallyPoint = null;
                    }
                    // Nếu thất bại (success == false), giữ nguyên trạng thái chọn cờ để người chơi chọn lại
                }
                return;
            }

            if (_pendingPlaceForTower == null && _selectedUpgradeTower == null)
                return;

            // Nếu người chơi đang trỏ vào một UI (chẳng hạn nút trên Build UI), bỏ qua
            if (UIManager.Instance != null && UIManager.Instance.IsHoveringUI())
                return;

            // Kiểm tra xem chuột có đang nằm trên một ô đất (PlaceForTower) hay không
            if (Camera.main != null)
            {
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Collider2D[] hits = Physics2D.OverlapPointAll(mousePos);
                
                foreach (var hit in hits)
                {
                    if (hit.GetComponent<PlaceForTower>() != null || hit.GetComponent<BaseTower>() != null)
                    {
                        // Người chơi tự bấm vào một ô đất hoặc tháp, để script của nó tự xử lý
                        return;
                    }
                }
            }

            // Bấm ra ngoài khoảng không, hủy đặt tháp và UI upgrade
            CancelPlacement();
            CancelUpgrade();
        }
    }

    public Tower GetSelectedTower()
    {
        return _towerPrefabs[_selectedTower];
    }

    public void RequestPlacement(PlaceForTower placeForTower)
    {
        if (placeForTower == null)
            return;

        // Nếu bấm sang ô khác thì đóng UI của ô cũ
        if (_pendingPlaceForTower != null && _pendingPlaceForTower != placeForTower)
        {
            _pendingPlaceForTower.CloseBuildUI();
        }

        CancelUpgrade(); // Hủy UI nâng cấp tháp đang mở (nếu có)

        _pendingPlaceForTower = placeForTower;
    }

    public void RequestSetRallyPoint(GuardianTower tower)
    {
        _towerSettingRallyPoint = tower;
        _rallyModeStartFrame = Time.frameCount;
        CancelPlacement(); // Hủy các UI xây tháp đang mở để tránh bị đè click
    }

    public void CancelPlacement()
    {
        if (_pendingPlaceForTower != null)
        {
            _pendingPlaceForTower.CloseBuildUI();
        }

        _pendingPlaceForTower = null;
    }

    public void ToggleUpgradeUI(BaseTower tower)
    {
        if (_selectedUpgradeTower == tower)
        {
            CancelUpgrade();
        }
        else
        {
            SetSelectedUpgradeTower(tower);
            tower.OpenUpgradeUI();
        }
    }

    public void SetSelectedUpgradeTower(BaseTower tower)
    {
        if (_selectedUpgradeTower != null && _selectedUpgradeTower != tower)
        {
            _selectedUpgradeTower.CloseUpgradeUI();
        }
        
        _selectedUpgradeTower = tower;
        CancelPlacement(); // Hủy UI xây tháp đang mở
    }

    public void CancelUpgrade()
    {
        if (_selectedUpgradeTower != null)
        {
            _selectedUpgradeTower.CloseUpgradeUI();
            _selectedUpgradeTower = null;
        }
    }

    public void ClearUpgradeUI(BaseTower tower)
    {
        if (_selectedUpgradeTower == tower)
        {
            _selectedUpgradeTower = null;
        }
    }

    public void SetSelectedTower(int selectedTower)
    {
        if (selectedTower < 0 || selectedTower >= _towerPrefabs.Length)
            return;

        _selectedTower = selectedTower;

        // Nếu đang chờ người chơi chọn tháp cho ô đang được click => build ngay.
        if (_pendingPlaceForTower != null)
            TryBuildPending();
    }

    private void TryBuildPending()
    {
        if (_pendingPlaceForTower == null)
            return;

        Tower towerToBuild = GetSelectedTower();

        if (towerToBuild == null)
            return;

        // Không đủ tiền thì giữ shop mở để người chơi chọn lại.
        if (towerToBuild.cost > LevelManager.Instance.currency)
            return;

        if (!LevelManager.Instance.SpendCurrency(towerToBuild.cost))
            return;

        _pendingPlaceForTower.PlaceTowerFromSelection(towerToBuild);
        CancelPlacement();
    }
}
