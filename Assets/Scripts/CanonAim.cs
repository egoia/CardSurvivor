using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CanonAim : MonoBehaviour
{
    private Animator anim;
    private Transform center;
    private Vector3 enemyPos;

    // Start is called before the first frame update
    void Start()
    {
        anim = gameObject.GetComponent<Animator>();
        center = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();

    }

    // Update is called once per frame
    void Update()
    {
        GameObject closestEnemy = null;
        float distance = 50000;
        foreach (GameObject enemy in EnemySpawn.enemies)
        {
            float newDistance = Vector3.Distance(center.position, enemy.transform.position);
            if (distance > newDistance)
            {
                distance = newDistance;
                closestEnemy = enemy;
            }
        }
      
        if(closestEnemy != null )
        {
            //transformer la position de l'objet cible en position relative à celle du canon
            transform.up = (closestEnemy.transform.position-center.position)*-1;
            //transform.rotation += new Quaternion(0,0,180,0);
            enemyPos = closestEnemy.transform.position;
            Debug.Log(closestEnemy.transform.position);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(enemyPos, 0.1f);
    }

    public void shoot()
    {
        anim.Play("shootAnimation");
    }
}
