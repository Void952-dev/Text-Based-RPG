using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Actions/Read")]
public class Read : Action
{
    public override void RespondToInput(GameController controller, string noun)
    {
        // Use items in room
        if (ReadItems(controller, controller.player.currentLocation.items, noun))
            return;

        // Use items in inventory
        if (ReadItems(controller, controller.player.inventory, noun))
            return;

        controller.currentText.text = "There is nothing to read";
    }

    private bool ReadItems(GameController controller, List<Item> items, string noun)
    {
        foreach (Item item in items)
        {
            if (item.itemName.Trim().Equals(noun.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                if (controller.player.CanReadItem(controller, item))
                {
                    if (item.InteractWith(controller, "Read"))
                        return true;

                }
                controller.currentText.text = "Nothing to read on the "+noun;
                return true;
            }
        }
        return false;
    }

}
