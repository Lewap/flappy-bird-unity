using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 3;//2.5f;
    private float timer = 0;
    public float heightOffset = 10;
    //public BirdScript bird;

    void spawnPipe() {

        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;

        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), transform.position.z), transform.rotation);
    
    }

    // Start is called before the first frame update
    void Start()
    {
        //bird = GameObject.FindGameObjectWithTag("Bird").GetComponent<BirdScript>();
        spawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (timer < spawnRate) {

            timer += Time.deltaTime;

        } else {

            spawnPipe();
            timer = 0;

        }
    }

}
