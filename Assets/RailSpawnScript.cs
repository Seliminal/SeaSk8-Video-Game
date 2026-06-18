using UnityEngine;

public class RailSpawnScript : MonoBehaviour
{
    public GameObject rail;
    public float spawnRate = 10;
    private float timer = 0;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            spawnRail();
            timer = 0;
        }
    }
    void spawnRail()
    {
        Instantiate(rail, transform.position, transform.rotation);
    }
}
  