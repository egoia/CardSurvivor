using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

public class LevelUpButtonHandler : MonoBehaviour
{
    public CardScriptableObject choice;
    public void choiceButtonHandler(){
        Debug.Log("button");
        CardManagement manager = GameObject.Find("CardManager").GetComponent<CardManagement>();
        foreach (GameObject carte in manager.deck)
        {
            if(carte.GetComponent<Card>().cardEffect.GetType() == choice.cardEffect.GetType()){
                carte.GetComponent<Card>().cardEffect = choice.cardEffect;
            }
        }
        for (int i = 0;i<choice.cardEffect.nb_cardsAdded; i++){
            GameObject clone = choice.spawn(manager.deckPosition);
            clone.GetComponent<Card>().isPresented = false;
            manager.deck.Add(clone);
        }
        try{
            choice.cardEffect = choice.cardEffect.nextLvl();
        }
        catch(Exception e){
            manager.cardPool.Remove(choice);
        }
        
        transform.parent.gameObject.SetActive(false);
        Time.timeScale = 1f;
    }
}
