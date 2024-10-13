using Microsoft.Unity.VisualStudio.Editor;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;
using System.Collections;
using UnityEditor.UIElements;
using System.Collections.Generic;
using TMPro;

[CreateAssetMenu(menuName = "ScriptableObject/Card")]
public class CardScriptableObject : ScriptableObject
{
    public new string name;
    public string textEffect;
    public GameObject cardPrefab;
    public Sprite cardArt;
    public Sprite cardBackground;
    public Sprite visor;
    public CardEffect cardEffect;
    public CardEffect firstLVL;

    public GameObject spawn(Vector2 pos, Transform parent = null){
        GameObject canvas = GameObject.Find("CardCanvas");
        GameObject obj;
        if(parent == null)obj = Instantiate(cardPrefab,pos, quaternion.identity,canvas.transform);
        else obj = Instantiate(cardPrefab,pos, quaternion.identity,parent);
        obj.SetActive(false);
        Card card = obj.GetComponent<Card>();
        card.cardArt.GetComponent<UnityEngine.UI.Image>().sprite = cardArt;
        card.cardBackground.GetComponent<UnityEngine.UI.Image>().sprite = cardBackground;
        card.cardText.GetComponent<TextMeshProUGUI>().text = textEffect;
        card.cardName.GetComponent<TextMeshProUGUI>().text = name;
        card.cardEffect = cardEffect;
        card.Target.GetComponent<UnityEngine.UI.Image>().sprite = visor;
        return obj;
    }

    private void OnEnable(){
        cardEffect = firstLVL;
    }
    
    
}