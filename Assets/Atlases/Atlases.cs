using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

public partial class Atlases : Node
{
    private const string PlaceholderPath = "res://Assets/Textures/Placeholder.png";
    private const string blockTexturesPath = "res://Assets/Textures/Blocks";

    public static System.Collections.Generic.Dictionary<string, Vector2> Blocks { get; } = new()
    {
        { "Dimensions", new Vector2(4, 1) },
        { "Null", new Vector2(0, 0) },
        { "Dirt", new Vector2(1, 0) },
        { "GrassBlockSide", new Vector2(2, 0) },
        { "GrassBlockTop", new Vector2(3, 0) }
    };

    public static Texture2DArray BlocksTextureArray { get; } = new();
    public static System.Collections.Generic.Dictionary<string, float> BlockLayers { get; } = new();

    public override void _Ready()
    {
        CreateBlocksTextureArray();
    }

    private string[] GetTextureNamesInDirectory(string path)
    {
        DirAccess dir = DirAccess.Open(path);
        string[] files = DirAccess.GetFilesAt(path);
        List<string> textureNames = new()
        {
            "Placeholder"
        };

        foreach (string fileName in files)
        {
            if (fileName.GetExtension() == "png")
            {
                textureNames.Add(fileName.GetBaseName());
            }
        }

        return textureNames.ToArray();
    }

    private Array<Image> GetTexturesInDirectory(string path)
    {
        DirAccess dir = DirAccess.Open(path);
        string[] files = DirAccess.GetFilesAt(path);
        Array<Image> textures = new()
        {
            GD.Load<Image>(PlaceholderPath)
        };

        foreach (string fileName in files)
        {
            if (fileName.GetExtension() == "png")
            {
                textures.Add(GD.Load<Image>($"{path}/{fileName}"));
            }
        }

        return textures;
    }

    private void CreateBlocksTextureArray()
    {
        string[] textureNames = GetTextureNamesInDirectory(blockTexturesPath);
        Array<Image> textures = GetTexturesInDirectory(blockTexturesPath);
        BlocksTextureArray.CreateFromImages(textures);

        GD.Print(BlocksTextureArray.GetLayers());

        for (int i = 0; i < textureNames.Length; i++)
        {
            BlockLayers.Add(textureNames[i], i);
            GD.Print(textureNames[i], i);
        }
    }
}