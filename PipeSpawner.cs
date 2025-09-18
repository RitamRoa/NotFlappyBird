using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
public GameObject pipe;
public float spawnRate =20;
private float timer = 0;
public float heightOffset =5;
    void Start()
    {
        spawnPoint();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate){
            timer = timer + Time.deltaTime;
        }
        else{
        spawnPoint();
        timer = 0;
        }
    }
    void spawnPoint()
    {
    float lowestPoint = transform.position.y - heightOffset;
    float highestPoint = transform.position.y + heightOffset;

    Instantiate(pipe, new Vector3(transform.position.x,Random.Range(lowestPoint,highestPoint),0), transform.rotation);
    }
}
