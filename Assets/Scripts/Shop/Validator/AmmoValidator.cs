using UnityEngine;

public class AmmoValidator : MonoBehaviour, IPurchaseValidator
{
    [SerializeField] private Weapon weapon;
    
    public bool CanAcceptOffer(int amount)
    {
        return weapon != null && !weapon.IsAmmoFull;
    }

}
