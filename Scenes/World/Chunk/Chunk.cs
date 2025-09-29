using Godot;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;

public partial class Chunk : StaticBody3D
{
    static int chunkSize = 16;
    static int worldHeight = 128;
    int groundLevel = 63;
    int terrainHeight;

    MeshInstance3D chunkMesh;
    CollisionShape3D chunkCollisionShape;

    Vector2I chunkCoords;
    public BlockData[,,] blockDataArray { get; } = new BlockData[chunkSize, worldHeight, chunkSize];
    SurfaceTool surfaceTool;
    FastNoiseLite noise;


    public sbyte[,,] blockLightMask = new sbyte[chunkSize, worldHeight, chunkSize];
    public sbyte[,,] skyLightLevels = new sbyte[chunkSize, worldHeight, chunkSize];
    public sbyte[,,] blockLightLevels = new sbyte[chunkSize, worldHeight, chunkSize];
    public sbyte[,,] lightLevels = new sbyte[chunkSize, worldHeight, chunkSize];
    sbyte skyLightSource = 15;
    sbyte lightSolidBlock = -1;

    /*Vector3[] vertices =
    [
        new Vector3(0, 0, 0),
        new Vector3(1, 0, 0),
        new Vector3(0, 1, 0),
        new Vector3(1, 1, 0),
        new Vector3(0, 0, 1),
        new Vector3(1, 0, 1),
        new Vector3(0, 1, 1),
        new Vector3(1, 1, 1)
    ];*/

    readonly Dictionary<string, int[]> faceVertices = new()
    {
        { "Down", new[] { 0, 4, 5, 1 } },
        { "Up", new[] { 2, 3, 7, 6 } },
        { "North", new[] { 2, 0, 1, 3} },
        { "South", new[] { 7, 5, 4, 6 } },
        { "West", new[] { 6, 4, 0, 2 } },
        { "East", new[] { 3, 1, 5, 7 } }
    };

    Dictionary<string, float> faceColorAdjustments = new()
    {
        { "Down", 0.7f },
        { "Up", 1f },
        { "North", 0.95f },
        { "South", 0.85f },
        { "West", 0.9f },
        { "East", 0.8f },
    };

    public override void _Ready()
    {
        chunkMesh = GetNode<MeshInstance3D>("ChunkMesh");
        chunkCollisionShape = GetNode<CollisionShape3D>("ChunkCollisionShape");

        terrainHeight = worldHeight - groundLevel;

        chunkMesh.MaterialOverride.Set("shader_parameter/texture_array", Atlases.BlocksTextureArray);
        ResetSurfaceTool();
    }

    private void ResetSurfaceTool()
    {
        surfaceTool = new();
        surfaceTool.Begin(Mesh.PrimitiveType.Triangles);
    }

    public void GenerateChunk(Vector2I _chunkCoords, FastNoiseLite _noise)
    {
        chunkCoords = _chunkCoords;
        noise = _noise;
        Position = new Vector3(chunkCoords.X, Position.Y, chunkCoords.Y) * chunkSize;

        for (int x = 0; x < chunkSize; x++)
        {
            for (int y = 0; y < worldHeight; y++)
            {
                for (int z = 0; z < chunkSize; z++)
                {
                    float noiseValue = (noise.GetNoise2D(x + Position.X, z + Position.Z) + 1f) / 2; // -1 to 1 => 0 to 1
                    int groundHeight = Mathf.FloorToInt(groundLevel + noiseValue * terrainHeight - 1);
                    string blockType = "";

                    if (y < groundHeight - 4)
                    {
                        blockType = "Stone";
                    }
                    else if (y < groundHeight)
                    {
                        blockType = "Dirt";
                    }
                    else if (y == groundHeight)
                    {
                        blockType = "GrassBlock";
                    }

                    if (blockType != "")
                    {
                        blockDataArray[x, y, z] = new BlockData(new(x, y, z), blockType, false);
                        blockLightMask[x, y, z] = lightSolidBlock;
                        World.SaveLoadedBlockModel(blockType);
                    }
                }
            }
        }

        UpdateLightLevels();
    }

