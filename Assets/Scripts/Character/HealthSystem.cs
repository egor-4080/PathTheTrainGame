using UnityEngine;

public abstract class HealthSystem : MonoBehaviour
{
    [SerializeField] private float maxHealth;
    [SerializeField] private float minHealth;
    
    private float _currentHealth;

    public void TakeDamage(float damage)
    {
        if(_currentHealth - damage <= minHealth)
        {
            _currentHealth = 0;
            Die();
        }
        else
        {
            _currentHealth -= damage;
        }
    }

    protected abstract void Die();
}
