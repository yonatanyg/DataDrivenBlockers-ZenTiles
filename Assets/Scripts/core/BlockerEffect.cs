using UnityEngine;

public abstract class BlockerEffect : ScriptableObject
{
    public abstract void Apply(GenericBlocker blocker);
}