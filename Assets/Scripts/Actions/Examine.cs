using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(menuName = "Actions/Examine")]
public class Examine : Action
{
    public override void RespondToInput(GameController controller, string noun)
    {
        // Check items in room
        if (CheckItems(controller, controller.player.currentLocation.items, noun))
            return;

        // Check items in inventory
        if (CheckItems(controller, controller.player.inventory, noun))
            return;

        controller.currentText.text = "You can't see a " + noun;
    }


    private bool CheckItems(GameController controller, List<Item> items, string noun)
    {
        foreach (Item item in items)
        {
            if (item.itemName.Trim().Equals(noun.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                if (item.InteractWith(controller, "Examine"))
                    return true;

                controller.currentText.text = "You see " + item.description;
                return true;
            }
        }

        return false;
    }
}
