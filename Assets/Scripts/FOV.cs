using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FOV : MonoBehaviour
{
    [SerializeField] public float radius;

    [Range(0, 360)]
    [SerializeField] public float angle;

    [SerializeField] public GameObject target;
    [SerializeField] private LayerMask targetMask;

    [SerializeField] public bool canSeeTarget;

    private Transform targetTransform;
    private bool isEnemyOwner = false;
    private Enemy enemy;

    private void Start()
    {
        StartCoroutine(FOVRoutine());
        isEnemyOwner = TryGetComponent(out enemy);
    }

    private IEnumerator FOVRoutine()
    {
        float delay = 0.3f;
        WaitForSeconds wait = new WaitForSeconds(delay);

        while (true)
        {
            yield return wait;

            FieldOfViewCheck();
        }
    }

    private void FieldOfViewCheck()
    {
        Collider2D[] rangeCheck = Physics2D.OverlapCircleAll(transform.position, radius, targetMask);
        if (rangeCheck.Length > 0)
        {
            target = rangeCheck[0].gameObject;
            targetTransform = target.transform;

            Vector3 directionToTarget = (targetTransform.position - transform.position).normalized;

            if (Vector2.Angle(transform.forward, directionToTarget) < angle / 2)
            {
                float distanceToTarget = Vector2.Distance(transform.position, targetTransform.position); // 0,732
                Vector2 center = new Vector2(transform.position.x, transform.position.y + 0.1f);

                if (isEnemyOwner)
                {
                    enemy.target = target;
                }
                else 
                {
                    Messanger.playerCanSeeTarget?.Invoke(target);
                }
            }
        }
        else 
        {
            target = null;
            if (!isEnemyOwner)
                Messanger.playerCanSeeTarget?.Invoke(null);
        }
    }
}
