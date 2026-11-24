using TMPro;
using UnityEngine;
using System.Collections;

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
    public float comboRate;
    protected float timeSinceAttack = 0.0f;
    protected bool canAttack = true;
    protected bool canCombo = false;

    public KeyCode lightKey = KeyCode.Mouse0;
    public KeyCode heavyKey = KeyCode.Mouse1;

    public Transform target;
    public bool attacking = false;

    private Vector3 offset = new Vector3(1, 0, 1);

    public UIManager uIManager;

    IEnumerator ComboCheck() //Check if the player can combo off their last attack
    {
        canCombo = true;

        yield return new WaitForSeconds(comboRate);

        canCombo = false;
    }

    IEnumerator CheckIfAttacking() //Check if player is attacking when in range of an enemy
    {
        attacking = true;

        yield return new WaitForSeconds(0.5f);

        attacking = false;
    }

    private void UpdateHealthDisplay() //Displays the player's current health value
    {
        if (playerHealthText != null)
        {
            playerHealthText.text = currentHealth.ToString();
        }
    }
    public void CheckIfDead() //Check if the player's health is 0
    {
        if (currentHealth <= 0.0f)
        {
            currentHealth = 0.0f;
            Debug.Log("Player Dead!");
        }
    }

    void Attack()
    {
        if (canAttack && Input.GetKeyDown(lightKey))
        {
            audioManager.PlaySFX(attackSound);
            GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint.transform.position, bulletSpawnPoint.transform.rotation);
            Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
            Destroy(bullet, bulletLifetime);
            canAttack = false;
            Debug.Log("Light Attack Executed!");
            StartCoroutine(ComboCheck());
            StartCoroutine(CheckIfAttacking());
        }

        if (canAttack && Input.GetKeyDown(heavyKey))
        {
            audioManager.PlaySFX(attackSound);
            GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint.transform.position, bulletSpawnPoint.transform.rotation);
            Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
            Destroy(bullet, bulletLifetime);
            canAttack = false;
            Debug.Log("Heavy Attack Executed!");
            StartCoroutine(CheckIfAttacking());
        }

        if (canCombo && Input.GetKeyDown(heavyKey))
        {
            Debug.Log("Combo Executed!");
            canCombo = false;
            StartCoroutine(CheckIfAttacking());
        }
    }

    void UpdateCanAttack() //Check if the player can attack
    {
        
        if (!canAttack) //if can't attack
        { 
            timeSinceAttack += Time.deltaTime; //Add time passed since last check
            
            if (timeSinceAttack >= attackRate) //Check if time is past attack rate
            {
                canAttack = true; //We can attack
                timeSinceAttack = 0.0f; //Reset time since attack
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("EnemyBullet")) //Player takes 10 damage when hit by enemy projectile
        {
            Debug.Log("Player Hit!");
            currentHealth -= 10;
            Destroy(collision.gameObject);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy")) //Player jumps to nearest enemy when attacking one within range of the trigger
        {
            target = other.gameObject.transform;

            if (attacking)
            {
                gameObject.transform.position = target.position - offset;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        target = null;
    }

    void Update()
    {
        if (uIManager.gamePaused == false)
        {
            UpdateCanAttack();
            UpdateHealthDisplay();
            CheckIfDead();
            Attack();
        }
    }
}