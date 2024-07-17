using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardManagement : MonoBehaviour
{
    List<CardScriptableObject> hand;
    List<CardScriptableObject> deck;
    public int handSize; //la taille de la main
    public float drawTime; //le temps entre deux pioches
    public float decreaseDrawTime; //la valeur dont diminue le drawtime à chaque carte supplémentaire dans le deck
    public float minDrawTime;
    public int deckSize=0;
    int cardBeforCycle;

    float timer = 0;



    // Start is called before the first frame update
    void Start()
    {
        cardBeforCycle = deckSize;
    }

    // Update is called once per frame
    void Update()
    {
        timer+=Time.deltaTime;
        if (timer > drawTime){
            draw();
            timer=0;
        }
    }

    public void draw(){
        CardScriptableObject draw = deck[0];
        deck.RemoveAt(0);
        hand.Add(draw);
        deck.Add(draw);
    }

}
