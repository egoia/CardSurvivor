using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Despawn : MonoBehaviour
{
    public float rayonDetection;
    public float timeBeforeDespawn;
    private float timer;
    // Start is called before the first frame update
    void Start()
    {
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (Physics2D.OverlapBox(transform.position, new Vector2(rayonDetection,rayonDetection), 0, LayerMask.GetMask("Player"))==null)
        {
            timer += Time.deltaTime;
            if (timer >= timeBeforeDespawn)
            {
                Destroy(gameObject);
            }
        }
    }
}
