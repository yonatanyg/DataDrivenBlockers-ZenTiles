using UnityEngine;

[CreateAssetMenu(menuName = "Blockers/Conditions/State Satisfied")]
public class StateSatisfiedCondition : BlockerCondition
{
    public override bool IsMet(GenericBlocker blocker)
    {
        return blocker.StateInstance == null ||
               blocker.StateInstance.IsSatisfied(blocker);
    }
}