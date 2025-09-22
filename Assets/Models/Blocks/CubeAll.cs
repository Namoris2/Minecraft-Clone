using System.Collections.Generic;

public class CubeAll : Cube
{

    public CubeAll(string texture) : base(AddBlockTextures(texture)) { }

    static Dictionary<string, string> AddBlockTextures(string texture)
    {
        return new()
        {
            { "Down", texture },
            { "Up", texture },
            { "North", texture },
            { "South", texture },
            { "West", texture },
            { "East", texture }
        };
    }
}