using Godot;

public class BlockData
{
    public Vector3I Coords { get; }
    public string BlockType { get; }

    public BlockData(Vector3I _Coords, string _BlockType)
    {
        Coords = _Coords;
        BlockType = _BlockType;
    }
}