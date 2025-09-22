using System.Collections.Generic;
using Godot;

public class BlockTypes
{
    public static Dictionary<string, Color> BlockColors = new()
    {
        { "GrassBlock", new Color("green") },
        { "Dirt", new Color("brown")},
        { "Stone", new Color("gray")}
    };
}