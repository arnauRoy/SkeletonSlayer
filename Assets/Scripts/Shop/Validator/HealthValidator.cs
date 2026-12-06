using UnityEngine;

public class HealthValidator : MonoBehaviour, IPurchaseValidator
{
    [SerializeField] private Entity targetEntity;
    
    public bool CanAcceptOffer(int amount)
    {
        return targetEntity != null 
            && !targetEntity.IsDead 
            && targetEntity.Health < targetEntity.MaxHealth;
    }

}
