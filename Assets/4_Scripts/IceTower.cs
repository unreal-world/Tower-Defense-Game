using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class IceTower : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LayerMask _enemyMask;

    [Header("Attributes")]
    [SerializeField] private float _targetRange = 4f;
    [SerializeField] private float _attackPerSecond = 0.25f;
    [SerializeField] private float _freezeTime = 1f;

    private float _fireCooldown;

    private void Update()
    {
       _fireCooldown += Time.deltaTime;

       if (_fireCooldown >= 1f / _attackPerSecond)
       {
           FreezeEnemies();
           _fireCooldown = 0f;
       }
    }

    private void FreezeEnemies()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, _targetRange, (Vector2) transform.position, 0f, _enemyMask);

        if (hits.Length > 0)
        {
            foreach (RaycastHit2D hit in hits)
            {
                EnemyMovement enemyMovement = hit.transform.GetComponent<EnemyMovement>();
                enemyMovement.UpdateSpeed(0.5f);

                StartCoroutine(ResetEnemySpeed(enemyMovement));
            }
        }
    }

    private IEnumerator ResetEnemySpeed(EnemyMovement enemyMovement)
    {
        yield return new WaitForSeconds(_freezeTime);
        enemyMovement.ResetSpeed();
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red; 
        Gizmos.DrawWireSphere(transform.position, _targetRange);
    }
#endif
}
