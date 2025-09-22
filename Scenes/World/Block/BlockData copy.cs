using Godot;

public class BlockTest : BlockData
{
    public string test;

    public BlockTest(Vector3I _Coords, string _BlockType, string _test) : base(_Coords, _BlockType)
    {
        test = _test;
    }
}