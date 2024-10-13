using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.UIElements;
using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    //tir
    public float cadence;
    public Transform canonEnd;
    [SerializeField] public int bulletDmg;
    [SerializeField] public float bulletKnockBack;
    public int nb_projectile;

    //stats
    public float pullArea;
    public float enemiesDPS;
    private float currentHp;
    public float maxHp;
    
    //experience
    [SerializeField]int xp = 0;
    [SerializeField]int lvl = 1;
    [SerializeField]int xpCap = 5;
    public List<LevelRange> rangeList = new List<LevelRange>();
    public int currentRangeIndex=0;
    public GameObject levelUpScreen;

    public struct LevelRange{
        public int lvlEnd;
        public int xpStep;

        public LevelRange(int lvlEnd, int xpStep){
            this.lvlEnd = lvlEnd;
            this.xpStep = xpStep;
        }
    }
    

    // Start is called before the first frame update
    void Start()
    {
       
        initLvlRange();
        this.currentHp=maxHp;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void initLvlRange(){
        this.rangeList.Add(new LevelRange(20,10));
        this.rangeList.Add(new LevelRange(40,13));
        this.rangeList.Add(new LevelRange(int.MaxValue,16));
    }

    public void gainExperience(int gain){
        this.xp += gain;
        checklvlCap();
    }

    private void checklvlCap(){
        if(this.xp>xpCap){
            levelUp();
        }
    }

    private void levelUp(){
        this.xp-=xpCap;
        this.lvl++;
        xpCap+=rangeList[currentRangeIndex].xpStep;
        checklvlRange();
        levelUpScreen.SetActive(true);
        levelUpScreen.GetComponent<LevelUpScreen>().displayChoice();
        Time.timeScale = 0f;
    }

    private void checklvlRange(){
        if(rangeList[currentRangeIndex].lvlEnd<lvl){
            currentRangeIndex++;
        }
    }

    public void OnTriggerStay2D(Collider2D other)
    {
        if(other.tag=="Enemy"){
            this.currentHp-= enemiesDPS * Time.deltaTime;
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag=="Consumable"){
            other.gameObject.GetComponent<IConsumable>().consume(this, other.gameObject);
        }
    }

}
