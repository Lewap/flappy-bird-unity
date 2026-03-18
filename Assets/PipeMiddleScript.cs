using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeMiddleScript : MonoBehaviour
{

    public LogicScript logic;
    public BirdScript bird;

    // Start is called before the first frame update
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        try 
        {
            bird = GameObject.FindGameObjectWithTag("Bird").GetComponent<BirdScript>();
        }
        catch (System.NullReferenceException)
        {
            //ignore the exception - the bird object is getting destroyed once ot goes off screen
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D (Collider2D collision) {

        if (collision.gameObject.layer == 3 && bird.birdIsAlive) {

            logic.addScore(1);

        }

    }

}
