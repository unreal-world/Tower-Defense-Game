using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardianTowerAnim : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    private static readonly int OpenDoorTag = Animator.StringToHash("IsDoorOpen");

    public void OpenDoor() => _animator.SetBool(OpenDoorTag, true);

    public void CloseDoor() => _animator.SetBool(OpenDoorTag, false);
}
