using System.Collections;
using UnityEngine;

public class RangerTowerAnim : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private GameObject _flipPoint;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private Animator _rangerTowerAnimator;

    private bool _isAnimating = false;
    private float _shootAnimationDuration = 0.2f;

    public void PlayShootAnimation()
    {
        if (_isAnimating == false)
        {
            _rangerTowerAnimator.SetTrigger("Shoot");
            StartCoroutine(AnimationCooldown());
        }
    }

    public void FlipTowardsTarget(Transform target)
    {
        if (target == null)
            return;

        if (target.position.x < _flipPoint.transform.position.x)
        {
            _rangerTowerAnimator.SetBool("IsLeftSide", true); //left is default, so no need to flip
            _firePoint.localPosition = new Vector3(-Mathf.Abs(_firePoint.localPosition.x), _firePoint.localPosition.y, _firePoint.localPosition.z);
        }
        else
        {
            _rangerTowerAnimator.SetBool("IsLeftSide", false);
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
