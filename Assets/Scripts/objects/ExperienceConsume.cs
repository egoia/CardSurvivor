using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperienceConsume : MonoBehaviour, IConsumable
{
    public int xpPoint;

    public void consumeEffect(PlayerStatus playerStatus)
    {
        playerStatus.gainExperience(xpPoint);
    }

    public void setValue(int value)
    {
        this.xpPoint = value;
        
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
