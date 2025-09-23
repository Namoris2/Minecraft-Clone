using Godot;
using System;
using System.Collections.Generic;

public partial class World : Node3D
{
	public static Dictionary<string, Model_Cube> LoadedBlockModels = new();

	FastNoiseLite noise;

	int renderDistance = 2;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		noise = new()
		{
			Seed = 300,
		};

		ChunkSpiral(renderDistance * 2 + 1);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	// Algorithm to generate chunks in spiral
	private void ChunkSpiral(int renderDistance)
	{
		int x, y, dx, dy;
		x = y = dx = 0;
		dy = -1;
		int t = renderDistance;
		int maxI = renderDistance * renderDistance;
		for (int i = 0; i < maxI; i++)
		{
			if ((-renderDistance / 2 <= x) && (x <= renderDistance / 2) && (-renderDistance / 2 <= y) && (y <= renderDistance / 2))
			{
				GenerateChunk(new(x, y));
			}
			if ((x == y) || ((x < 0) && (x == -y)) || ((x > 0) && (x == 1 - y)))
			{
				t = dx;
				dx = -dy;
				dy = t;
			}
			x += dx;
			y += dy;
		}

		foreach (Chunk chunk in GetChildren())
		{
			chunk.UpdateBlockMesh();
		}
	}

	private void GenerateChunk(Vector2I chunkCoords)
	{
		Chunk newChunk = (Chunk)GD.Load<PackedScene>("res://Scenes/World/Chunk/Chunk.tscn").Instantiate();
		newChunk.Name = $"Chunk{chunkCoords.X}x{chunkCoords.Y}";
		AddChild(newChunk);
		newChunk.GenerateChunk(chunkCoords, noise);
	}

	public static void SaveLoadedBlockModel(string blockType)
	{
		if (LoadedBlockModels.ContainsKey(blockType)) { return; }

		Model_Cube blockModel = (Model_Cube)Activator.CreateInstance(Type.GetType($"Model_{blockType}"));
		LoadedBlockModels.Add(blockType, blockModel);
	}
}
