using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParabolArrow : MonoBehaviour
{
    [Header("Cấu hình bay")]
    public float speed = 4f;        // Tốc độ bay
    public float maxHeight = 3f;     // Độ cao cầu vồng tối đa
    public int damage = 1;          // Sát thương gây ra

    [HideInInspector] 
    public Transform target;         // Sẽ được Tower gán vào khi Instantiate

    private Vector3 startPosition;
    private float progress = 0f;     // Tiến trình bay từ 0 đến 1
    private float initialDistance;   // Khoảng cách gốc để tính tốc độ đều

    void Start()
    {
        startPosition = transform.position;

        if (target != null)
        {
            // Tính khoảng cách một lần duy nhất để giữ tốc độ bay không đổi
            initialDistance = Vector3.Distance(startPosition, target.position);
            
            // Nếu mục tiêu quá gần, tránh chia cho 0
            if (initialDistance <= 0) initialDistance = 0.1f; 
        }
        else
        {
            // Nếu lỡ không có mục tiêu, tự xóa để tránh lỗi
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // 1. Kiểm tra mục tiêu (nếu quái chết trước khi đạn trúng)
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        // 2. Cập nhật tiến trình bay (từ 0 -> 1)
        // Công thức: quãng đường = vận tốc * thời gian
        progress += (speed * Time.deltaTime) / initialDistance;

        // 3. Tính toán vị trí theo quỹ đạo Parabol
        // Vị trí đi thẳng (nội suy tuyến tính)
        Vector3 linearPos = Vector3.Lerp(startPosition, target.position, progress);

        // Tính độ cao nhảy vọt lên (hàm bậc 2: 4 * H * t * (1-t))
        float height = 4 * maxHeight * progress * (1f - progress);

        // Vị trí cuối cùng = Vị trí thẳng + Độ cao trục Y
        Vector3 finalPos = new Vector3(linearPos.x, linearPos.y + height, linearPos.z);

        // 4. Xoay mũi tên theo hướng di chuyển
        UpdateRotation(finalPos);

        // 5. Cập nhật vị trí thực tế
        transform.position = finalPos;

        // 6. Kiểm tra khi chạm đích (progress đạt 100%)
        if (progress >= 1f)
        {
            HitTarget();
        }
    }

    private void UpdateRotation(Vector3 nextPos)
    {
        Vector3 direction = nextPos - transform.position;
        if (direction != Vector3.zero)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }

    private void HitTarget()
    {
        // Kiểm tra component Health trên kẻ địch
        EnemyManager enemyHealth = target.GetComponent<EnemyManager>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
        }

        // Hiệu ứng biến mất (có thể thêm Particle Effect nổ ở đây)
        Destroy(gameObject);
    }
}
