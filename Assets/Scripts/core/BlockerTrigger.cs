using UnityEngine;

public abstract class BlockerTrigger : ScriptableObject
{
    public abstract bool IsTriggered(BoardEvent boardEvent, GenericBlocker blocker);
}