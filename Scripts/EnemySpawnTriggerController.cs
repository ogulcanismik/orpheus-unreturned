using UnityEngine;

public class EnemySpawnTriggerController : MonoBehaviour
{
    [SerializeField] private int spawnAmount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Spawner.Instance.enemySpawnRequests += spawnAmount;
            gameObject.SetActive(false);
        }
    }

}
