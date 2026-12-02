using UnityEngine;

public class CombatArea : MonoBehaviour
{
    [SerializeField] private GameObject[] enemiesInArea;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            for (int i = 0; i < enemiesInArea.Length; i++)
            {
                enemiesInArea[i].SetActive(true);
            }
        }
    }
}
