using Godot;

public class BlockData
{
    public Vector3I Coords { get; }
    public string BlockType { get; }
    public bool Transparent { get; }
    public sbyte LightLevel { get; set; }

    public BlockData(Vector3I _Coords, string _BlockType, bool _Transparent)
    {
        Coords = _Coords;
        BlockType = _BlockType;
        Transparent = _Transparent;
        LightLevel = -1;
    }
}