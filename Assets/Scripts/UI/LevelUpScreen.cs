using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;
using Unity.VisualScripting;

public class LevelUpScreen : MonoBehaviour
{
    public CardScriptableObject[] cards;
    public Button[] buttons; 
    public float upScalingCardFactor;
    public float resizeDuration;
    public float textSize;
    public float nameSize;
    // Start is called before the first frame update
    void Start()
    {
        buttons = new Button[3];
        int i = 0;
        foreach (RectTransform enfant in transform){
            buttons[i]=enfant.GetComponent<Button>();
            i++;
        }
        cards = new CardScriptableObject[3];
        gameObject.SetActive(false);
        buttons[0].transform.SetSiblingIndex(buttons[0].transform.GetSiblingIndex() + 1);
    }

    public void displayChoice(){
        majChoices();
        GameObject[] cardsClones = new GameObject[cards.Length];
        for (int i = 0; i < cards.Length; i++)
        {   
            cardsClones[i] = cards[i].spawn((Vector2)buttons[i].transform.position, transform);
            cardsClones[i].transform.SetSiblingIndex(buttons[0].transform.GetSiblingIndex() - 1);

            Debug.Log(buttons[0].gameObject.name);
            cardsClones[i].SetActive(true);
            Card card = cardsClones[i].GetComponent<Card>();
            card.normalSize = card.normalSize * upScalingCardFactor;
            Debug.Log("before "+card.normalSize);
            card.StartCoroutine(card.ResizePanelCoroutine(card.normalSize,resizeDuration,textSize,nameSize));
            RectTransform buttonTransform = buttons[i].transform as RectTransform;
            Debug.Log("after "+card.normalSize);
            buttonTransform.sizeDelta = card.normalSize;
            buttons[i].GetComponent<LevelUpButtonHandler>().choice = cards[i];
        }
    }

    void majChoices()
    {
        CardScriptableObject[] cardPulled = GameObject.Find("CardManager").GetComponent<CardManagement>().pullCardEffect();
        Debug.Log("result size" + cardPulled.Length + "");
        Debug.Log("choices size" + cards.Length + "");
        for (int i = 0; i < 3; i++)
        {
            cards[i] = cardPulled[i];
        }
    }
}
