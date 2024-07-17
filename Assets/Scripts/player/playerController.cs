using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerController : MonoBehaviour
{
    private Camera cam;
    private Vector2 mousePosition;
    private Vector3 moveTarget = Vector3.zero;
    private Vector2 movement;
    public float maxSpeed;
    private float accelRate;
    public float accelerationValue;
    public float decelerationValue;
    private Rigidbody2D rb2d;
    private bool moveInput;



    // Start is called before the first frame update
    void Start()
    {
        //recup�rer la cam�ra
        cam = GameObject.Find("Main Camera").GetComponent<Camera>();

        //recuperer le rigidbody
        rb2d = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
      
        //on transforme la position de la souris a l'ecran en une position dans la scene
        //mousePosition = cam.ScreenToWorldPoint(Input.mousePosition);

        //>>>> MOVE USING KEYS

        //get the direction
        /*MoveTarget = new Vector2(MousePosition.x - this.transform.position.x , MousePosition.y - this.transform.position.y);
        MoveTarget.Normalize();*/
        moveTarget = new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"), 0);
        moveTarget.Normalize();
        moveInput = moveTarget != Vector3.zero;

        gameObject.GetComponent<Animator>().SetBool("moving", moveInput);

        //are we accelerating or decelerating
        accelRate = moveInput  ? accelerationValue: decelerationValue;

        //movement
        Vector2 targetSpeed = moveInput  ? new Vector2(moveTarget.x * maxSpeed,moveTarget.y*maxSpeed) : new Vector2(0,0);
        Vector2 speedDif = targetSpeed - rb2d.velocity;

            //Vector2 bonusRate = new Vector2(speedDif.x > targetSpeed.x ? 1.20f : 1, speedDif.y > targetSpeed.y ? 1.20f : 1);
        
        movement = speedDif * accelRate /* * bonusRate*/;

        //rotate 
        if(moveInput)
        {
            transform.up = moveTarget;
        }
    }


    private void FixedUpdate()
    {
        rb2d.AddForce(movement, ForceMode2D.Force);

    }

    public Vector3 getMoveTarget()
    {
        return moveTarget;
    }

    public bool isMoving()
    {
        return moveInput;
    }
}
