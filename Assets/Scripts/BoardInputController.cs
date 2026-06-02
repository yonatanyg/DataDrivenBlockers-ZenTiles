using System.Linq;
using UnityEngine;

using UnityEngine.InputSystem;

public class BoardInputController : MonoBehaviour
{
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
{
    if (Mouse.current == null)
        return;

    if (!Mouse.current.leftButton.wasPressedThisFrame)
        return;

    Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
    Vector2 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mouseScreenPosition);

    RaycastHit2D[] hits = Physics2D.RaycastAll(mouseWorldPosition, Vector2.zero);

    Tile topTile = hits
        .Select(hit => hit.collider.GetComponent<Tile>())
        .Where(tile => tile != null)
        .OrderByDescending(tile => tile.GetComponent<SpriteRenderer>().sortingLayerID)
        .ThenByDescending(tile => tile.GetComponent<SpriteRenderer>().sortingOrder)
        .FirstOrDefault();

    if (topTile != null)
        topTile.Click();
}
}