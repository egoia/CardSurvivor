using UnityEngine;

[CreateAssetMenu(menuName = "SurvivorGame/CardScriptableObject")]
public class CardScriptableObject : ScriptableObject
{
    public new string name;
    public string textEffect;
    public GameObject cardPrefab;
    public Sprite cardArt;
    public Sprite cardBackground;

    public void display(){
     
    }

}