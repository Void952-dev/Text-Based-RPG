using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Actions/Use")]
public class Use : Action
{
    public override void RespondToInput(GameController controller, string noun)
    {
        // Use items in room
        if (UseItems(controller, controller.player.currentLocation.items, noun))
            return;

        // Use items in inventory
        if (UseItems(controller, controller.player.inventory, noun))
            return;

        controller.currentText.text = "There is no "+noun;
    }

    private bool UseItems(GameController controller, List<Item> items, string noun)
    {
        foreach (Item item in items)
        {
            if (item.itemName.Trim().Equals(noun.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                if (controller.player.CanReadItem(controller, item))
                {
                    if (item.InteractWith(controller, "Use"))
                        return true;
                    
                }
                controller.currentText.text = "The " + noun + " does nothing";
                return true;
            }
        }
        return false;
    }
}

