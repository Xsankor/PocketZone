using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float damage;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.TryGetComponent(out EnemyStats enemy);
            if (enemy != null) 
            {
                enemy.Hit(damage);
            }
            Destroy(gameObject);
        }
    }

    void Awake()
    {
        StartCoroutine(WaitAndDestroy());
    }

    private IEnumerator WaitAndDestroy() 
    {
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }

}
