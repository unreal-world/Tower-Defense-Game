using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeTowerManager : MonoBehaviour
{
    [SerializeField] private GameObject _nextLevelPrefab;

    private RangerTower _rangerTower;
    private PlaceForTower _placeForTower;

    private void Start()
    {
        _rangerTower = GetComponent<RangerTower>();
        
        if (_rangerTower == null)
        {
            Debug.LogError("UpgradeTowerManager phải được gắn cùng GameObject với RangerTower!");
        }
    }

    public void SetPlaceForTower(PlaceForTower placeForTower)
    {
        _placeForTower = placeForTower;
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
        
        // Lưu lại thông tin hiện tại
        Transform currentTarget = _rangerTower.GetTarget();
        float currentFireCooldown = _rangerTower.FireCooldown;
        Vector3 currentPosition = transform.position;
        Quaternion currentRotation = transform.rotation;
        PlaceForTower placeForTower = _placeForTower;
        Transform placeForTowerTransform = placeForTower.transform;
        
        // Destroy tower cũ
        Destroy(gameObject);
        
        // Instantiate tower mới từ prefab (set parent thành PlaceForTower)
        GameObject newTowerObject = Instantiate(_nextLevelPrefab, currentPosition, currentRotation, placeForTowerTransform);
        RangerTower newTower = newTowerObject.GetComponent<RangerTower>();
        
        if (newTower != null)
        {
            if (currentTarget != null)
            {
                // Gán target cho tower mới
                newTower.SetTarget(currentTarget);
            }
            
            // Chuyển cooldown từ tower cũ sang
            newTower.SetFireCooldown(currentFireCooldown);
        }
        
        // Update lại reference trong PlaceForTower
        placeForTower.SetTowerObject(newTowerObject);
    }
}