    public void Update()
    {
        UpdateLightLevels();
        UpdateBlockMesh();
    }

    public void UpdateBlockMesh()
    {
        for (int x = 0; x < chunkSize; x++)
        {
            for (int y = 0; y < worldHeight; y++)
            {
                for (int z = 0; z < chunkSize; z++)
                {
                    CreateBlockMesh(new(x, y, z));
                }
            }
        }

        ArrayMesh mesh = surfaceTool.Commit();
        chunkMesh.Mesh = mesh;
        chunkCollisionShape.Shape = mesh.CreateTrimeshShape();

        ResetSurfaceTool();
    }

    public void UpdateLightLevels()
    {
        UpdateSkyLightLevels();
        UpdateBlockLightLevels();

        for (int x = 0; x < chunkSize; x++)
        {
            for (int y = 0; y < worldHeight; y++)
            {
                for (int z = 0; z < chunkSize; z++)
                {
                    lightLevels[x, y, z] = skyLightLevels[x, y, z];
                }
            }
        }
    }

    public void UpdateSkyLightLevels()
    {
        skyLightLevels = new sbyte[chunkSize, worldHeight, chunkSize];

        for (int x = 0; x < chunkSize; x++)
        {
            for (int y = 0; y < worldHeight; y++)
            {
                for (int z = 0; z < chunkSize; z++)
                {
                    skyLightLevels[x, y, z] = blockLightMask[x, y, z];
                }
            }
        }

    
        for (int x = 0; x < chunkSize; x++)
        {
            for (int z = 0; z < chunkSize; z++)
            {
                for (int y = worldHeight - 1; y >= 0; y--)
                {
                    if (skyLightLevels[x, y, z] == lightSolidBlock) { break; }

                    skyLightLevels[x, y, z] = skyLightSource;
                }
            }
        }

        for (int x = 0; x < chunkSize; x++)
        {
            for (int z = 0; z < chunkSize; z++)
            {
                for (int y = worldHeight - 1; y >= 0; y--)
                {
                    if (skyLightLevels[x, y, z] == lightSolidBlock) { break; }
                    sbyte blockLightLevel;

                    blockLightLevel = GetBlockLightLevel(new(x - 1, y, z));
                    GD.Print(blockLightLevel);

                    if (blockLightLevel < skyLightSource && blockLightLevel >= 0)
                    {
                        UpdateBlockSkyLightLevel(x - 1, y, z, skyLightSource - 1);
                    }

                    blockLightLevel = GetBlockLightLevel(new(x + 1, y, z));
                    if (blockLightLevel < skyLightSource && blockLightLevel >= 0)
                    {
                        UpdateBlockSkyLightLevel(x + 1, y, z, skyLightSource - 1);
                    }

                    blockLightLevel = GetBlockLightLevel(new(x, y, z - 1));
                    if (blockLightLevel < skyLightSource && blockLightLevel >= 0)
                    {
                        UpdateBlockSkyLightLevel(x, y, z - 1, skyLightSource - 1);
                    }

                    blockLightLevel = GetBlockLightLevel(new(x, y, z + 1));
                    if (blockLightLevel < skyLightSource && blockLightLevel >= 0)
                    {
                        UpdateBlockSkyLightLevel(x, y, z + 1, skyLightSource - 1);
                    }

                }
            }
        }

    }

