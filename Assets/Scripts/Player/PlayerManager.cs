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
    public AudioClip attackSound1;
    public AudioClip attackSound2;
    public AudioClip attackSound3;
    public AudioClip attackSound4;
    public float attackRate;
    public float comboRate;
    public float waitTime = 0.3f;
    protected float timeSinceAttack = 0.0f;
    protected bool canAttack = true;
    protected bool canCombo = false;
    protected bool canCombo2 = false;
    protected bool canCombo3 = false;
    public GameObject attack1;
    public GameObject attack2;
    public GameObject attack3;
    public GameObject aoeAttack;
    public ParticleSystem attackEffect1;
    public ParticleSystem attackEffect2;

    public KeyCode lightKey = KeyCode.Mouse0;
    public KeyCode heavyKey = KeyCode.Mouse1;

    public Transform target;
    public bool attacking = false;

    private Vector3 offset = new Vector3(1, 0.5f, 1);

    public UIManager uIManager;

    IEnumerator UpdateCanAttack() //Check if the player is able to attack
    {
        canAttack = false;

        yield return new WaitForSeconds(attackRate);

        canAttack = true;
    }

    IEnumerator UpdateCanCombo() //Check if the player can combo off their last attack
    {
        canCombo = true;

        yield return new WaitForSeconds(comboRate);

        canCombo = false;
    }

    IEnumerator UpdateCanCombo2() //Check if the player can combo off their last attack
    {
        canCombo2 = true;

        yield return new WaitForSeconds(comboRate);

        canCombo2 = false;
    }

    IEnumerator UpdateCanCombo3() //Check if the player can combo off their last attack
    {
        canCombo3 = true;

        yield return new WaitForSeconds(comboRate);

        canCombo3 = false;
    }

    IEnumerator Attack1()
    {
        audioManager.PlaySFX(attackSound1);
        attack1.gameObject.SetActive(true);
        attack1.transform.localScale = new Vector3(0.5f, 0, 0.5f);
        attackEffect1.transform.position = attack1.transform.position;
        attackEffect1.Play();
        yield return new WaitForSeconds(waitTime);
        attack1.transform.localScale = Vector3.zero;
        attack1.gameObject.SetActive(false);
        StartCoroutine(UpdateCanCombo());
    }

    IEnumerator Attack2()
    {
        audioManager.PlaySFX(attackSound2);
        attack2.gameObject.SetActive(true);
        attack2.transform.localScale = new Vector3(0.5f, 0, 0.5f);
        attackEffect1.transform.position = attack2.transform.position;
        attackEffect1.Play();
        yield return new WaitForSeconds(waitTime);
        attack2.transform.localScale = Vector3.zero;
        attack2.gameObject.SetActive(false);
        StartCoroutine(UpdateCanCombo2());
    }

    IEnumerator Attack3()
    {
        audioManager.PlaySFX(attackSound3);
        attack3.gameObject.SetActive(true);
        attack3.transform.localScale = new Vector3(0.5f, 0, 0.5f);
        attackEffect1.transform.position = attack3.transform.position;
        attackEffect1.Play();
        yield return new WaitForSeconds(waitTime);
        attack3.transform.localScale = Vector3.zero;
        attack3.gameObject.SetActive(false);
        StartCoroutine(UpdateCanCombo3());
    }

    IEnumerator AoEAttack()
    {
        audioManager.PlaySFX(attackSound4);
        aoeAttack.gameObject.SetActive(true);
        aoeAttack.transform.localScale = Vector3.one;
        attackEffect2.transform.position = aoeAttack.transform.position;
        attackEffect2.Play();
        yield return new WaitForSeconds(waitTime);
        aoeAttack.transform.localScale = Vector3.zero;
        aoeAttack.gameObject.SetActive(false);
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
            playerHealthText.text = "HP: " + currentHealth.ToString();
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

    void Attack() //Basic combo attack
    {
        if (canAttack && Input.GetKeyDown(lightKey))
        {
            Debug.Log("Attack 1 Executed!");
            StartCoroutine(UpdateCanAttack());
            StartCoroutine(CheckIfAttacking());
            StartCoroutine(Attack1());
        }
        else if (canCombo && Input.GetKeyDown(lightKey))
        {
            Debug.Log("Combo Attack Executed!");
            StartCoroutine(CheckIfAttacking());
            StartCoroutine(Attack2());
            canCombo = false;
        }
        else if (canCombo2 && Input.GetKeyDown(lightKey))
        {
            Debug.Log("Combo Attack 2 Executed!");
            StartCoroutine(CheckIfAttacking());
            StartCoroutine(Attack3());
            canCombo2 = false;
        }
        else if (canCombo3 && Input.GetKeyDown(heavyKey))
        {
            Debug.Log("Combo Attack 3 Executed!");
            StartCoroutine(CheckIfAttacking());
            StartCoroutine(AoEAttack());
            canCombo3 = false;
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

        if (collision.gameObject.CompareTag("Door"))
        {
            uIManager.LoadGame();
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

    private void OnTriggerExit(Collider other) //Player will not jump to a target if none are in range of the trigger
    {
        target = null;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (uIManager.gamePaused == false)
        {
            UpdateHealthDisplay();
            CheckIfDead();
            Attack();
        }
    }
}