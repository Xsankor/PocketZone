using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class Weapon 
{
    public GameObject weaponObj;
    public WeaponStats weaponStats;
}

public class WeaponController : MonoBehaviour, ISavedData
{
    [SerializeField] private List<Weapon> weapons;
    [SerializeField] private GameObject bullet;
    [SerializeField] private float shootRate;
    [SerializeField] private Transform muzzle;

    private int itemID = 0;
    private int bulletID = 0;
    private string weaponTitle = "No weapon";

    private int bulletsInMag;
    private int maxBulletsInMag;
    private int carryingBullets;
    private bool isAnyWeaponEquiped = false;

    private void Awake()
    {
        UpdateCarryingAmmo();
    }

    private void OnEnable()
    {
        StartListenMessages();
    }

    private void OnDestroy()
    {
        StopListenMessages();
    }

    private void EquipWeapon(bool isEquip, string nameWeapon) 
    {
        foreach (Weapon weapon in weapons) 
        {
            if (weapon.weaponObj.name == nameWeapon) 
            {
                weapon.weaponObj.SetActive(isEquip);
                isAnyWeaponEquiped = isEquip;

                if (isAnyWeaponEquiped)
                {
                    itemID = weapon.weaponStats.ID;
                    bulletID = weapon.weaponStats.bulletID;
                    bulletsInMag = weapon.weaponStats.bulletsInMag;
                    maxBulletsInMag = weapon.weaponStats.maxBulletInMag;
                    weaponTitle = weapon.weaponStats.name;
                    Inventory.Instance.SetItemAmount(itemID, bulletsInMag);
                }
                else 
                {
                    itemID = 0;
                    bulletID = 0;
                    bulletsInMag = 0;
                    maxBulletsInMag = 0;
                    weaponTitle = "No weapon";
                }

                UpdateCarryingAmmo();
            }
        }
    }

    private void Aim(GameObject target) 
    {
        if (!isAnyWeaponEquiped) return;

        if (target != null)
        {
            Vector3 direction = target.transform.position - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        else 
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    public void Shoot() 
    {
        if (bulletsInMag <= 0 && carryingBullets == 0)
        {
            bulletsInMag = 0;
            return;
        }
        else if (bulletsInMag <= 0 && carryingBullets > 0) 
        {
            bulletsInMag = carryingBullets - maxBulletsInMag >= 0 ? maxBulletsInMag : carryingBullets;
            carryingBullets -= bulletsInMag;
            Inventory.Instance.SetItemAmount(bulletID, carryingBullets);
            UpdateCarryingAmmo();
            return;
        }

        --bulletsInMag;

        Inventory.Instance.SetItemAmount(itemID, bulletsInMag);
        Inventory.Instance.onUpdateAmmoCount?.Invoke(isAnyWeaponEquiped, weaponTitle, bulletsInMag, carryingBullets);

        GameObject currentBullet = Instantiate(bullet, muzzle.transform.position, Quaternion.identity);
        Rigidbody2D rb = currentBullet.GetComponent<Rigidbody2D>();
        rb.velocity = muzzle.right * shootRate;
    }

    private void UpdateCarryingAmmo()
    {
        carryingBullets = Inventory.Instance.GetItemOnInventory(bulletID)?.Amount ?? 0;
        Inventory.Instance.onUpdateAmmoCount?.Invoke(isAnyWeaponEquiped, weaponTitle, bulletsInMag, carryingBullets);
    }

    public void SaveData()
    {
        foreach (Weapon weapon in weapons) 
        {
            DataSaver.Instance.weapons.Add(new WeaponData
            {
                ID = weapon.weaponStats.ID,
                bulletsInMag = weapon.weaponObj.activeSelf ? bulletsInMag : weapon.weaponStats.bulletsInMag
            });
        }
    }

    public void LoadData()
    {
        for (int i = 0; i < weapons.Count; ++i)
        {
            WeaponData wd = DataSaver.Instance.weapons.Find(x => x.ID == weapons[i].weaponStats.ID);
            weapons[i].weaponStats.bulletsInMag = wd.bulletsInMag;
            if (weapons[i].weaponObj.activeSelf)
                bulletsInMag = wd.bulletsInMag;
        }
        
        Inventory.Instance.SetItemAmount(itemID, bulletsInMag);
        UpdateCarryingAmmo();
    }

    private void StopListenMessages()
    {
        Messanger.onNeedLoadData -= LoadData;
        Messanger.onNeedSavedData -= SaveData;

        Messanger.playerCanSeeTarget -= Aim;
        Messanger.onWeaponEquip -= EquipWeapon;
        // Inventory.Instance.onAmmoTake -= UpdateCarryingAmmo;
    }

    private void StartListenMessages()
    {
        Messanger.onNeedLoadData += LoadData;
        Messanger.onNeedSavedData += SaveData;

        Messanger.playerCanSeeTarget += Aim;
        Messanger.onWeaponEquip += EquipWeapon;
        Inventory.Instance.onAmmoTake += UpdateCarryingAmmo;
    }
}
