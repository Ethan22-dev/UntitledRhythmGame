using TMPro;
using UnityEngine;

public class PlayerManager: MonoBehaviour
{
    public TextMeshProUGUI playerHealthText;
    public float maxHealth = 100.0f;
    public float currentHealth = 100.0f;
    public GameObject bulletPrefab;
    public GameObject bulletSpawnPoint;
    public float bulletLifetime;
    public AudioManager audioManager;
    public AudioClip attackSound;
    public float attackRate;
    protected float timeSinceAttack = 0.0f;
    protected bool canAttack = true;

    private void UpdateHealthDisplay()
    {
        if (playerHealthText != null)
        {
            playerHealthText.text = currentHealth.ToString();
        }
    }
    public void CheckIfDead()
    {
        if (currentHealth <= 0.0f)
        {
            currentHealth = 0.0f;
            Debug.Log("Player Dead!");
        }
    }

    void Fire()
    {
        if (canAttack)
        {
            audioManager.PlaySFX(attackSound);
            GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint.transform.position, bulletSpawnPoint.transform.rotation);
            Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
            Destroy(bullet, bulletLifetime);
            canAttack = false;
        }    
    }

    void UpdateCanAttack()
    {
        //if can't attack
        if (!canAttack)
        {
            //Add time passed since last check
            timeSinceAttack += Time.deltaTime;

            //Check if time is past attack rate
            if (timeSinceAttack >= attackRate)
            {
                //We can attack
                canAttack = true;
                //Reset time since attack
                timeSinceAttack = 0.0f;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("EnemyBullet"))
        {
            // enemy.TakeDamage(_damageValue); put the damage logic from the enemy script here
            Debug.Log("Player Hit!");
            currentHealth -= 10;
            Destroy(collision.gameObject);
        }
    }

    void Update()
    {
        UpdateCanAttack();
        UpdateHealthDisplay();
        CheckIfDead();
        if (Input.GetMouseButtonDown(0))
        {
            Fire();
        }
    }
}