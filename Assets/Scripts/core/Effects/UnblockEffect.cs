using UnityEngine;

[CreateAssetMenu(menuName = "Blockers/Effects/Unblock")]
public class UnblockEffect : BlockerEffect
{
    public override void Apply(GenericBlocker blocker)
    {
        blocker.Unblock();
    }
}