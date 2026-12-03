using System;
using UnityEngine;


public class Entity : MonoBehaviour
{

    [Header("Stats Entity")]
    [SerializeField] private int health=100;

    [SerializeField] private int maxHealth=100;

    [SerializeField]private int maxShield=100;
    [SerializeField]private int shield=100;


    public event Action<Entity> Died; //Avisa sobre la accion los subscriptores pueden hacer cosas en funcion de eso
    public event Action<int,int> HealthUpdated; //Avisa sobre la accion los subscriptores pueden hacer cosas en funcion de eso
    public event Action<int,int> ShieldUpdated; //Avisa sobre la accion los subscriptores pueden hacer cosas en funcion de eso


    public event Action<Entity,Vector3>Damaged;
    
    private bool isDead=false;

    [SerializeField] private Team team = Team.Ally;
    public Team EntityTeam => team;
   
   public void TakeDamage(int damage, Vector3 source)
{
    if (IsDead || damage <= 0) return;

    int remainingDamage = damage;

    // 1. Si hay escudo, absorbe primero todo lo que pueda
    if (shield > 0)
    {
        int absorbed = Math.Min(shield, remainingDamage);
        shield = Mathf.Clamp(shield - absorbed, 0, maxShield);
        remainingDamage -= absorbed;

        ShieldUpdated?.Invoke(shield, maxShield);
    }

    // 2. Si sobra daño, se resta de la vida (Clamp DESPUÉS de restar)
    if (remainingDamage > 0)
    {
        health = Mathf.Clamp(health - remainingDamage, 0, maxHealth);
        HealthUpdated?.Invoke(health, maxHealth);
    }

    // 3. Avisamos del impacto (para estado Investigating, sonidos, etc.)
        Damaged?.Invoke(this,source);

    // 4. Comprobamos muerte y avisamos (isDead se marca ANTES del evento)
    if (health <= 0)
    {
        isDead = true;
        Died?.Invoke(this);
    }
}

    public void recibeHealth(int hp)
    {
        if(isDead) return;
        int healthNeeded=maxHealth-health;
        int healthToCure=Math.Min(healthNeeded,hp);

        health+=healthToCure;

        HealthUpdated?.Invoke(health,maxHealth);
        
    }

    public void recibeShield(int shield)
    {
        if(IsDead) return;
        int shieldNeeded=maxShield-shield;
        int shieldToCure=Math.Min(shieldNeeded,shield);

        shield+=shieldToCure;

       ShieldUpdated?.Invoke(shield,maxShield);
        
    }

    

    public virtual void OnEntityDead()
    {     
        Debug.Log($"Destruido: {gameObject.name}");    
        Died?.Invoke(this);
    }

/*___________________________________________________________________________________
|                                                                                    |
|                                                                                    |
|--------------------------------[Properties]----------------------------------------|
|                                                                                    |
|____________________________________________________________________________________|
*/
    public int Health
    {
        get{return health;}
    } 
    public int MaxHealth
    {
        get{return maxHealth;}
    } 

    public bool IsDead
    {
        get{return isDead;}
    }

    public int Shield{
        get{return shield;}
    }
    public int MaxShield{
        get{return maxShield;}
    }

}