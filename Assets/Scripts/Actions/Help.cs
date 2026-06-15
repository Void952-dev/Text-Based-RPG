using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Actions/Help")]
public class Help : Action
{
    public override void RespondToInput(GameController controller, string noun)
    {
        controller.currentText.text = "Type a Verb folled by a Noun (e.g. \" go north \")\"\nAllowed verbs:\nGo, Examine, Get, Use, Inventory, Talkto, Say, Give, Read, Help";
    }
}
