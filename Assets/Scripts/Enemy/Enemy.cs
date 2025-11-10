using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    public GameObject target = null;
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float rangeAttack;
    [SerializeField] private float damage;
    [SerializeField] private float attackSpeed;
    private Coroutine attackCoroutine;

    private bool isCanMove = true;
    private bool isCanAttack = false;

    private void Update()
    {
        if (target != null) 
            MoveToTarget();

        if (isCanAttack && target != null)
            StartAttack();
        else 
            StopAttack();
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private void MoveToTarget() 
    {
        if (isCanMove)
        {
            Vector2 direction = (target.transform.position - transform.position).normalized;
            rb.MovePosition(rb.position + direction * moveSpeed * Time.deltaTime);
        }

        Vector3 distance = target.transform.position - transform.position;
        if (distance.sqrMagnitude <= rangeAttack)
        {
            isCanAttack = true;
            isCanMove = false;
        }
        else 
        {
            isCanAttack = false;
            isCanMove = true;
        }
    }

    private void StartAttack()
    {
        if (attackCoroutine == null)
            attackCoroutine = StartCoroutine(AttackLoop());
    }

    private void StopAttack()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }
    }

    private IEnumerator AttackLoop()
    {
        while (true)
        {
            target.GetComponent<PlayerStats>().Hit(damage);
            yield return new WaitForSeconds(attackSpeed);
        }
    }
}
