using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEditor.UIElements;


public abstract class CardEffect : ScriptableObject 
{
    public CardEffect nextlvl;
    public int nb_cardsAdded = 1;
    public float tauxApparition=1;
    public  CardEffect  nextLvl(){
        if (nextlvl != null) return nextlvl;
        throw new System.Exception("Niveau Max Atteint");
    }
    public abstract void onDrop(Vector3 dropLocation);

}