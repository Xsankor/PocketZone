using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Weapon stats")]
public class WeaponStats : ScriptableObject
{
    public int ID;
    public int bulletID;
    public int bulletsInMag;
    public int maxBulletInMag;
}
