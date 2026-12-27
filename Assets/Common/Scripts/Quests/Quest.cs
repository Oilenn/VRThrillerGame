using UnityEngine;

public abstract class Quest : MonoBehaviour
{
    private bool isQuestDone;

    private void Update()
    {
        if (!isQuestDone)
        {
            StepOn();
        }
    }

    public bool DoneQuest()
    {
        return isQuestDone = true;
    }

    public abstract void StepOn();
}