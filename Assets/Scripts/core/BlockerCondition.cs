using UnityEngine;

public abstract class BlockerCondition : ScriptableObject
{
    public abstract bool IsMet(GenericBlocker blocker);
}