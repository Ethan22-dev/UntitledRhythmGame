using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    Rigidbody Rigidbody;
    public float _maxHealth = 10.0f;
    float _currentHealth = 10.0f;
    public int _killPointVal = 100;
    Vector3 _dirToPlayer;
    bool _calculatedThisFrame = false;
    public float _enemySpeed = 5.0f;
    public float _contactDamage = 0.5f;
   
    private void Awake()
    {
        Rigidbody = GetComponent<Rigidbody>();
    }
    // Start is called before the first frame update
    private void Start()
    {
        ResetHealth();
    }

    // Update is called once per frame
    private void Update()
    {
        UpdateEnemy();
    }
    private void LateUpdate()
    {
       _calculatedThisFrame = false;
    }
    public virtual void UpdateEnemy()
    {
        KillIfDead();
    }
    public void ResetHealth()
    {
        _currentHealth = _maxHealth;
    }
    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;
    }
    public void HealDamege(float heal)
    {
        _currentHealth += heal;
        if (_currentHealth > _maxHealth)
        {
            _currentHealth = _maxHealth;
        }
    }
    public void KillIfDead()
    {
        if (CheckIfDead())
        {
            Destroy(gameObject);
        }
    }
    public bool CheckIfDead()
    {
        if (_currentHealth <= 0.0f)
        {
            return true;
        }
        return false;
    }
}