using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject Enemy;

    public Vector3 EvilSpawnPos;
    public float EvilspawnTimer = 0;
    public float eTimerReset = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        EvilspawnTimer -= Time.deltaTime;
        EvilSpawnPos = transform.position;

        if (EvilspawnTimer <= 0)
        {
            EvilspawnTimer = eTimerReset;
            Instantiate(Enemy, EvilSpawnPos, Quaternion.identity);

        }
    }
    
    
    
    
    
}
