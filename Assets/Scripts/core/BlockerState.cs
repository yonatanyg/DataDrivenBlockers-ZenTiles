using UnityEngine;

public abstract class BlockerState : ScriptableObject
{
    public abstract BlockerStateInstance CreateInstance();
}

public abstract class BlockerStateInstance
{
    public virtual void OnEvent(BoardEvent boardEvent, GenericBlocker blocker) { }

    public virtual bool IsSatisfied(GenericBlocker blocker)
    {
        return true;
    }
}