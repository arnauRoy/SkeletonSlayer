using UnityEngine;

public class WeaponPurchaseBridge : MonoBehaviour, IPurchaseValidator
{
    [SerializeField] private WeaponHolder weaponHolder;
    [SerializeField] private GameObject weaponPrefabToBuy;

    // 1. PurchasePoint lo llama solo: evita que compres el mismo arma si ya la llevas puesta
    public bool CanAcceptOffer(int amount)
    {
        if (weaponHolder == null || weaponPrefabToBuy == null) return false;
        
        // Evita recompra si ya tienes ese mismo prefab equipado
        return weaponHolder.CurrentWeapon == null 
            || weaponHolder.CurrentWeapon.name != weaponPrefabToBuy.name;
    }

    // 2. Método void para conectarlo al evento On Purchased del Inspector
    public void EquipPurchasedWeapon()
    {
        if (weaponHolder != null && weaponPrefabToBuy != null)
        {
            weaponHolder.EquipWeapon(weaponPrefabToBuy);
            // Ajusta el nombre para que coincida con el prefab original (Instantiate añade "(Clone)")
            weaponHolder.CurrentWeapon.name = weaponPrefabToBuy.name;
        }
    }
}