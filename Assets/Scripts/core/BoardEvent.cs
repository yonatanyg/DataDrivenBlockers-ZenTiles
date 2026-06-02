public readonly struct BoardEvent
{
    public readonly BoardEventType Type;
    public readonly Tile Tile;

    public BoardEvent(BoardEventType type, Tile tile)
    {
        Type = type;
        Tile = tile;
    }
}