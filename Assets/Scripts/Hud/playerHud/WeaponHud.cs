using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WeaponHud : MonoBehaviour
{
    [Header("Weapon and Bullets")]

    [SerializeField] private WeaponHolder weaponHolder;
    private Weapon weapon;
    [SerializeField] private TMP_Text totalAmmoText;
    [SerializeField] private TMP_Text ammoInMagazineText;
    [SerializeField] private RawImage crossHair;

    [Header("Grenades")]
    [SerializeField] private TMP_Text grenadeCountText;
    [SerializeField] private ItemData grenadeData;
    [SerializeField] private Image grenadeIcon;
    
    private Inventory playerInventory;

    //---------------Enables---------------
    private void OnEnable()
    {
        EnableGrenades();
        EnableWeapon();
    }

    private void EnableWeapon()
    {
        if(weaponHolder==null)return;

        weaponHolder.WeaponChanged+=SetWeapon;

        // Si el arma ya existía antes de activarse el HUD, la enganchamos directamente
        if (weaponHolder.CurrentWeapon != null)
        {
            SetWeapon(weaponHolder.CurrentWeapon);
        }
    }

    private void EnableGrenades()
    {
        if (grenadeData == null) return;

        // Opcional: asigna automáticamente el icono desde el ScriptableObject si tiene uno
        if (grenadeIcon != null && grenadeData.icon != null)
            grenadeIcon.sprite = grenadeData.icon;

        if (GameSession.Instance != null && GameSession.Instance.Inventory != null)
        {
            playerInventory = GameSession.Instance.Inventory;
            playerInventory.Changed += OnInventoryChanged;

            // Pintar la cantidad actual nada más activarse
            UpdateGrenadeCount(playerInventory.Count(grenadeData));
        }
    }

    void OnDisable()
    {   
        DisableWeapon();
        if(playerInventory!=null)playerInventory.Changed-=OnInventoryChanged;
        
    }
    private void DisableWeapon()
    {
        if (weaponHolder != null)weaponHolder.WeaponChanged-=SetWeapon;
        if(weapon!=null)weapon.AmmoUpdate-=UpdateAmmo;
    }

    //Setters
    private void SetWeapon(Weapon w)
    {
        // 1. Soltamos el arma anterior si la había
        if (weapon != null)
            weapon.AmmoUpdate -= UpdateAmmo;

        weapon = w;

        // 2. Nos suscribimos a la nueva y pintamos su munición actual
        if (weapon != null)
        {
            weapon.AmmoUpdate += UpdateAmmo;
            UpdateAmmo(weapon.Ammo, weapon.AmmoInMagazine); // Usa tus propiedades de Weapon
        }
    }

    
    //---------------Updates con suscripciones---------------
    private void UpdateAmmo(int totalAmmo, int ammoInMagazine)
    { 
        if(totalAmmoText!=null)totalAmmoText.text=totalAmmo.ToString();

        if(ammoInMagazineText!=null)ammoInMagazineText.text=ammoInMagazine.ToString();
        
    }

    public void SetCrosshairVisible(bool isVisible)
    {
        if (crossHair != null)
            crossHair.enabled = isVisible;
    }
    private void OnInventoryChanged(ItemData item, int newAmount)
    {
        // Ignoramos los cambios de otros objetos del inventario
        if (item != grenadeData) return;

        UpdateGrenadeCount(newAmount);
    }

    private void UpdateGrenadeCount(int amount)
    {
        if (grenadeCountText != null)
            grenadeCountText.text = amount.ToString();

        // Atenuar el icono si no quedan granadas
        if (grenadeIcon != null)
        {
            Color c = grenadeIcon.color;
            c.a = amount > 0 ? 1f : 0.55f;
            grenadeIcon.color = c;
        }
    }

}
