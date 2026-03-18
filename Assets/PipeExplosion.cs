using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PipeExplosion : MonoBehaviour
{

    public GameObject explosion;
    public PipeMoveScript pipeMoveScript;

    void Start()
    {
        pipeMoveScript = GameObject.FindGameObjectWithTag("PipePrefab").GetComponent<PipeMoveScript>();
    }

    void Update()
    {
        //transform.position += Vector3.left * pipeMoveScript.moveSpeed * Time.deltaTime;
    
        //if (transform.position.x < deadZone) {
        //    Destroy(gameObject);
            //Debug.Log("pipe destroyed");
        //}

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ContactPoint2D coll = collision.GetContact(0);
        Vector2 collPoint = coll.point;
        Instantiate(explosion, new Vector3(collPoint.x, collPoint.y, 0), Quaternion.identity);

        //TODO: control speed of instantiated object

        //Debug.Log(pipeMoveScript.moveSpeed);
        //Debug.Log("pipe explosion");

    }

}
