using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;

    [Header("References")]
    //[SerializeField] private GameObject[] _towerPrefabs;
    [SerializeField] private Tower[] _towerPrefabs;

    [Header("Tower Upgrade UI")]
    [SerializeField] private GameObject _towerUpgradeUIPrefab;
    private TowerUpgradeUI _towerUpgradeUIInstance;

    [Header("Rally Point Indicator")]
    [SerializeField] private Sprite _validRallySprite;
    [SerializeField] private Sprite _invalidRallySprite;
    private GameObject _rallyIndicatorObject;
    private SpriteRenderer _rallyIndicatorRenderer;

    private int _selectedTower = 0;
    private PlaceForTower _pendingPlaceForTower;
    private BaseTower _selectedUpgradeTower;
    private GuardianTower _towerSettingRallyPoint;
    private int _rallyModeStartFrame;

    public bool IsPlacingOrRallying => _pendingPlaceForTower != null || _towerSettingRallyPoint != null;

#if UNITY_EDITOR
    private void OnValidate()
    {
        AutoAssignPrefabsInEditor();
    }

    private void AutoAssignPrefabsInEditor()
    {
        if (_towerUpgradeUIPrefab == null)
        {
            _towerUpgradeUIPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/UI/TowerUpgradeUI.prefab");
        }
    }
