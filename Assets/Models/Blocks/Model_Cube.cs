using System.Collections.Generic;
using Godot;

public class Model_Cube
{
    public Dictionary<string, string> Textures { get; set; } = new();
    static public Dictionary<string, bool> CullFaces { get; set; } = new();
    public List<Dictionary<string, dynamic>> Elements { get; } = new();
    public bool Transparent = false;

    public Model_Cube(Dictionary<string, string> _Textures)
    {
        Textures = _Textures;
        AddCullFaces();
        AddElement(new Vector3(0, 0, 0), new Vector3(16, 16, 16));
    }

    private void AddElement(Vector3 from, Vector3 to)
    {
        from /= 16f;
        to /= 16f;

        Vector3[] vertices =
        [
            from,                       // (0, 0, 0)
            new (to.X, from.Y, from.Z), // (1, 0, 0)
            new (from.X, to.Y, from.Z), // (0, 1, 0)
            new (to.X, to.Y, from.Z),   // (1, 1, 0)
            new (from.X, from.Y, to.Z), // (0, 0, 1)
            new (to.X, from.Y, to.Z),   // (1, 0, 1)
            new (from.X, to.Y, to.Z),   // (0, 1, 1)
            to                          // (1, 1, 1)
        ];

        Dictionary<string, Vector2[]> uvPositions = new()
        {
            { "Down", new Vector2[2] { new(0, 0), new(1, 1) } },
            { "Up", new Vector2[2] { new(0, 0), new(1, 1) } },
            { "North", new Vector2[2] { new(0, 0), new(1, 1) } },
            { "South", new Vector2[2] { new(0, 0), new(1, 1) } },
            { "West", new Vector2[2] { new(0, 0), new(1, 1) } },
            { "East", new Vector2[2] { new(0, 0), new(1, 1) } }
        };

        Dictionary<string, dynamic> newElement = new()
        {
            { "Vertices", vertices },
            { "Faces", new Dictionary<string, Dictionary<string, dynamic>>
                {
                    { "Down", new Dictionary<string, dynamic>()
                        {
                            { "UV", uvPositions["Down"] },
                            { "Texture", Textures["Down"] },
                            { "CullFace", CullFaces["Down"] }
                        }
                    },
                    { "Up", new Dictionary<string, dynamic>()
                        {
                            { "UV", uvPositions["Up"] },
                            { "Texture", Textures["Up"] },
                            { "CullFace", CullFaces["Up"] }
                        }
                    },
                    { "North", new Dictionary<string, dynamic>()
                        {
                            { "UV", uvPositions["North"] },
                            { "Texture", Textures["North"] },
                            { "CullFace", CullFaces["North"] }
                        }
                    },
                    { "South", new Dictionary<string, dynamic>()
                        {
                            { "UV", uvPositions["South"] },
                            { "Texture", Textures["South"] },
                            { "CullFace", CullFaces["South"] }
                        }
                    },
                    { "West", new Dictionary<string, dynamic>()
                        {
                            { "UV", uvPositions["West"] },
                            { "Texture", Textures["West"] },
                            { "CullFace", CullFaces["West"] }
                        }
                    },
                    { "East", new Dictionary<string, dynamic>()
                        {
                            { "UV", uvPositions["East"] },
                            { "Texture", Textures["East"] },
                            { "CullFace", CullFaces["East"] }
                        }
                    }
                }
            }
        };

        Elements.Add(newElement);
    }
    static void AddCullFaces()
    {
        CullFaces = new()
        {
            { "Down", true },
            { "Up", true },
            { "North", true },
            { "South", true },
            { "West", true },
            { "East", true }
        };
    }
}