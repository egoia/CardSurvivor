
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CanonAim : MonoBehaviour
{
    private PlayerStatus playerStats;
    private Animator anim;
    public Transform center;
    private Vector3 enemyPos;
    public bool canFire;

    //shoot
    private GameObject bulletPrefab;
    public Transform canonEnd;
    private float timer;
    public int shootAngle;
    public string animationName;
    public int precision;


    // Start is called before the first frame update
    void Start()
    {
        anim = gameObject.GetComponent<Animator>();
        playerStats = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerStatus>();
        this.bulletPrefab = Resources.Load<GameObject>("GameObjectsPreFab/bullet");
        timer = 0;
        canFire = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(canFire){
            timer += Time.deltaTime;
            if (timer >= playerStats.cadence)
            {
                shootNProjectile(playerStats.nb_projectile);
                timer= 0;   
            }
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
                float canonLength = (canonEnd.position-center.position).magnitude;
                Vector2 enemyPosEstimate = closestEnemy.transform.position;
                float enemySpeed = closestEnemy.GetComponent<Rigidbody2D>().velocity.magnitude;
                float bulletSpeed = bulletPrefab.GetComponent<Bullet>().speed;
                float timeToHit = 0;
                Vector2 direction = (enemyPosEstimate - (Vector2)center.position).normalized;

                for (int i = 0; i<precision; i++){
                    timeToHit = (enemyPosEstimate - ((Vector2)center.position + canonLength*direction)).magnitude/bulletSpeed;
                    enemyPosEstimate= closestEnemy.transform.position + enemySpeed * closestEnemy.transform.up * timeToHit;
                    direction = (enemyPosEstimate - (Vector2)center.position).normalized;
                }

                //transformer la position de l'objet cible en position relative � celle du canon
                transform.up = direction;
                //transform.rotation += new Quaternion(0,0,180,0);
                enemyPos = closestEnemy.transform.position;
            }
        }
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(enemyPos, 0.1f);
    }

    public void shoot(Vector3 dir)
    {
        anim.Play(animationName);
        GameObject bullet = GameObject.Instantiate(bulletPrefab, canonEnd.position, Quaternion.identity);
        bullet.GetComponent<Bullet>().setDirection(dir);
        bullet.GetComponent<Bullet>().setDamage(playerStats.bulletDmg);
        bullet.GetComponent<Bullet>().setKnockBack(playerStats.bulletKnockBack);
        GameObject.Destroy(bullet, 5f);
    }

    public void shootNProjectile(int n){
        bool isEven = false;
        if(n%2==0){
            isEven = true;
            Debug.Log("firing an even number of projectile is not yet implemented");
            n=n-1;
        }
        float angleOffset = shootAngle/n;
        for(int i = 0-n/2; i<n/2+1; i++){
            Vector2 direction = Quaternion.Euler(0,0,i*angleOffset)*transform.up.normalized;
            shoot(direction);
        }


    }

}
