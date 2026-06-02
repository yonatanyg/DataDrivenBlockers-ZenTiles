using UnityEngine;


[CreateAssetMenu(menuName = "Blockers/Effects/Frog Leap")]
public class FrogLeapEffect : BlockerEffect
{
    public override void Apply(GenericBlocker blocker)
    {
        var frogState = blocker.StateInstance as FrogStateInstance;

        if (frogState == null)
            return;

        frogState.Health--;

        if (frogState.Health <= 0)
        {
            blocker.Unblock();
            return;
        }

        Tile newTile = Board.Instance.GetRandomAvailableTile();

        if (newTile == null)
            return;

        Tile oldTile = blocker.Owner;

        oldTile.RemoveBlocker(blocker);
        newTile.AddBlocker(blocker);

        // may be lerp in future.
        blocker.transform.SetParent(newTile.transform);
        blocker.transform.localPosition = Vector3.zero;

         blocker.refreshOwner();

        oldTile.UpdateAvailability();
        newTile.UpdateAvailability();
    }
}