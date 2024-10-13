using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackHole : MonoBehaviour
{
    public LayerMask layerMask;
    public float radius;
    public float maxSpeedForce;
    public float pullForce;
    public float leftForce;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void Update(){

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius, layerMask);
        foreach (Collider2D item in colliders)
        {
            PhysicsUtils.applyPullForce(transform, item.transform, item.GetComponent<Rigidbody2D>(), radius, maxSpeedForce, pullForce, leftForce);  
        }
    }
}
