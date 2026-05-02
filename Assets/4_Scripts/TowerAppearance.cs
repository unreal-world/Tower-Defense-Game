using UnityEngine;
using DG.Tweening; 

public class TowerAppearance : MonoBehaviour
{
    [Header("Settings")]
    public float duration = 0.5f;
    public float startScale = 0f;
    public Ease appearanceEase = Ease.OutBack; // Tạo độ nảy ở cuối hành động

    void OnEnable() // Chạy mỗi khi trụ được tạo ra hoặc kích hoạt
    {
        PlaySpawnEffect();
    }

    public void PlaySpawnEffect()
    {
        // 1. Reset scale về giá trị ban đầu (thường là 0)
        transform.localScale = Vector3.one * startScale;

        // 2. Thực hiện Tween phóng to lên 1
        transform.DOScale(1f, duration)
                 .SetEase(appearanceEase)
                 .SetUpdate(true); // Đảm bảo hoạt động ngay cả khi game đang pause (nếu cần)
    }
}