using UnityEngine;

public class ShieldValidator : MonoBehaviour, IPurchaseValidator
{
    [SerializeField] private Entity targetEntity;
    
    public bool CanAcceptOffer(int amount)
    {
        return targetEntity != null 
            && !targetEntity.IsDead 
            && targetEntity.Shield < targetEntity.MaxShield;
    }

}
