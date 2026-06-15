using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    // So we can set the players location
    public Location currentLocation;


    public List<Item> inventory = new List<Item>();


    public bool ChangeLocation(GameController controller, string connectionNoun)
    {
        Connections connection = currentLocation.GetConnection(connectionNoun);
        if (connection != null)
        {
            if (connection.connectionEnabled)
            {
                currentLocation = connection.location;
                return true;
            }
        }
        return false;
    }

    public void Teleport(GameController controller, Location destination)
    { 
        currentLocation = destination;
    }

    internal bool CanReadItem(GameController controller, Item item)
    {
        if (item.targetItem == null) // if the item doesnt have a target item
            return true;

        if (HasItem(item.targetItem))
            return true;

        if (currentLocation.HasItem(item.targetItem))
            return true;

        return false;
    }

    private bool HasItem(Item itemToCheck)
    {
        foreach (Item item in inventory)
        { 
            if (item == itemToCheck && item.itemEnabled)
                return true;
        }
        return false;
    }

    internal bool CanTalkToItem(GameController controller, Item item)
    {
        return item.playerCanTalkTo;
    }

    internal bool CanGiveToItem(GameController controller, Item item)
    {
        return item.playerCanGiveTo;
    }

    public bool HasItemByName(string noun)
    { 
        foreach(Item item in inventory)
        {
            if(item.itemName.ToLower() == noun.ToLower())
                return true;
        }
        return false;
    }
}
