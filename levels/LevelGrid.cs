using Godot;
using System.Collections.Generic;

public class LevelGrid
{
    private readonly TileMapLayer _tileMap;
    private readonly Dictionary<Vector2I, ICellObject> _objects = new();

    public LevelGrid(TileMapLayer tileMap)
    {
        _tileMap = tileMap;
    }

    public Vector2I GetCell(Vector2 globalPosition)
    {
        return _tileMap.LocalToMap(_tileMap.ToLocal(globalPosition));
    }

    public void RegisterObject<T>(T entity) where T : Node2D, ICellObject
    {
        Vector2I cell = GetCell(entity.GlobalPosition);

        _objects.Add(cell, entity);
    }

    public ICellObject GetObject(Vector2I cell)
    {
        return _objects.TryGetValue(cell, out ICellObject entity) ? entity : null;
    }
}