using System.Runtime.InteropServices;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PullObject : MonoBehaviour
{
    public float leftForce;
    public float pullForce;
    private GameObject player;
    private Rigidbody2D rb2d;
    public float maxSpeedForce;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        rb2d = this.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float pullArea = player.GetComponent<PlayerStatus>().pullArea;
        PhysicsUtils.applyPullForce( player.transform, transform, rb2d, pullArea, maxSpeedForce, pullForce, leftForce);
       
    }

    
}
