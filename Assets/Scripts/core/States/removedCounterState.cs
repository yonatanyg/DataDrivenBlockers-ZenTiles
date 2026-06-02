using UnityEngine;

[CreateAssetMenu(menuName = "Blockers/States/Removed Counter")]
public class RemovedCounterState : BlockerState
{
    [SerializeField] private int removedRequired = 2;

    public override BlockerStateInstance CreateInstance()
    {
        return new RemovedCounterStateInstance(removedRequired);
    }
}

public class RemovedCounterStateInstance : BlockerStateInstance
{
    private int removedRemaining;

    public RemovedCounterStateInstance(int removedRequired)
    {
        removedRemaining = removedRequired;
    }

    public override void OnEvent(BoardEvent boardEvent, GenericBlocker blocker)
    {
        removedRemaining--;

//        Debug.Log($"{blocker.Owner.name}: {removedRemaining} tiles remaining");
    }

    public override bool IsSatisfied(GenericBlocker blocker)
    {
        return removedRemaining <= 0;
    }

    public int CurrentHp => removedRemaining;
}