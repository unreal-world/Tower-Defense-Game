using UnityEngine;
using DG.Tweening;

public class TowerAppearance : MonoBehaviour
{
    [Header("Settings")]
    public float duration = 0.5f;
    public float startScale = 0f;
    public Ease appearanceEase = Ease.OutBack;

    private Vector3 originalScale;
    private bool isInitialized = false;

    void Awake()
    {
        // 1. Lưu lại kích thước chuẩn của prefab/object để không bị sai lệch
        originalScale = transform.localScale;
        isInitialized = true;
    }

    void OnEnable()
    {
        // Đảm bảo không lỗi nếu OnEnable chạy trước khi Awake kịp gán giá trị
        if (!isInitialized) return;

        PlaySpawnEffect();
    }

    void OnDisable()
    {
        // 2. Tiêu diệt tween khi object bị tắt (về Object Pool) để tránh rò rỉ và báo lỗi
        transform.DOKill();
    }

    public void PlaySpawnEffect()
    {
        // 3. Xóa các hiệu ứng scale cũ đang chạy trên object này (nếu có)
        transform.DOKill();

        // 4. Bắt đầu từ startScale nhưng giữ đúng tỷ lệ của originalScale
        transform.localScale = originalScale * startScale;

        // 5. Phóng to về kích thước gốc thay vì hardcode 1f
        transform.DOScale(originalScale, duration)
                 .SetEase(appearanceEase)
                 .SetUpdate(true);
    }
}