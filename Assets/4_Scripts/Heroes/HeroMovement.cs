using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class HeroMovement : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator _animator;

    private Vector2 movement;
    private bool _isMoving = false;

    // Animator Hashes
    private static readonly int XRun = Animator.StringToHash("XRun");
    private static readonly int YRun = Animator.StringToHash("YRun");
    private static readonly int IdleTag = Animator.StringToHash("Idle");
    private static readonly int RunTag = Animator.StringToHash("Run");

    private void Start()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }

        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
        }
    }

    private void Update()
    {
        // Nhận input từ bàn phím (WASD hoặc phím mũi tên)
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // Chuẩn hóa vector di chuyển để khi đi chéo không bị nhanh hơn
        movement = movement.normalized;

        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        if (_animator == null) return;

        if (movement != Vector2.zero)
        {
            // Snap về 4 hướng chính để Animation (Blend Tree) chạy đúng
            Vector2 cardinalDirection;
            if (Mathf.Abs(movement.x) >= Mathf.Abs(movement.y))
            {
                cardinalDirection = new Vector2(Mathf.Sign(movement.x), 0f);
            }
            else
            {
                cardinalDirection = new Vector2(0f, Mathf.Sign(movement.y));
            }

            _animator.SetFloat(XRun, cardinalDirection.x);
            _animator.SetFloat(YRun, cardinalDirection.y);

            // Chuyển sang trạng thái chạy
            if (!_isMoving)
            {
                _animator.ResetTrigger(IdleTag);
                _animator.SetTrigger(RunTag);
                _isMoving = true;
            }
        }
        else
        {
            // Chuyển sang trạng thái đứng yên
            if (_isMoving)
            {
                _animator.ResetTrigger(RunTag);
                _animator.SetTrigger(IdleTag);
                _isMoving = false;
            }
        }
    }

    private void FixedUpdate()
    {
        // Áp dụng di chuyển lên Rigidbody2D
        rb.velocity = movement * moveSpeed;
    }
}
