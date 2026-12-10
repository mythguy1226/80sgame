using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameplayEvents;
using Codice.CM.Client.Differences;


public class ModifierCreatedEvent : IGameplayMessage
{
    public GameObject ModifierPrefab;
    public int PlayerIndex;
    public int ID;
    public ModifierCreatedEvent(GameObject modifier, int playerIndex, int id)
    {
        ModifierPrefab = modifier;
        PlayerIndex = playerIndex;
        ID = id;
    }
}