#endif

    private void Awake()
    {
        if (Instance != null)
            return;

        Instance = this;

#if UNITY_EDITOR
        AutoAssignPrefabsInEditor();
#endif
    }

    private void EnsureRallyIndicatorExists()
    {
        if (_rallyIndicatorObject == null)
        {
            _rallyIndicatorObject = new GameObject("RallyIndicator");
            _rallyIndicatorRenderer = _rallyIndicatorObject.AddComponent<SpriteRenderer>();
            _rallyIndicatorObject.SetActive(false);
            _rallyIndicatorRenderer.sortingOrder = 100;
        }
        else if (_rallyIndicatorRenderer == null)
        {
            _rallyIndicatorRenderer = _rallyIndicatorObject.GetComponent<SpriteRenderer>();
            if (_rallyIndicatorRenderer == null)
                _rallyIndicatorRenderer = _rallyIndicatorObject.AddComponent<SpriteRenderer>();
        }
    }

    private void Update()
    {
        if (_towerSettingRallyPoint != null)
        {
            if (Camera.main != null)
            {
                EnsureRallyIndicatorExists();
                _rallyIndicatorObject.SetActive(true);

                Vector3 mousePos3D = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                // Đặt Z = -5 để chắc chắn nó không bị lấp sau background hoặc ngoài Camera
                _rallyIndicatorObject.transform.position = new Vector3(mousePos3D.x, mousePos3D.y, -5f);

                bool isValid = _towerSettingRallyPoint.IsValidRallyPoint(mousePos3D);
                
                if (_validRallySprite != null || _invalidRallySprite != null)
                {
                    _rallyIndicatorRenderer.sprite = isValid ? _validRallySprite : _invalidRallySprite;
                    _rallyIndicatorRenderer.color = Color.white;
                }
                else
                {
                    // Đề phòng bạn chưa gán ảnh, nó sẽ hiển thị bằng một hình cơ bản đổi màu
                    _rallyIndicatorRenderer.color = isValid ? new Color(0, 1, 0, 0.5f) : new Color(1, 0, 0, 0.5f);
                }

                _rallyIndicatorRenderer.sortingOrder = 32767;

                // Đồng bộ Sorting Layer với tháp để chắc chắn không bị background đè lên
                SpriteRenderer towerSprite = _towerSettingRallyPoint.GetComponentInChildren<SpriteRenderer>();
                if (towerSprite != null)
                {
                    _rallyIndicatorRenderer.sortingLayerID = towerSprite.sortingLayerID;
                }
            }
        }
        else
        {
            if (_rallyIndicatorObject != null && _rallyIndicatorObject.activeSelf)
                _rallyIndicatorObject.SetActive(false);
        }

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
                    CancelRallyPoint();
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
                        GuardianTower targetTower = _towerSettingRallyPoint;
                        CancelRallyPoint();
                        targetTower.CloseUpgradeUI();
                        if (_selectedUpgradeTower == targetTower)
                            _selectedUpgradeTower = null;
                    }
                    else
                    {
                        // Nếu bấm vào một ô PlaceForTower (hoặc tháp khác) thì hủy chế độ chọn Rally
                        Collider2D[] hits = Physics2D.OverlapPointAll(mousePos);
                        foreach (var hit in hits)
                        {
                            if (hit.GetComponent<PlaceForTower>() != null || hit.GetComponent<BaseTower>() != null)
                            {
                                CancelRallyPoint();
                                break;
                            }
                        }
                    }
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

        CancelRallyPoint();
        CancelUpgrade(); // Hủy UI nâng cấp tháp đang mở (nếu có)

        _pendingPlaceForTower = placeForTower;
    }

    public void RequestSetRallyPoint(GuardianTower tower)
    {
        _towerSettingRallyPoint = tower;
        _rallyModeStartFrame = Time.frameCount;
        CancelPlacement(); // Hủy các UI xây tháp đang mở để tránh bị đè click
    }

    public void CancelRallyPoint()
    {
        bool wasRallying = _towerSettingRallyPoint != null;
        _towerSettingRallyPoint = null;
        if (_rallyIndicatorObject != null && _rallyIndicatorObject.activeSelf)
        {
            _rallyIndicatorObject.SetActive(false);
        }

        if (wasRallying && _towerUpgradeUIInstance != null && _towerUpgradeUIInstance.gameObject.activeSelf)
        {
            _towerUpgradeUIInstance.SetButtonsHiddenForRally(false);
        }
    }

    public void CancelPlacement()
    {
        if (_pendingPlaceForTower != null)
        {
            _pendingPlaceForTower.CloseBuildUI();
        }

        _pendingPlaceForTower = null;
    }

    public void ShowTowerUpgradeUI(BaseTower tower)
    {
        if (tower == null) return;

        if (_towerUpgradeUIInstance == null)
        {
            if (_towerUpgradeUIPrefab == null)
            {
                Debug.LogWarning("BuildManager: _towerUpgradeUIPrefab chưa được gán!");
                return;
            }

            GameObject uiObj = Instantiate(_towerUpgradeUIPrefab);
            uiObj.name = _towerUpgradeUIPrefab.name;
            _towerUpgradeUIInstance = uiObj.GetComponent<TowerUpgradeUI>();
            if (_towerUpgradeUIInstance == null)
            {
                _towerUpgradeUIInstance = uiObj.AddComponent<TowerUpgradeUI>();
            }
        }

        _towerUpgradeUIInstance.ShowForTower(tower);
    }

    public void HideTowerUpgradeUI(BaseTower tower)
    {
        if (_towerUpgradeUIInstance != null && (tower == null || _towerUpgradeUIInstance.CurrentTower == tower))
        {
            _towerUpgradeUIInstance.Hide();
        }

        ClearUpgradeUI(tower);
    }

    public void ToggleUpgradeUI(BaseTower tower)
    {
        CancelRallyPoint();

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
        CancelRallyPoint();

        if (_selectedUpgradeTower != null && _selectedUpgradeTower != tower)
        {
            _selectedUpgradeTower.CloseUpgradeUI();
        }
        
        _selectedUpgradeTower = tower;
        CancelPlacement(); // Hủy UI xây tháp đang mở
    }

    public void CancelUpgrade()
    {
        CancelRallyPoint();

        if (_selectedUpgradeTower != null)
        {
            _selectedUpgradeTower.CloseUpgradeUI();
            _selectedUpgradeTower = null;
        }
    }

    public void ClearUpgradeUI(BaseTower tower)
    {
        if (_towerSettingRallyPoint == tower)
        {
            CancelRallyPoint();
        }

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
