using UnityEngine;

public static class NeighbourGridDirections
{
    public static readonly Vector2Int[] AllNeighbors =
    {
        new(-1,-1),
        new(-1,0),
        new(-1,1),
        new(0,-1),
        new(0,1),
        new(1,-1),
        new(1,0),
        new(1,1)
    };
}
