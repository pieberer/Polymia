using System;
using Godot;

// add serializable (maybe)
public class Chunk
{
    public const int Size = 16;

    private readonly bool[] _cells = new bool[Size * Size];
    public bool Get(Vector2 coord)
        => _cells[(int)coord.Y * Size + (int)coord.X];
    public void Set(Vector2 coord, bool value)
        => _cells[(int)coord.Y * Size + (int)coord.X] = value;
}