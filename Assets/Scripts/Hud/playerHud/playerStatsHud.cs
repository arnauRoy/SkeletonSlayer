using UnityEngine;
using UnityEngine.UI;

public class playerStatsHud : MonoBehaviour
{   
    [Header("Image-Bar")]
    [SerializeField ]private Image healthBar;

    [SerializeField ]private Image shieldBar;

    [Header("Player")]
    [SerializeField] private Player player;

    void OnEnable()
    {   
        if(player==null)return;

        //Subscriciones de cambios
        player.HealthUpdated+=UpdateHealth;
        player.ShieldUpdated+=UpdateShield;
        UpdateHealth(player.Health,player.MaxHealth);
        UpdateShield(player.Shield,player.MaxShield);
    }
    void OnDisable()
    {   
        if(player==null)return;
        
        player.HealthUpdated-=UpdateHealth;
        player.ShieldUpdated-=UpdateShield;
    }

     private void UpdateHealth(int health, int maxHealth)
    {
        if(healthBar==null) return;
        healthBar.fillAmount=(float)health/maxHealth;
    }

    private void UpdateShield(int shield, int maxShield)
    {
        if(shieldBar==null) return;
        shieldBar.fillAmount=(float)shield/maxShield;
    }
}
