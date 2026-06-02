using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Blockers/States/Frog")]
public class FrogState : BlockerState
{
    [SerializeField] private int health = 3;
    public override BlockerStateInstance CreateInstance()
    {
        return new FrogStateInstance(health);
    }
}

public class FrogStateInstance : BlockerStateInstance
{
    public int Health;
    public int RemovedTileCounter;

    public FrogStateInstance(int hp)
    {
        Health = hp;
        RemovedTileCounter = 0;
    }

    public override void OnEvent(BoardEvent boardEvent, GenericBlocker blocker)
    {
        // jumps every two tiles
        if (boardEvent.Type == BoardEventType.TileRemoved)
        {
            RemovedTileCounter++;
        }
    }

    public override bool IsSatisfied(GenericBlocker blocker)
    {
        Debug.Log($"FrogStateInstance: Health={Health}, RemovedTileCounter={RemovedTileCounter}");
        return RemovedTileCounter % 2 == 0;
    }
}