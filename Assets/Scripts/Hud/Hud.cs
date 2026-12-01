using System;
using UnityEngine;

public class Hud : MonoBehaviour
{   

    [Header("WeaponHud")]

    [SerializeField] private WeaponHud weaponHud;
    
   //----------------Money----------------
    [SerializeField] private MoneyHud moneyHud;

   //----------------Shop----------------

   [SerializeField] private ShopPanel shopPanel;

    private Wallet wallet; 

    //----------------Actions----------------
    public event Action<bool> OnInteractionUI;

    private void OnEnable()
    {   
        if (moneyHud == null)
            moneyHud = GetComponent<MoneyHud>();
        
        // suscribirse a eventos

        if (shopPanel != null) shopPanel.OnShopOpen += onPlayerInUI;

        if (GameSession.Instance != null)
        {
            wallet = GameSession.Instance.Wallet;

            if (wallet != null)
            {
                wallet.MoneyChanged += OnMoneyChanged;
                // pintar el valor actual una vez, para no esperar al primer update
                OnMoneyChanged(wallet.CurrentMoney);
            }
        }
        
    }

    private void onPlayerInUI(bool state)
    {
        OnInteractionUI?.Invoke(state);

        if(weaponHud!=null)weaponHud.SetCrosshairVisible(!state);//Si esta en la tienda contrario desactivamos la mirilla
    }

    private void OnDisable()
    {
        // darse de baja
        shopPanel.OnShopOpen-=onPlayerInUI;
        
        
        if (wallet != null) wallet.MoneyChanged -= OnMoneyChanged;     // valor inicial

    }

    private void OnMoneyChanged(int money)
    {
        moneyHud.SetMoney(money);
    }


}
