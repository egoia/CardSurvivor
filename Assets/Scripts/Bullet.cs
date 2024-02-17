using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float bulletSpeed;
    private Vector3 bulletDir;

    // Start is called before the first frame update
    void Start()
    {
        bulletDir = GameObject.Find("Canon").transform.up*-1;
        gameObject.GetComponent<Rigidbody2D>().velocity += (Vector2)bulletDir*bulletSpeed;
        transform.up=bulletDir;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
