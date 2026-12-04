using UnityEngine;
using UnityEngine.UI;

public class TotemHud : MonoBehaviour
{
    [SerializeField ]private Image healthBar;
    [SerializeField ]private Image shieldBar;

    [SerializeField] private Totem totem;


    void OnEnable()
    {
        if (totem == null)return;
        
        totem.HealthUpdated+=UpdateHealthTotem;
        totem.ShieldUpdated+=UpdateShieldTotem;
        
    }

    void OnDisable()
    {
        if (totem == null)return;
        
        totem.HealthUpdated-=UpdateHealthTotem;
        totem.ShieldUpdated-=UpdateShieldTotem;

        
    }


    void UpdateHealthTotem(int health,int maxHealth)
    {
        if (healthBar == null||totem==null)return;

        healthBar.fillAmount=(float)health/maxHealth;

        
    }
    
    void UpdateShieldTotem(int shield, int maxShield)
    {
        if(shieldBar==null||totem==null)return;

        shieldBar.fillAmount=(float)shield/maxShield;
    }
}
