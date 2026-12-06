using UnityEngine;

public class AmmoValidator : MonoBehaviour, IPurchaseValidator
{
    [SerializeField] private WeaponHolder weaponHolder;

    // 1. PurchasePoint lo consulta antes de cobrar
    public bool CanAcceptOffer(int amount)
    {
        if (weaponHolder == null || weaponHolder.CurrentWeapon == null)
            return false;

        return !weaponHolder.CurrentWeapon.IsAmmoFull;
    }

    // 2. Lo conectas al evento On Purchased (Int32) de PurchasePoint
    public void GiveAmmoToCurrentWeapon(int amount)
    {
        if (weaponHolder != null && weaponHolder.CurrentWeapon != null)
        {
            // Usa aquí el nombre exacto de tu método en Weapon.cs para sumar balas
            weaponHolder.CurrentWeapon.RecibeAmmo(amount);
        }
    }
}