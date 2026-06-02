using UnityEngine;

public abstract class BlockerVisual : ScriptableObject
{
    public abstract void UpdateVisual(
        GenericBlocker blocker,
        GameObject visualInstance);
}