    public void UpdateBlockSkyLightLevel(int x, int y, int z, int lightLevel, bool updateNeighbor = true)
    {
        if (x > 0 && x < chunkSize - 1 && y > 0 && z > 0 && z < chunkSize - 1)
        {
            skyLightLevels[x, y, z] = (sbyte)lightLevel;
        }

        if (!updateNeighbor) { return; }

        Chunk chunkNeighbor;
        sbyte blockLightLevel;

        blockLightLevel = GetBlockLightLevel(new(x - 1, y, z));
        if (x > 0)
        {
            if (blockLightLevel >= 0 && blockLightLevel < lightLevel)
            {
                UpdateBlockSkyLightLevel(x - 1, y, z, lightLevel - 1);
            }
        }
        else
        {
            chunkNeighbor = GetNodeOrNull<Chunk>($"../{chunkCoords.X - 1}x{chunkCoords.Y}");
            if (chunkNeighbor != null)
            {
                if (blockLightLevel >= 0 && blockLightLevel < lightLevel)
                {
                    chunkNeighbor.UpdateBlockSkyLightLevel(x - 1, y, z, lightLevel - 1, false);
                }
            }
        }

        blockLightLevel = GetBlockLightLevel(new(x + 1, y, z));
        if (x < chunkSize - 1)
        {
            if (blockLightLevel >= 0 && blockLightLevel < lightLevel)
            {
                UpdateBlockSkyLightLevel(x + 1, y, z, lightLevel - 1);
            }
        }
        else
        {
            chunkNeighbor = GetNodeOrNull<Chunk>($"../{chunkCoords.X + 1}x{chunkCoords.Y}");
            if (chunkNeighbor != null)
            {
                if (blockLightLevel >= 0 && blockLightLevel < lightLevel)
                {
                    chunkNeighbor.UpdateBlockSkyLightLevel(x + 1, y, z, lightLevel - 1, false);
                }
            }
        }

        if (y > 0 && skyLightLevels[x, y - 1, z] < lightLevel)
        {
            if (skyLightLevels[x, y - 1, z] >= 0)
            {
                UpdateBlockSkyLightLevel(x, y - 1, z, lightLevel - 1);
            }
        }

        if (y < worldHeight - 1 && skyLightLevels[x, y + 1, z] < lightLevel)
        {
            if (skyLightLevels[x, y + 1, z] >= 0)
            { 
                UpdateBlockSkyLightLevel(x, y + 1, z, lightLevel - 1);
            }
        }

        blockLightLevel = GetBlockLightLevel(new(x, y, z - 1));
        if (z > 0)
        {
            if (blockLightLevel >= 0 && blockLightLevel < lightLevel)
            {
                UpdateBlockSkyLightLevel(x, y, z - 1, lightLevel - 1);
            }
        }
        else
        {
            chunkNeighbor = GetNodeOrNull<Chunk>($"../{chunkCoords.X}x{chunkCoords.Y - 1}");
            if (chunkNeighbor != null)
            {
                if (blockLightLevel >= 0 && blockLightLevel < lightLevel)
                {
                    chunkNeighbor.UpdateBlockSkyLightLevel(x, y, z - 1, lightLevel - 1, false);
                }
            }
        }

        blockLightLevel = GetBlockLightLevel(new(x, y, z + 1));
        if (z < chunkSize - 1)
        {
            if (blockLightLevel >= 0 && blockLightLevel < lightLevel)
            {
                UpdateBlockSkyLightLevel(x, y, z + 1, lightLevel - 1);
            }
        }
        else
        {
            chunkNeighbor = GetNodeOrNull<Chunk>($"../{chunkCoords.X}x{chunkCoords.Y + 1}");
            if (chunkNeighbor != null)
            {
                if (blockLightLevel >= 0 && blockLightLevel < lightLevel)
                {
                    chunkNeighbor.UpdateBlockSkyLightLevel(x, y, z + 1, lightLevel - 1, false);
                }
            }
        }
    }

    public void UpdateBlockLightLevels()
    {

    }

    private void UpdateNeighborsBlockMesh()
    {
        UpdateNeighborBlockMesh(chunkCoords + new Vector2I(1, 0));
        UpdateNeighborBlockMesh(chunkCoords - new Vector2I(1, 0));
        UpdateNeighborBlockMesh(chunkCoords + new Vector2I(0, 1));
        UpdateNeighborBlockMesh(chunkCoords - new Vector2I(0, 1));
    }

    private void UpdateNeighborBlockMesh(Vector2I neighborCoords)
    {
        Chunk chunkNeighbor = GetNodeOrNull<Chunk>($"../Chunk{neighborCoords.X}x{neighborCoords.Y}");
        if (chunkNeighbor != null)
        {
            chunkNeighbor.UpdateBlockMesh();
        }
    }

