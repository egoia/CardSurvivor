using System.Runtime.InteropServices;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pullObject : MonoBehaviour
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
        Vector2 dirVec = player.transform.position - transform.position;
        float distance = dirVec.magnitude;
        float forceBaseValue = (pullArea/distance) >= 0.5 ? (pullArea/distance):0;
        forceBaseValue=Mathf.Clamp(forceBaseValue, 0, maxSpeedForce);
        Vector2 left = new Vector2(-dirVec.normalized.y, dirVec.normalized.x);
        Vector2 force = forceBaseValue*(dirVec.normalized*pullForce+left*leftForce);
        rb2d.velocity = force;
    }
}
