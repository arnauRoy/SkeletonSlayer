using System;
using UnityEngine;

public class WeaponHolder : MonoBehaviour
{
    [SerializeField] private Transform weaponSocket; // El punto de la cámara/mano donde va el arma
    [SerializeField] private GameObject startingWeaponPrefab;

    private GameObject currentPrefabWeapon;

    public event Action<Weapon> WeaponChanged;


    public Weapon CurrentWeapon { get; private set; }

    private void Start()
    {
        if (startingWeaponPrefab != null)
            EquipWeapon(startingWeaponPrefab);
    }

    public void EquipWeapon(GameObject newWeaponPrefab)
    {
        if (newWeaponPrefab == null) return;

        // 1. Destruimos el arma anterior si existe
        if (CurrentWeapon != null)
        {
            Destroy(CurrentWeapon.gameObject);
        }

        // 2. Instanciamos la nueva como hija del socket (mano/cámara)
        currentPrefabWeapon = Instantiate(newWeaponPrefab, weaponSocket);
        currentPrefabWeapon.transform.localPosition = Vector3.zero;
        currentPrefabWeapon.transform.localRotation = Quaternion.identity;
        CurrentWeapon=currentPrefabWeapon.GetComponent<Weapon>();

        WeaponChanged?.Invoke(CurrentWeapon);
    }
}