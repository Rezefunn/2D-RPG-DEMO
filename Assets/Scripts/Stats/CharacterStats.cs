using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    private EntityFX fx;

    public int maxHealth;
    public int damage;
    public int moveSpeed;

    public int currentHealth;

    public System.Action onHealthChanged;

    protected virtual void Start()
    {
        currentHealth = GetMaxHealthValue();

        fx = GetComponent<EntityFX>();
    }

    protected virtual void Update()
    {

    }

    //造成伤害
    public virtual void DoDamage(CharacterStats _targetStats) //调用目标的TakeDamge()使目标掉血
    {

        int totalDamage = damage;

        _targetStats.TakeDamage(totalDamage);

    }

    //被造成伤害
    public virtual void TakeDamage(int _damage)
    {
        DecreaseHealthBy(_damage);

        Debug.Log(_damage);

        if (currentHealth <= 0)
            Die();
    }

    protected virtual void DecreaseHealthBy(int _damage)
    {
        currentHealth -= _damage;

        onHealthChanged?.Invoke();
    }

    protected virtual void Die()
    {
        //throw new NotImplementedException();
    }

    public int GetMaxHealthValue()
    {
        return maxHealth;
    }
}
