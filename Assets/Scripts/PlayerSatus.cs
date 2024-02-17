using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSatus : MonoBehaviour
{
    private Canon canon;
    public float cadence;
    public Transform canonEnd;

    private float timer;
    
    // Start is called before the first frame update
    void Start()
    {
        canon = new NormalCanon(canonEnd);
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= cadence)
        {
            canon.shoot();
            timer= 0;   
        }
    }
}
