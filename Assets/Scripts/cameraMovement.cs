using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraMovement : MonoBehaviour
{
    GameObject player;
    private Vector2 velocity = Vector2.zero;
    public float damping;
    public playerController playerController;
    public float offset; 
    private float isMoving;
    private Vector3 camTarget;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (!playerController.isMoving())
        {
            isMoving = 0;
        }
        else
        {
            isMoving = 1;
        }

        camTarget = player.transform.position + playerController.getMoveTarget() * offset * isMoving;
    }

    private void FixedUpdate()
    {

       this.transform.position = (Vector3)Vector2.SmoothDamp(this.transform.position, camTarget, ref velocity, damping)+ Vector3.back;
    }

    public Vector3 getCamTarget()
    {
        return camTarget;
    }

 
}
