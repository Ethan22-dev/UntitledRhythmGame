using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float damageValue;
    [SerializeField] private float speed;

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
}
