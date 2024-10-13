using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class cursor : MonoBehaviour
{
    // Start is called before the first frame update
    public playerController PlayerController;
    private Camera cam;

    private void Awake()
    {
        UnityEngine.Cursor.visible = false;
    }
    void Start()
    {
        //recup�rer la cam�ra
        cam = GameObject.Find("Main Camera").GetComponent<Camera>();



    }

    // Update is called once per frame
    void Update()
    {
        Vector3 screenPos = Input.mousePosition;
        if (!(screenPos.x < 0 || screenPos.y < 0 || screenPos.x > Screen.width || screenPos.y > Screen.height))
        // si la souris n'est pas dans l'écran on ne fait rien pour ne pas casser la pixel perfect cam
        {
            this.transform.position = cam.ScreenToWorldPoint(Input.mousePosition)+Vector3.forward;
            //this.transform.up = PlayerController.getMoveTarget();
        }
    }
}
