using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.UIElements;
using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    //tir
    private Canon canon;
    public float cadence;
    public Transform canonEnd;
    [SerializeField] public int canonStartDmg;
    [SerializeField] public float canonStartKnockBack;
    private float timer;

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
        canon = new NormalCanon(canonEnd, canonStartDmg, canonStartKnockBack);
        timer = 0;
        initLvlRange();
        this.currentHp=maxHp;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= cadence)
        {
            canon.shoot();
            timer= 0;   
        }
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
