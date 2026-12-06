using System;
using UnityEngine;

public class WeaponHolder : MonoBehaviour
{
    [SerializeField] private Transform weaponSocket; // El punto de la cámara/mano donde va el arma
    [SerializeField] private GameObject startingWeaponPrefab;

    [Header("Instancia activa en escena (opcional al inicio)")]
    [SerializeField] private GameObject currentPrefabWeapon;

    public event Action<Weapon> WeaponChanged;
    public Weapon CurrentWeapon { get; private set; }

    private void Start()
    {
        // Si ya dejaste un arma colocada dentro del Player en la escena:
        if (currentPrefabWeapon != null)
        {
            CurrentWeapon = currentPrefabWeapon.GetComponent<Weapon>();
            WeaponChanged?.Invoke(CurrentWeapon); // Avisamos al HUD para que se enganche
            return;
        }

        // Si no había ninguna en escena, instanciamos el prefab inicial:
        if (startingWeaponPrefab != null)
        {
            EquipWeapon(startingWeaponPrefab);
        }
    }

    public void EquipWeapon(GameObject newWeaponPrefab)
    {
        if (newWeaponPrefab == null) return;

        // 1. Destruimos el GameObject del arma anterior si existe
        if (currentPrefabWeapon != null)
        {
            Destroy(currentPrefabWeapon);
        }

        // 2. Instanciamos el nuevo GameObject como hijo del socket y recuperamos el script Weapon
        currentPrefabWeapon = Instantiate(newWeaponPrefab, weaponSocket);
        currentPrefabWeapon.transform.localPosition = Vector3.zero;
        currentPrefabWeapon.transform.localRotation = Quaternion.identity;

        CurrentWeapon = currentPrefabWeapon.GetComponent<Weapon>();

        if (CurrentWeapon == null)
        {
            Debug.LogWarning($"El prefab {newWeaponPrefab.name} no tiene el componente Weapon.");
        }

        // 3. Notificamos al HUD del cambio de arma
        WeaponChanged?.Invoke(CurrentWeapon);
    }
}