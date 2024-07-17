using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapGeneration : MonoBehaviour
{
    public GameObject currentChunk;
    public GameObject chunkPrefFab;
    private GameObject player;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (player.GetComponent<playerController>().getMoveTarget().x > 0)//droite
        {
            spawnChunk("Right");
            spawnChunk("TopRight");
            spawnChunk("BottomRight");
        }

        if (player.GetComponent<playerController>().getMoveTarget().x < 0)//gauche
        {
            spawnChunk("Left");
            spawnChunk("TopLeft");
            spawnChunk("BottomLeft");
        }

        if (player.GetComponent<playerController>().getMoveTarget().y > 0)//haut
        {
            spawnChunk("Top");
            spawnChunk("TopRight");
            spawnChunk("TopLeft");
        }

        if (player.GetComponent<playerController>().getMoveTarget().y < 0)//bas
        {
            spawnChunk("Bottom");
            spawnChunk("BottomLeft");
            spawnChunk("BottomRight");
        }

    }

    private void spawnChunk(string positionName)
    {
        if (!Physics2D.OverlapBox(currentChunk.transform.Find(positionName).position, new Vector2(1, 1), 0, LayerMask.GetMask("Map")))
        {
            Instantiate(chunkPrefFab, currentChunk.transform.Find(positionName).position, Quaternion.identity);
        }
    }
}
