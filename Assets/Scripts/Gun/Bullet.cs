using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.GraphicsBuffer;

public class Bullet : MonoBehaviour
{
    public float _damageValue;
    public float speed;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // enemy.TakeDamage(_damageValue); put the damage logic from the enemy script here
            Destroy(gameObject);
        }
    }
    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
}
