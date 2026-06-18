using UnityEngine;

public class WorldSpawnerScript : MonoBehaviour
{
    public GameObject CityTile;
    public float moveSpeed = 5;
    public float tileWidth = 20;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left * moveSpeed * Time.deltaTime);
        if (transform.position.x < -tileWidth)
        {
            RepositionTile();
        }
    }
    void RepositionTile()
    {
        transform.position = transform.position + (Vector3.right * tileWidth * 2);
    }
}
