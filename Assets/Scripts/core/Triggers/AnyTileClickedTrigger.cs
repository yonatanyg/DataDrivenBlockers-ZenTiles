using UnityEngine;

[CreateAssetMenu(menuName = "Blockers/Triggers/Any Tile Clicked")]
public class AnyTileClickedTrigger : BlockerTrigger
{
    public override bool IsTriggered(BoardEvent boardEvent, GenericBlocker blocker)
    {
        return boardEvent.Type == BoardEventType.TileClicked;
    }
}