    private void CreateBlockMesh(Vector3I blockCoords)
    {
        BlockData blockData = blockDataArray[blockCoords.X, blockCoords.Y, blockCoords.Z];
        if (blockData == null) { return; }

        Model_Cube blockModel = World.LoadedBlockModels[blockData.BlockType]; ;
        Vector3[] vertices = blockModel.Elements[0]["Vertices"];
        Dictionary<string, dynamic> blockElement = blockModel.Elements[0];

        Vector3I blockNeighborCoords;
        BlockData blockNeighbor;
        sbyte lightLevel;

        blockNeighborCoords = new(blockCoords.X, blockCoords.Y - 1, blockCoords.Z);
        blockNeighbor = CheckBlockNeighbor(blockNeighborCoords);
        lightLevel = GetBlockLightLevel(blockNeighborCoords);
        if (blockNeighbor == null || blockNeighbor.Transparent)
        {
            CreateFaceMesh(vertices, blockCoords, blockElement, "Down", lightLevel);
        }

        blockNeighborCoords = new(blockCoords.X, blockCoords.Y + 1, blockCoords.Z);
        blockNeighbor = CheckBlockNeighbor(blockNeighborCoords);
        lightLevel = GetBlockLightLevel(blockNeighborCoords);
        if (blockNeighbor == null || blockNeighbor.Transparent)
        {
            CreateFaceMesh(vertices, blockCoords, blockElement, "Up", lightLevel);
        }

        blockNeighborCoords = new(blockCoords.X, blockCoords.Y, blockCoords.Z - 1);
        blockNeighbor = CheckBlockNeighbor(blockNeighborCoords);
        lightLevel = GetBlockLightLevel(blockNeighborCoords);
        if (blockNeighbor == null || blockNeighbor.Transparent)
        {
            CreateFaceMesh(vertices, blockCoords, blockElement, "North", lightLevel);
        }

        blockNeighborCoords = new(blockCoords.X, blockCoords.Y, blockCoords.Z + 1);
        blockNeighbor = CheckBlockNeighbor(blockNeighborCoords);
        lightLevel = GetBlockLightLevel(blockNeighborCoords);
        if (blockNeighbor == null || blockNeighbor.Transparent)
        {
            CreateFaceMesh(vertices, blockCoords, blockElement, "South", lightLevel);
        }

        blockNeighborCoords = new(blockCoords.X - 1, blockCoords.Y, blockCoords.Z);
        blockNeighbor = CheckBlockNeighbor(blockNeighborCoords);
        lightLevel = GetBlockLightLevel(blockNeighborCoords);
        if (blockNeighbor == null || blockNeighbor.Transparent)
        {
            CreateFaceMesh(vertices, blockCoords, blockElement, "West", lightLevel);
        }

        blockNeighborCoords = new(blockCoords.X + 1, blockCoords.Y, blockCoords.Z);
        blockNeighbor = CheckBlockNeighbor(blockNeighborCoords);
        lightLevel = GetBlockLightLevel(blockNeighborCoords);
        if (blockNeighbor == null || blockNeighbor.Transparent)
        {
            CreateFaceMesh(vertices, blockCoords, blockElement, "East", lightLevel);
        }
    }

