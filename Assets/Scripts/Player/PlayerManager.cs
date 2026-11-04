using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerManager: MonoBehaviour
{
    public Rigidbody Rigidbody;
    private PlayerInput PlayerInput;
    private string currentControlScheme;
    public string mouseInputName = "MouseKey";
    public string controllerInputName = "Controller";
    bool usingMouseInput = true;
    public GameObject player;
    public float maxHealth = 100.0f;
    float currentHealth = 100.0f;
    [Range(1.0f, 10.0f)]
    public float playerSpeed = 10.0f;
    public bool isDead = false;
    public List<GameObject> _weaponPrefabs;
    public GameObject weaponParent;
    public bool isHoldingWeapon = false;
    private bool lastHoldVal = false;
    private int currentWeapon = -1;
    public GameObject weaponObjInHand = null;
    public GunManager weaponInHand = null;
    private bool firing = false;
    // Start is called before the first frame update
    private void Awake()
    {
        if (Rigidbody == null)
        {
            Rigidbody = GetComponent<Rigidbody>();
        }
        ResetHealth();
    }
    public void UpdateCurrentControlScheme()
    {
        if (PlayerInput != null)
        {
            currentControlScheme = PlayerInput.currentControlScheme;
            if (currentControlScheme == mouseInputName)
            {
                usingMouseInput = true;
                Debug.Log("Using mouse input");
            }
            else if (currentControlScheme == controllerInputName)
            {
                usingMouseInput = false;
                Debug.Log("Using controller input");
            }
        }
    }
    public void ResetHealth()
    {
        currentHealth = maxHealth;
    }
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
    }
    public void Heal(float heal)
    {
        currentHealth += heal;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }
    private void UpdateWeaponDisplay()
    {
        lastHoldVal = isHoldingWeapon;
    }
    public void CheckIfDead()
    {
        if (currentHealth <= 0.0f && !isDead)
        {
            currentHealth = 0.0f;
            Die();
        }
    }
    private void Die()
    {
        isDead = true;
        Time.timeScale = 0.0f;
    }
    private void FireWeapon()
    {
        if (weaponInHand != null)
        {
            weaponInHand.Attack();
        }
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        CheckIfDead();
        if (firing)
        {
            FireWeapon();
        }
    }
   
    private void MovePlayer(Vector2 movementDir)
    {
        Rigidbody.linearVelocity = movementDir * (playerSpeed);
    }


    private void EquipWeapon(int num)
    {
        if (currentWeapon != num)
        {
            isHoldingWeapon = true;
            weaponInHand = weaponObjInHand.GetComponent<GunManager>();
        }
        currentWeapon = num;
    }
    private void AimPlayer(Vector2 aimPos)
    {
        Vector2 lookAtDir;
        if (usingMouseInput)
        {
            Vector3 playerScreenPoint = Camera.main.WorldToScreenPoint(player.transform.position);
            lookAtDir = aimPos - new Vector2(playerScreenPoint.x, playerScreenPoint.y);
        }
        else
        {
            lookAtDir = aimPos;
        }
        float angle = Mathf.Atan2(-lookAtDir.x, lookAtDir.y) * Mathf.Rad2Deg;
        player.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
}