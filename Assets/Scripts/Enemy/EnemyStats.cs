using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class EnemyStats : UnitStats
{
    [SerializeField] private List<GameObject> dropList;

    public override void Hit(float damage)
    {
        base.Hit(damage);

        if (currentHP <= 0)
        {
            if (dropList.Count > 0)
            {
                int index = Random.Range(0, dropList.Count);
                GameObject drop = Instantiate(dropList[index], transform.position, Quaternion.identity);
                drop.GetComponent<PickupItem>().interactSaveItemID = Counter.Instance.UpdateCount();
                drop.transform.parent = null;
            }
            Destroy(gameObject);
        }
    }
}
