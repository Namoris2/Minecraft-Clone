using System.Collections.Generic;

public class Model_CubeTopBottom : Model_Cube
{
    public Model_CubeTopBottom(string topTexture, string sideTexture, string bottomTexture) : base(AddBlockTextures(topTexture, sideTexture, bottomTexture)) { }

    static Dictionary<string, string> AddBlockTextures(string topTexture, string sideTexture, string bottomTexture)
    {
        return new()
        {
            { "Down", bottomTexture },
            { "Up", topTexture },
            { "North", sideTexture },
            { "South", sideTexture },
            { "West", sideTexture },
            { "East", sideTexture }
        };
    }
}