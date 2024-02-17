using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    GameObject player;
    public float speed;
    private Vector3 RotateTarget;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        //get the direction
        RotateTarget = new Vector2(player.transform.position.x - this.transform.position.x,player.transform.position.y - this.transform.position.y);
        RotateTarget.Normalize();

    }

    private void FixedUpdate()
    {
        this.transform.position = Vector2.MoveTowards(this.transform.position, player.transform.position, speed*Time.deltaTime);
        this.transform.up = RotateTarget;
    }
}
