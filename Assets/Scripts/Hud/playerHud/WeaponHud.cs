using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WeaponHud : MonoBehaviour
{
    [Header("Weapon and Bullets")]
    [SerializeField] private Weapon weapon;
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

        if(weapon!=null) weapon.AmmoUpdate+=UpdateAmmo;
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
        if(weapon==null)return;

        weapon.AmmoUpdate-=UpdateAmmo;
        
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
