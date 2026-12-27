using UnityEngine;

public class PlateQuest : Quest
{
    [SerializeField] private Plate plate;
    [SerializeField] private SelfMoveWall wall;

    public override void StepOn()
    {
        if (wall.IsOpen)
        {
            DoneQuest();
        }
        else if (plate.IsStepped)
        {
            wall.StartMove();
        }
    }
}