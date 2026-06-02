using UnityEngine;

[CreateAssetMenu(menuName = "Blockers/States/Click Counter")]
public class ClickCounterState : BlockerState
{
    [SerializeField] private int clicksRequired = 3;

    public override BlockerStateInstance CreateInstance()
    {
        return new ClickCounterStateInstance(clicksRequired);
    }
}

public class ClickCounterStateInstance : BlockerStateInstance
{
    private int clicksRemaining;

    public ClickCounterStateInstance(int clicksRequired)
    {
        clicksRemaining = clicksRequired;
    }

    public override void OnEvent(BoardEvent boardEvent, GenericBlocker blocker)
    {
        clicksRemaining--;

        Debug.Log($"{blocker.Owner.name}: {clicksRemaining} clicks remaining");
    }

    public override bool IsSatisfied(GenericBlocker blocker)
    {
        return clicksRemaining <= 0;
    }
}