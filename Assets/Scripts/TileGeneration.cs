using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileGeneration : MonoBehaviour
{

    private List<List<GameObject>> tiles;
    private Camera cam;
    private float cameraHeight;
    private float cameraWidth;
   
    // Start is called before the first frame update
    void Start()
    {
        tiles= new List<List<GameObject>>();
        
        cam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        cameraHeight = cam.orthographicSize * 2;
        cameraWidth = cameraHeight * cam.aspect;

        int topPoint = (int)(cam.transform.position.y + cameraHeight / 2);
        int downPoint = (int)(cam.transform.position.y - cameraHeight / 2);

        int leftPoint = (int)(cam.transform.position.x - cameraWidth / 2);
        int rightPoint = (int)(cam.transform.position.x + cameraWidth / 2);

        for (int y = downPoint;y<topPoint; y++)
        {
            tiles.Add(new List<GameObject>());
            for(int x = leftPoint; x < rightPoint; x++)
            {


                //tiles[y-downPoint].Insert(x-leftPoint,)
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
