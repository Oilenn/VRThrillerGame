using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecretRoomQuest : Quest
{
    [SerializeField] private InteractionButton button;
    [SerializeField] private SelfMoveWall wall;

    public override void StepOn()
    {
        if (wall.IsOpen)
        {
            DoneQuest();
        }
        else if (button.IsPressed)
        {
            wall.StartMove();
        }
    }
}
