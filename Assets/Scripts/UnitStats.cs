using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class UnitStats : MonoBehaviour
{
    [SerializeField] private HealthBar healthBar;
    [SerializeField] protected float maxHP;
    [HideInInspector] public float currentHP { get; set; }

    private void Awake()
    {
        currentHP = maxHP;
        healthBar.SetupHealthBar(maxHP);
    }

    public virtual void Hit(float damage) 
    {
        currentHP -= damage;
        healthBar.ChangeHealthBarValue(currentHP);
    }
}
