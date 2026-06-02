using UnityEngine;

public abstract class TileBlocker : MonoBehaviour
{
    public Tile Owner { get; private set; }

    public abstract bool IsBlocking { get; }

    protected virtual void Awake()
    {
        // get Component of parent tile
        Owner = transform.parent.GetComponent<Tile>();
    }

    public virtual void OnBoardEvent(BoardEvent boardEvent) { }

    public void refreshOwner(){
        Owner = transform.parent.GetComponent<Tile>();
    }
}