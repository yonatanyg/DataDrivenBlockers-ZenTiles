using UnityEngine;

[CreateAssetMenu(menuName = "Blockers/Triggers/Any Tile Removed")]
public class AnyTileRemovedTrigger : BlockerTrigger
{
    public override bool IsTriggered(BoardEvent boardEvent, GenericBlocker blocker)
    {
        return boardEvent.Type == BoardEventType.TileRemoved;
    }
}