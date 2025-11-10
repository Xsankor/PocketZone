using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Slider healthBar;

    public void SetupHealthBar(float maxHP) 
    {
        healthBar.maxValue = maxHP;
        healthBar.value = maxHP;        
    }

    public void ChangeHealthBarValue(float currentHP) 
    {        
        healthBar.value = currentHP;
    }
}