    private void CreateFaceMesh(Vector3[] vertices, Vector3I blockChunkCoords, Dictionary<string, dynamic> blockElement, string face, sbyte lightLevel)
    {
        Dictionary<string, dynamic> elementFace = blockElement["Faces"][face];
        float blockLayer = Atlases.BlockLayers["Placeholder"];

        if (Atlases.BlockLayers.ContainsKey(elementFace["Texture"]))
        {
            blockLayer = Atlases.BlockLayers[elementFace["Texture"]];
        }

        Vector2 uvA = new Vector2(1, 0);
        Vector2 uvB = new Vector2(1, 1);
        Vector2 uvC = new Vector2(0, 1);
        Vector2 uvD = new Vector2(0, 0);

        Vector3 a = vertices[faceVertices[face][0]] + blockChunkCoords;
        Vector3 b = vertices[faceVertices[face][1]] + blockChunkCoords;
        Vector3 c = vertices[faceVertices[face][2]] + blockChunkCoords;
        Vector3 d = vertices[faceVertices[face][3]] + blockChunkCoords;

        Vector2[] uvTriangle1 = [uvA, uvB, uvC];
        Vector2[] uvTriangle2 = [uvA, uvC, uvD];

        Vector2 layerVector = new(blockLayer, 0);
        Vector2[] layerVectors = [layerVector, layerVector, layerVector];

        Vector3[] triangle1 = [a, b, c];
        Vector3[] triangle2 = [a, c, d];

        float lightAdjustment = (float)lightLevel / 15 + 0.05f;

        surfaceTool.SetColor(new Color("white") * faceColorAdjustments[face] * lightAdjustment);
        surfaceTool.AddTriangleFan(triangle1, uvTriangle1, uv2S: layerVectors);
        surfaceTool.AddTriangleFan(triangle2, uvTriangle2, uv2S: layerVectors);
    }

    private BlockData CheckBlockNeighbor(Vector3I neighborCoords)
    {
        if (neighborCoords.Y < 0 || neighborCoords.Y >= worldHeight) { return null; }

        if (neighborCoords.X >= 0 && neighborCoords.X < chunkSize && neighborCoords.Z >= 0 && neighborCoords.Z < chunkSize)
        {
            return blockDataArray[neighborCoords.X, neighborCoords.Y, neighborCoords.Z];
        }

        if (neighborCoords.X < 0)
        {
            return CheckBlockNeighborChunk(chunkCoords - new Vector2I(1, 0), new Vector3I(chunkSize - 1, neighborCoords.Y, neighborCoords.Z));
        }
        if (neighborCoords.X >= chunkSize)
        {
            return CheckBlockNeighborChunk(chunkCoords + new Vector2I(1, 0), new Vector3I(0, neighborCoords.Y, neighborCoords.Z));
        }
        if (neighborCoords.Z < 0)
        {
            return CheckBlockNeighborChunk(chunkCoords - new Vector2I(0, 1), new Vector3I(neighborCoords.X, neighborCoords.Y, chunkSize - 1));
        }
        if (neighborCoords.Z >= chunkSize)
        {
            return CheckBlockNeighborChunk(chunkCoords + new Vector2I(0, 1), new Vector3I(neighborCoords.X, neighborCoords.Y, 0));
        }

        return null;
    }

    private BlockData CheckBlockNeighborChunk(Vector2I chunkNeighborCoords, Vector3I neighborCoords)
    {
        Chunk chunkNeighbor = GetNodeOrNull<Chunk>($"../Chunk{chunkNeighborCoords.X}x{chunkNeighborCoords.Y}");
        if (chunkNeighbor == null) { return null; }

        return chunkNeighbor.blockDataArray[neighborCoords.X, neighborCoords.Y, neighborCoords.Z];;
    }

    private sbyte GetBlockLightLevel(Vector3I neighborCoords)
    {
        if (neighborCoords.Y < 0 || neighborCoords.Y >= worldHeight) { return -1; }

        if (neighborCoords.X >= 0 && neighborCoords.X < chunkSize && neighborCoords.Z >= 0 && neighborCoords.Z < chunkSize)
        {
            return lightLevels[neighborCoords.X, neighborCoords.Y, neighborCoords.Z];
        }

        if (neighborCoords.X < 0)
        {
            return GetBlockLightLevelInNeighborChunk(chunkCoords - new Vector2I(1, 0), new Vector3I(chunkSize - 1, neighborCoords.Y, neighborCoords.Z));
        }
        if (neighborCoords.X >= chunkSize)
        {
            return GetBlockLightLevelInNeighborChunk(chunkCoords + new Vector2I(1, 0), new Vector3I(0, neighborCoords.Y, neighborCoords.Z));
        }
        if (neighborCoords.Z < 0)
        {
            return GetBlockLightLevelInNeighborChunk(chunkCoords - new Vector2I(0, 1), new Vector3I(neighborCoords.X, neighborCoords.Y, chunkSize - 1));
        }
        if (neighborCoords.Z >= chunkSize)
        {
            return GetBlockLightLevelInNeighborChunk(chunkCoords + new Vector2I(0, 1), new Vector3I(neighborCoords.X, neighborCoords.Y, 0));
        }

        return -1;
    }

