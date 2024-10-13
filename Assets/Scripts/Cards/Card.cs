
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;
using System.Collections;
using UnityEditor.UIElements;
using System.Collections.Generic;
using TMPro;

public class Card : MonoBehaviour, IDragHandler,IEndDragHandler,IBeginDragHandler, IPointerEnterHandler,IPointerExitHandler
{
    public bool isPresented = true;
    public CardEffect cardEffect;
    public bool isDraged = false;
    private GameObject dragSlot;
    
    //moving the card
    public UnityEngine.Vector2 handToDragVelocity;
    public float damping;
    UnityEngine.Vector2 handPosition;
    
    //scaling the card
    public RectTransform cardBackground;
    public RectTransform cardArt;
    public RectTransform cardText;
    public RectTransform cardName;
    public RectTransform Target;
    public Vector2 normalSize;
    private float normalTextSize;
    private float normalNameSize;
    public float downScalingFactor;
    public float upScalingFactor;
    public float upScalingTime;
    public float downScalingTime;
    public float upScaleOffset;
    public int UpSc_effectFontSize;
    public int UpSc_nameFontSize;
    public int DoSc_effectFontSize;
    public int DoSc_nameFontSize;

    void Awake()
    {
        normalSize = GetComponent<RectTransform>().sizeDelta;
        Debug.Log("normalSize is set : "+ normalSize);
        normalTextSize = cardText.GetComponent<TextMeshProUGUI>().fontSize;
        normalNameSize = cardName.GetComponent<TextMeshProUGUI>().fontSize;
        dragSlot = GameObject.Find("CardSlot");
        //crossAir
        Target.gameObject.SetActive(false);
    }
    void Update()
    {
        if (!isDraged && !isPresented){
            transform.position = handPosition;
        }
    }

    void IBeginDragHandler.OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData)
    {
        if(!isPresented){
            isDraged = true;
            StartCoroutine(ResizePanelCoroutine(downScalingFactor*normalSize, downScalingTime, DoSc_effectFontSize, DoSc_nameFontSize));
            Target.gameObject.SetActive(true);
        }
    }

    void IEndDragHandler.OnEndDrag(PointerEventData eventData)
    {
        if(!isPresented){
            StartCoroutine(ResizePanelCoroutine(normalSize, upScalingTime, normalTextSize, normalNameSize));
            Target.gameObject.SetActive(false);
            cardEffect.onDrop(Target.position);
            GameObject.Find("CardManager").GetComponent<CardManagement>().discard(gameObject);
            isDraged = false;
        }
    }

    void IDragHandler.OnDrag(PointerEventData eventData)
    {
        if(!isPresented){
            this.transform.position = (UnityEngine.Vector3)UnityEngine.Vector2.SmoothDamp(transform.position, dragSlot.transform.position, ref handToDragVelocity, damping);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isDraged && !isPresented)StartCoroutine(ResizePanelCoroutine(normalSize, upScalingTime, normalTextSize, normalNameSize));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(!isDraged && !isPresented)StartCoroutine(ResizePanelCoroutine(upScalingFactor*normalSize, upScalingTime, UpSc_effectFontSize, UpSc_nameFontSize));
    }

    public void setHandPosition(UnityEngine.Vector2 pos){
        handPosition = pos;
    }


    public IEnumerator ResizePanelCoroutine(Vector2 newSize, float duration, float textSize, float nameSize)
    {
        Vector2 originalSize = GetComponent<RectTransform>().rect.size;
        float originalX = GetComponent<RectTransform>().anchoredPosition.x;
        float originalY = GetComponent<RectTransform>().anchoredPosition.y;
        
        
        // Calcul du ratio de redimensionnement initial
        float widthRatio = newSize.x / originalSize.x;
        float heightRatio = newSize.y / originalSize.y;

        // Durée initiale
        float elapsedTime = 0f;
        List<Vector2> childsTarget = new List<Vector2>();
        List<Vector2> childsOriginal = new List<Vector2>();
        List<Vector2> originalPosition = new List<Vector2>();
        List<Vector2> TargetPosition = new List<Vector2>();

        foreach (RectTransform child in gameObject.transform){
        if (child==Target)continue;
            childsTarget.Add(new Vector2(child.sizeDelta.x * widthRatio, child.sizeDelta.y * heightRatio));
            childsOriginal.Add(child.sizeDelta);
            originalPosition.Add(child.anchoredPosition);
            TargetPosition.Add(new Vector2(0, child.anchoredPosition.y * heightRatio));
        }

        // Boucle de l'animation
        while (elapsedTime < duration)
        {
            // Calcul de l'interpolation linéaire
            float t = elapsedTime / duration;

            // Interpolation de la taille du panel
            Vector2 currentSize = Vector2.Lerp(originalSize, newSize, t);
            GetComponent<RectTransform>().sizeDelta = currentSize;

            Vector2 currentPosition = new Vector2(originalX,Mathf.Lerp(originalY, originalY+upScaleOffset, t));
            GetComponent<RectTransform>().anchoredPosition = currentPosition;


            int i =0;
            // Interpolation de la taille et de la position des enfants
            foreach (RectTransform child in gameObject.transform)
            {
                if (child==Target)continue;
                Vector2 childSize = new Vector2(
                    Mathf.Lerp(childsOriginal[i].x, childsTarget[i].x, t),
                    Mathf.Lerp(childsOriginal[i].y, childsTarget[i].y, t)
                );

                Vector2 childPosition = new Vector2(0, Mathf.Lerp(originalPosition[i].y, TargetPosition[i].y, t));

                child.sizeDelta = childSize;
                child.anchoredPosition = childPosition;

                i++;
            }

            // Incrémentation du temps écoulé
            elapsedTime += Time.unscaledDeltaTime;

            // Attente du prochain frame
            yield return null;
        }


        // Assurez-vous que le panel et ses enfants ont la taille finale exacte
        GetComponent<RectTransform>().sizeDelta = newSize;
        int j =0;
        foreach (RectTransform child in gameObject.transform)
        {
            if (child==Target)continue;
            child.sizeDelta = childsTarget[j];
            child.anchoredPosition = TargetPosition[j];
            j++;
        }
        cardText.GetComponent<TextMeshProUGUI>().fontSize = textSize;
        cardName.GetComponent<TextMeshProUGUI>().fontSize = nameSize;
    }

    
}
