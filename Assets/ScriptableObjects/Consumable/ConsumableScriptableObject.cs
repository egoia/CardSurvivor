using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "ScriptableObject/ConsumableScriptableObject")]
public class ConsumableScriptableObject : ScriptableObject
{
    public Sprite sprite;
    public int value;
    public GameObject consumable;

    public void spawn(Vector2 position){
        GameObject clone = Instantiate(consumable, position, Quaternion.identity);
        clone.GetComponent<SpriteRenderer>().sprite = sprite;
        clone.GetComponent<IConsumable>().setValue(value);
    }
}