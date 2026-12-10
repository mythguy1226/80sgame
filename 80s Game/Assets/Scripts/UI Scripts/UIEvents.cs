using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameplayEvents;

public class UICreatedEvent : IGameplayMessage
{
    public GameObject UIObj;
    public int ID;
    public UICreatedEvent(GameObject ui, int id)
    {
        UIObj = ui;
        ID = id;
    }
}
