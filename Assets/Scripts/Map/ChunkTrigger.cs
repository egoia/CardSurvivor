using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChunkTrigger : MonoBehaviour
{
    private MapGeneration mg;
    // Start is called before the first frame update
    void Start()
    {
        mg = GameObject.Find("MapManager").GetComponent<MapGeneration>();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            mg.currentChunk = gameObject;
        }
    }

}
