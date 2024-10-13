using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class CardManagement : MonoBehaviour
{
    public List<GameObject> hand;
    public List<GameObject> deck;
    public int maxHandSize; //la taille de la main
    public float drawTime; //le temps entre deux pioches
    public float decreaseDrawTime; //la valeur dont diminue le drawtime à chaque carte supplémentaire dans le deck
    public float minDrawTime;
    float camHeight;
    public float cardGap;
    public float cardOffsetY;
    float timer = 0;
    public Vector2 deckPosition;
    public List<CardScriptableObject> cardPool;
    public Vector2 middle;



    // Start is called before the first frame update
    void Start()
    {
        camHeight = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>().orthographicSize * 2;
    }

    // Update is called once per frame
    void Update()
    {
        //setCardsPosition();
        timer+=Time.deltaTime;
        if (timer > drawTime){
            draw();
            timer=0;
        }
    }

    public void draw(){
        if (deck.Count>0 && hand.Count< maxHandSize){
            GameObject draw = deck[0];
            draw.SetActive(true);
            deck.RemoveAt(0);
            hand.Add(draw);
            setCardsPosition();
            drawTime-=decreaseDrawTime;
            if(drawTime<minDrawTime)drawTime = minDrawTime;
        }
    }

    public void discard(GameObject card){
        hand.Remove(card);
        deck.Add(card);
        card.transform.position = deckPosition;
        card.SetActive(false);
    }

    public void setCardsPosition(){
        Vector2 camPosition = GameObject.FindWithTag("MainCamera").transform.position;
        int cardDraged = 0;
        int i = 0;
        while ( i+cardDraged < hand.Count)
        {
            if(hand[i+cardDraged].GetComponent<Card>().isDraged){
                cardDraged=1;
                continue;
            }
            int cardsInHand = hand.Count - cardDraged;
            middle = (Vector2)camPosition -new Vector2(0, camHeight / 2);
            float shift = (i-cardsInHand/2)*cardGap; 
            if(cardsInHand%2==0)shift = shift +0.5f;
            hand[i+cardDraged].GetComponent<Card>().setHandPosition(middle + new Vector2(shift, cardOffsetY));
            i++;
        }
    }

     void OnDrawGizmos()
    {
        // Définir la couleur du gizmo
        Gizmos.color = Color.cyan;

        // Dessiner une sphère à la position donnée (le second paramètre est la taille)
        Gizmos.DrawSphere(middle, 0.2f);
    }
    
    public CardScriptableObject[] pullCardEffect(){
        float totalChances = 0;
        List<CardScriptableObject> cloneList = cardPool.ToList();
        CardScriptableObject[] pulledCards = new CardScriptableObject[3];
        
        for (int i = 0; i < 3; i++)
        {
            totalChances = 0;
            foreach (CardScriptableObject card in cloneList)
            {   
                totalChances+=card.cardEffect.tauxApparition;
            }
            float random = UnityEngine.Random.Range(0f, totalChances);
            float currentChance=0;
            foreach (CardScriptableObject card in cloneList)
            {   
                currentChance+=card.cardEffect.tauxApparition;
                if(random <= currentChance){
                    pulledCards[i]=card;
                    cloneList.Remove(card);
                    break;
                }
            }
        }
        return pulledCards;
    }

}
