using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public static class Messanger
{
    public static UnityAction<bool> onPlayerInInventory;
    public static UnityAction<int> OnDeleteItem;
    public static UnityAction<Item, int> OnDropItem;

    public static UnityAction<GameObject> playerCanSeeTarget;
    public static UnityAction<GameObject> enemyCanSeeTarget;

    public static UnityAction onPlayerIsDead;
    public static UnityAction<bool, string> onWeaponEquip;

    public static UnityAction onNeedSavedData;
    public static UnityAction onNeedLoadData;
}
