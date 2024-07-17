using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public interface IConsumable 
{
    public  void consume(PlayerStatus playerStatus, GameObject gameObject){
        consumeEffect(playerStatus);
        Object.Destroy(gameObject);
    }

    void consumeEffect(PlayerStatus playerStatus);
    public void setValue(int value);
}
