using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Blockers/States/Neighbors")]
public class NeighborsState : BlockerState
{
    public override BlockerStateInstance CreateInstance()
    {
        return new NeighborsStateInstance();
    }
}

public class NeighborsStateInstance : BlockerStateInstance
{
    private List<Tile> remainingNeighbors;

    public override void OnEvent(BoardEvent boardEvent, GenericBlocker blocker)
    {
//        Debug.Log($"NeighborsStateInstance received event: {boardEvent.Type} for tile {boardEvent.Tile.name}");
        if (remainingNeighbors == null)
            remainingNeighbors = new List<Tile>(blocker.Owner.neighbors);

        if (boardEvent.Type == BoardEventType.TileRemoved)
        {
        //    Debug.Log($"Removing tile {boardEvent.Tile.name} from remaining neighbors of blocker on tile {blocker.Owner.name}");
            remainingNeighbors.Remove(boardEvent.Tile);
        }
    }

    public override bool IsSatisfied(GenericBlocker blocker)
    {
        if (remainingNeighbors == null)
            remainingNeighbors = new List<Tile>(blocker.Owner.neighbors);

        return remainingNeighbors.Count == 0;
    }
}