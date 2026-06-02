using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour
{
    public static Board Instance { get; private set; }

    [SerializeField] private List<Tile> tiles = new();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        FindTiles();
        BuildCoverageGraph();
        RefreshAllTiles();
    }

    [ContextMenu("Find Tiles")]
    private void FindTiles()
    {
        tiles.Clear();
        tiles.AddRange(FindObjectsOfType<Tile>());
    }

    [ContextMenu("Build Coverage Graph")]
    public void BuildCoverageGraph()
    {
        ClearGraph();

        for (int i = 0; i < tiles.Count; i++)
        {
            for (int j = i + 1; j < tiles.Count; j++)
            {
                Tile a = tiles[i];
                Tile b = tiles[j];

                if (!TilesOverlap(a, b))
                    continue;

                Tile upper = GetUpperTile(a, b);
                Tile lower = upper == a ? b : a;

                upper.covers.Add(lower);
                lower.coveredBy.Add(upper);
            }
        }
    }

    private void ClearGraph()
    {
        foreach (Tile tile in tiles)
        {
            tile.covers.Clear();
            tile.coveredBy.Clear();
        }
    }

    private bool TilesOverlap(Tile a, Tile b)
{
    Bounds aBounds = a.GetComponent<SpriteRenderer>().bounds;
    Bounds bBounds = b.GetComponent<SpriteRenderer>().bounds;

    float shrinkAmount = 0.1f;

    aBounds.Expand(-shrinkAmount);
    bBounds.Expand(-shrinkAmount);

    return aBounds.Intersects(bBounds);
}

    private Tile GetUpperTile(Tile a, Tile b)
    {
        SpriteRenderer ar = a.GetComponent<SpriteRenderer>();
        SpriteRenderer br = b.GetComponent<SpriteRenderer>();

        if (ar.sortingOrder != br.sortingOrder)
            return ar.sortingOrder > br.sortingOrder ? a : b;

        return a.transform.position.z < b.transform.position.z ? a : b;
    }

    public void NotifyTileClicked(Tile clickedTile)
{
    BroadcastEvent(new BoardEvent(BoardEventType.TileClicked, clickedTile));
}

public void NotifyTileRemoved(Tile removedTile)
{
    BroadcastEvent(new BoardEvent(BoardEventType.TileRemoved, removedTile));
}

private void BroadcastEvent(BoardEvent boardEvent)
{
    List<TileBlocker> blockersSnapshot = new();

    foreach (Tile tile in tiles)
    {
        blockersSnapshot.AddRange(tile.blockers);
    }

    foreach (TileBlocker blocker in blockersSnapshot)
    {
        if (blocker == null)
            continue;

        blocker.OnBoardEvent(boardEvent);
    }

    RefreshAllTiles();
}
    public void RefreshAllTiles()
    {
        foreach (Tile tile in tiles)
        {
            tile.RefreshVisual();
        }
    }

public Tile GetRandomAvailableTile()
{
    List<Tile> availableTiles = tiles.FindAll(tile => tile.IsAvailable);
    if (availableTiles.Count == 0)
        return null;

    int index = Random.Range(0, availableTiles.Count);
    return availableTiles[index];
}

}



