using Godot;
using System;

//[Tool]
public partial class BlockOutline : MeshInstance3D
{
	Vector3[] vertices =
	[
		new Vector3(0, 0, 0),
		new Vector3(1, 0, 0),
		new Vector3(0, 1, 0),
		new Vector3(1, 1, 0),
		new Vector3(0, 0, 1),
		new Vector3(1, 0, 1),
		new Vector3(0, 1, 1),
		new Vector3(1, 1, 1)
	];

	int[] topFaceVertices = [2, 3, 7, 6];
	int[] downFaceVertices = [0, 1, 5, 4];

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// CreateOutline();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void CreateOutline()
	{
		SurfaceTool outlineTool = new SurfaceTool();
		outlineTool.Begin(Mesh.PrimitiveType.LineStrip);
		outlineTool.SetColor(new Color("black"));

		foreach (int vertex in topFaceVertices)
		{
			outlineTool.AddVertex(vertices[vertex]);
		}
		outlineTool.AddVertex(vertices[topFaceVertices[0]]);

		for (int i = 0; i < downFaceVertices.Length; i++)
		{
			outlineTool.AddVertex(vertices[downFaceVertices[i]]);
			outlineTool.AddVertex(vertices[topFaceVertices[i]]);
			outlineTool.AddVertex(vertices[downFaceVertices[i]]);
		}
		outlineTool.AddVertex(vertices[downFaceVertices[0]]);

		Mesh = outlineTool.Commit();
	}
}
