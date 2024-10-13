using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestCard : MonoBehaviour
{
    public CardScriptableObject card;
    public Vector2 pos;
    // Start is called before the first frame update
    void Start()
    {
        GameObject carte = card.spawn(pos);
        carte.SetActive(true);
        carte.GetComponent<Card>().isPresented = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
