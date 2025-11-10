using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BulletCountUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI gunTitle;
    [SerializeField] private TextMeshProUGUI bulletCount;

    private void Awake()
    {
        Inventory.Instance.onUpdateAmmoCount += ChangeBulletCountInfo;
    }

    private void ChangeBulletCountInfo(bool isEquip, string name, int curBulletInMag = 0, int allBullet = 0) 
    {
        bulletCount.gameObject.SetActive(isEquip);
        gunTitle.text = name;

        if (isEquip) 
        {
            bulletCount.text = $"{curBulletInMag} / {allBullet}";
        }
    }
}
