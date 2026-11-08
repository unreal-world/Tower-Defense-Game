using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeTowerManager : MonoBehaviour
{
    [SerializeField] private GameObject _nextLevelPrefab;

    private BaseTower _baseTower;
    private PlaceForTower _placeForTower;

    public bool HasNextLevel => _nextLevelPrefab != null;
    public GameObject NextLevelPrefab => _nextLevelPrefab;

    private void Start()
    {
        _baseTower = GetComponent<BaseTower>();
        
        if (_baseTower == null)
        {
            Debug.LogError("UpgradeTowerManager phải được gắn cùng GameObject với BaseTower!");
        }
    }

    public void SetPlaceForTower(PlaceForTower placeForTower)
    {
        _placeForTower = placeForTower;
    }

    public PlaceForTower GetPlaceForTower()
    {
        return _placeForTower;
    }

    public void UpgradeTower()
    {
        if (_nextLevelPrefab == null)
        {
            Debug.LogWarning("Next Level Prefab không được thiết lập!");
            return;
        }
        
        if (_placeForTower == null)
        {
            Debug.LogError("PlaceForTower không tìm thấy!");
            return;
        }

        Vector3 currentPosition = transform.position;
        Quaternion currentRotation = transform.rotation;
        PlaceForTower placeForTower = _placeForTower;
        Transform placeForTowerTransform = placeForTower.transform;
        
        // Instantiate tower mới từ prefab (set parent thành PlaceForTower)
        GameObject newTowerObject = Instantiate(_nextLevelPrefab, currentPosition, currentRotation, placeForTowerTransform);
        
        // Transfer states form old tower to new tower
        BaseTower newTower = newTowerObject.GetComponent<BaseTower>();
        if (_baseTower != null && newTower != null)
        {
            _baseTower.TransferStateTo(newTower);
        }
        
        // Mọi thứ hoàn tất thì destroy tower cũ
        Destroy(gameObject);
        
        // Update lại reference trong PlaceForTower
        placeForTower.SetTowerObject(newTowerObject);
    }
}
