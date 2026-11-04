using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerManager: MonoBehaviour
{
    public Rigidbody Rigidbody;
    private PlayerInput _PlayerInput;
    private string _currentControlScheme;
    public string _mouseInputName = "MouseKey";
    public string _controllerInputName = "Controller";
    bool _usingMouseInput = true;
    public GameObject _player;
    public GameObject _deadBody;
    public GameObject _weaponArms;
    public GameObject _noWeaponArms;
    public Text _playerHealthDisp;
    public float _maxHealth = 100.0f;
    float _currentHealth = 100.0f;
    [Range(1.0f, 10.0f)]
    public float _playerSpeed = 10.0f;
    public bool _isDead = false;
    public Text _deathMessage;
    public List<GameObject> _weaponPrefabs;
    public GameObject _weaponParent;
    public bool _isHoldingWeapon = false;
    private bool _lastHoldVal = false;
    private int _currentWeapon = -1;
    public GameObject _weaponObjInHand = null;
    public GunManager _weaponInHand = null;
    private bool _firing = false;
    public GameObject bulletPrefab;
    public GameObject bulletSpawnPoint;
    public float bulletLifetime;
    public AudioManager audioManager;
    public AudioClip attackSound;
    //Rate of attack for weapon
    public float _attackRate;
    //Time since last attack
    protected float _timeSinceAttack = 0.0f;
    //Can the weapon attack
    protected bool _canAttack = true;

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
        if (_PlayerInput != null)
        {
            _currentControlScheme = _PlayerInput.currentControlScheme;
            if (_currentControlScheme == _mouseInputName)
            {
                _usingMouseInput = true;
                Debug.Log("Using mouse input");
            }
            else if (_currentControlScheme == _controllerInputName)
            {
                _usingMouseInput = false;
                Debug.Log("Using controller input");
            }
        }
    }
    public void ResetHealth()
    {
        _currentHealth = _maxHealth;
    }
    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;
    }
    public void Heal(float heal)
    {
        _currentHealth += heal;
        if (_currentHealth > _maxHealth)
        {
            _currentHealth = _maxHealth;
        }
    }
    private void UpdateWeaponDisplay()
    {
        if (_lastHoldVal != _isHoldingWeapon)
        {
            _weaponArms.SetActive(_isHoldingWeapon);
            _noWeaponArms.SetActive(!_isHoldingWeapon);
        }
        _lastHoldVal = _isHoldingWeapon;
    }
    public void OnFire()
    {
        _firing = true;
    }
    private void UpdateHealthDisplay()
    {
        if (_playerHealthDisp != null)
        {
            _playerHealthDisp.text = _currentHealth.ToString();
        }
    }
    public void CheckIfDead()
    {
        if (_currentHealth <= 0.0f && !_isDead)
        {
            _currentHealth = 0.0f;
            Die();
        }
    }
    private void Die()
    {
        _isDead = true;
        _deathMessage.gameObject.SetActive(true);
        _deadBody.SetActive(true);
        _player.SetActive(false);
        Time.timeScale = 0.0f;
    }
    private void FireWeapon()
    {
        if (_weaponInHand != null)
        {
            _weaponInHand.Attack();
        }
    }
    void Fire()
    {
        if (_canAttack)
        {
            audioManager.PlaySFX(attackSound);
            GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint.transform.position, bulletSpawnPoint.transform.rotation);
            Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
            Destroy(bullet, bulletLifetime);
            _canAttack = false;
        }    
    }

    void UpdateCanAttack()
    {
        //if can't attack
        if (!_canAttack)
        {
            //Add time passed since last check
            _timeSinceAttack += Time.deltaTime;

            //Check if time is past attack rate
            if (_timeSinceAttack >= _attackRate)
            {
                //We can attack
                _canAttack = true;
                //Reset time since attack
                _timeSinceAttack = 0.0f;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCanAttack();
        UpdateWeaponDisplay();
        UpdateHealthDisplay();
        CheckIfDead();
        if (Input.GetMouseButtonDown(0))
        {
            Fire();
        }
    }
   
    private void MovePlayer(Vector2 movementDir)
    {
        Rigidbody.linearVelocity = movementDir * (_playerSpeed);
    }
    private void WeaponInput()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            CycleWeaponDown();
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            CycleWeaponUp();
        }
    }
    private void CycleWeaponUp()
    {
        if (_currentWeapon == _weaponPrefabs.Count - 1)
        {
            UnequipWeapon();
        }
        else
        {
            EquipWeapon(_currentWeapon + 1);
        }
    }
    private void CycleWeaponDown()
    {
        if (_currentWeapon == -1)
        {
            EquipWeapon(_weaponPrefabs.Count - 1);
        }
        else if (_currentWeapon == 0)
        {
            UnequipWeapon();
        }
        else
        {
            EquipWeapon(_currentWeapon - 1);
        }
    }
    private void UnequipWeapon()
    {
        if (_weaponParent.transform.childCount > 0)
        {
            Destroy(_weaponParent.transform.GetChild(0).gameObject);
            _weaponObjInHand = null;
            _weaponInHand = null;
        }
        _currentWeapon = -1;
        _isHoldingWeapon = false;
    }
    private void EquipWeapon(int num)
    {
        if (_currentWeapon != num)
        {
            UnequipWeapon();
            _isHoldingWeapon = true;
            if (num < _weaponPrefabs.Count)
            {
                _weaponObjInHand = Instantiate(_weaponPrefabs[num], _weaponParent.transform);
                _weaponInHand = _weaponObjInHand.GetComponent<GunManager>();
            }
        }
        _currentWeapon = num;
    }
    private void AimPlayer(Vector2 aimPos)
    {
        Vector2 lookAtDir;
        if (_usingMouseInput)
        {
            Vector3 playerScreenPoint = Camera.main.WorldToScreenPoint(_player.transform.position);
            lookAtDir = aimPos - new Vector2(playerScreenPoint.x, playerScreenPoint.y);
        }
        else
        {
            lookAtDir = aimPos;
        }
        float angle = Mathf.Atan2(-lookAtDir.x, lookAtDir.y) * Mathf.Rad2Deg;
        _player.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
}