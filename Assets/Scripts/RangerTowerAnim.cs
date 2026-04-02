using System.Collections;
using UnityEngine;

public class RangerTowerAnim : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private GameObject _flipPoint;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _shootAnimationDuration = 0.2f;

    private Animator _animator;
    private bool _isAnimating = false;

    private void Start()
    {
        _animator = GetComponentInChildren<Animator>();
    }

    public void PlayShootAnimation()
    {
        if (_isAnimating == false)
        {
            _animator.SetTrigger("Shoot");
            StartCoroutine(AnimationCooldown());
        }
    }

    public void FlipTowardsTarget(Transform target)
    {
        if (target == null)
            return;

        if (target.position.x < _flipPoint.transform.position.x)
        {
            _animator.SetBool("IsLeftSide", true); //left is default, so no need to flip
            _firePoint.localPosition = new Vector3(-Mathf.Abs(_firePoint.localPosition.x), _firePoint.localPosition.y, _firePoint.localPosition.z);
        }
        else
        {
            _animator.SetBool("IsLeftSide", false);
            _firePoint.localPosition = new Vector3(Mathf.Abs(_firePoint.localPosition.x), _firePoint.localPosition.y, _firePoint.localPosition.z);
        }
    }

    private IEnumerator AnimationCooldown()
    {
        _isAnimating = true;
        yield return new WaitForSeconds(_shootAnimationDuration);
        _isAnimating = false;
    }
}
