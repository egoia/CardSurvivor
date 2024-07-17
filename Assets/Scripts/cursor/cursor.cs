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
        this.transform.position = cam.ScreenToWorldPoint(Input.mousePosition)+Vector3.forward;
        //this.transform.up = PlayerController.getMoveTarget();
        UnityEngine.Cursor.visible = false;
    }
}
