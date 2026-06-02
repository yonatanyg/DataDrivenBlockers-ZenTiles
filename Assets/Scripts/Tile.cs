using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Tile : MonoBehaviour
{
    public List<Tile> covers = new();
    public List<Tile> coveredBy = new();

    [Header("Neighbors")]
    public List<Tile> neighbors = new();


    [Header("Blockers")]
    public List<TileBlocker> blockers = new();

    public bool IsRemoved { get; private set; }

    private SpriteRenderer spriteRenderer;

    private static readonly Color AvailableColor = Color.white;
    private static readonly Color UnavailableColor = new Color(0.45f, 0.45f, 0.45f, 1f);


    private Collider2D tileCollider;

    public bool IsAvailable =>
        !IsRemoved &&
        coveredBy.All(tile => tile.IsRemoved) &&
        blockers.All(blocker => !blocker.IsBlocking);

    private void Awake()
{
    spriteRenderer = GetComponent<SpriteRenderer>();

    blockers.Clear();
    blockers.AddRange(GetComponentsInChildren<TileBlocker>());

    tileCollider = GetComponent<Collider2D>();
    UpdateAvailability();
}

    public void Click()
{
    //Debug.Log($"Tile {name} clicked");

    Board.Instance.NotifyTileClicked(this);

    if (!IsAvailable)
        return;

    Remove();
}

    public void Remove()
    {
        IsRemoved = true;
        gameObject.SetActive(false);

        Board.Instance.NotifyTileRemoved(this);
        Board.Instance.RefreshAllTiles();
    }

    public void UpdateAvailability()
    {
        return;
        if (tileCollider != null)
            tileCollider.enabled = IsAvailable;
    }

    public void RefreshVisual()
    {
        if (IsRemoved)
            return;

        spriteRenderer.color = IsAvailable ? AvailableColor : UnavailableColor;
    }
public void RemoveBlocker(TileBlocker blocker)
{
    Debug.Log($"Trying to remove {blocker.name} from {name}");
    Debug.Log($"Contains blocker? {blockers.Contains(blocker)}");
    Debug.Log($"Blockers count before: {blockers.Count}");

    if (blockers.Contains(blocker))
    {
        blockers.Remove(blocker);
        Debug.Log($"Removed successfully. Count after: {blockers.Count}");
        UpdateAvailability();
    }
}

    public void AddBlocker(TileBlocker blocker)
    {
        if (!blockers.Contains(blocker))
        {
            blockers.Add(blocker);
            blocker.refreshOwner();
            UpdateAvailability();
        }
    }
}