    private sbyte GetBlockLightLevelInNeighborChunk(Vector2I chunkNeighborCoords, Vector3I neighborCoords)
    {
        Chunk chunkNeighbor = GetNodeOrNull<Chunk>($"../Chunk{chunkNeighborCoords.X}x{chunkNeighborCoords.Y}");
        if (chunkNeighbor == null) { return -1; }

        return chunkNeighbor.lightLevels[neighborCoords.X, neighborCoords.Y, neighborCoords.Z];;
    }

    public void PlaceBlock(Vector3I blockCoords, string blockType)
    {
        if (blockType == "")
        {
            blockDataArray[blockCoords.X, blockCoords.Y, blockCoords.Z] = null;
            blockLightMask[blockCoords.X, blockCoords.Y, blockCoords.Z] = 0;
        }
        else
        {
            if (blockCoords.Y < 0 || blockCoords.Y == worldHeight) { return; }

            Chunk chunkNeighbor;
            if (blockCoords.X < 0)
            {
                chunkNeighbor = GetNodeOrNull<Chunk>($"../Chunk{chunkCoords.X - 1}x{chunkCoords.Y}");
                if (chunkNeighbor != null)
                {
                    chunkNeighbor.PlaceBlock(new Vector3I(chunkSize - 1, blockCoords.Y, blockCoords.Z), blockType);
                }
                return;
            }
            if (blockCoords.X == chunkSize)
            {
                chunkNeighbor = GetNodeOrNull<Chunk>($"../Chunk{chunkCoords.X + 1}x{chunkCoords.Y}");
                if (chunkNeighbor != null)
                {
                    chunkNeighbor.PlaceBlock(new Vector3I(0, blockCoords.Y, blockCoords.Z), blockType);
                }
                return;
            }

            if (blockCoords.Z < 0)
            {
                chunkNeighbor = GetNodeOrNull<Chunk>($"../Chunk{chunkCoords.X}x{chunkCoords.Y - 1}");
                if (chunkNeighbor != null)
                {
                    chunkNeighbor.PlaceBlock(new Vector3I(blockCoords.X, blockCoords.Y, chunkSize - 1), blockType);
                }
                return;
            }

            if (blockCoords.Z == chunkSize)
            {
                chunkNeighbor = GetNodeOrNull<Chunk>($"../Chunk{chunkCoords.X}x{chunkCoords.Y + 1}");
                if (chunkNeighbor != null)
                {
                    chunkNeighbor.PlaceBlock(new Vector3I(blockCoords.X, blockCoords.Y, 0), blockType);
                }
                return;
            }

            blockDataArray[blockCoords.X, blockCoords.Y, blockCoords.Z] = new BlockData(blockCoords, blockType, false);
            blockLightMask[blockCoords.X, blockCoords.Y, blockCoords.Z] = lightSolidBlock;
        }

        Update();

        if (blockCoords.X == 0)
        {
            UpdateNeighborBlockMesh(chunkCoords - new Vector2I(1, 0));
        }

        if (blockCoords.X == chunkSize - 1)
        {
            UpdateNeighborBlockMesh(chunkCoords + new Vector2I(1, 0));
        }

        if (blockCoords.Z == 0)
        {
            UpdateNeighborBlockMesh(chunkCoords - new Vector2I(0, 1));
        }

        if (blockCoords.Z == chunkSize - 1)
        {
            UpdateNeighborBlockMesh(chunkCoords + new Vector2I(0, 1));
        }

    }

    public void RemoveBlock(Vector3I blockCoords)
    {
        PlaceBlock(blockCoords, "");
    }
}