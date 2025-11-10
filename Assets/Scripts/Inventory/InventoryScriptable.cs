using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public enum ItemType { THINGS, HEAL, AMMO, WEAPON, CLOTHES, ALL }

[CreateAssetMenu(fileName = "Inventory database")]
public class InventoryScriptable : ScriptableObject
{
    public List<ItemMapper> ItemDatabase = new List<ItemMapper>();

    [Serializable]
    public class ItemMapper
    {
        public string Title;
        [ReadOnly] public int ID;        
        [Multiline] public string Description;
        public ItemType itemType;
        public Sprite itemIcon;
        public GameObject itemObject;

        [Serializable]
        public class Booleans
        {
            public bool isStackable;
            public bool isUsable;
            public bool isReloaded;
        }

        public Booleans itemToggles = new Booleans();

        [Serializable]
        public class Settings
        {
            public int maxStackItemCount;
            public int healAmount;
        }

        public Settings itemSettings = new Settings();
    }
}
