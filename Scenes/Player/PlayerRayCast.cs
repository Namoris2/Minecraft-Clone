using Godot;
using System;

public partial class PlayerRayCast : RayCast3D
{
	BlockOutline blockOutline;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		blockOutline = GetNode<BlockOutline>("/root/Main/BlockOutline");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (IsColliding() && GetCollider() is Chunk collidedChunk)
		{
			Vector3 blockCollisionPosition = GetCollisionPoint() - 0.5f * GetCollisionNormal();
			Vector3I blockGlobalPosition = new(Mathf.FloorToInt(blockCollisionPosition.X), Mathf.FloorToInt(blockCollisionPosition.Y), Mathf.FloorToInt(blockCollisionPosition.Z));
			GetNode<Label>("/root/Main/UI/BlockCoords").Text = blockGlobalPosition.ToString();

			//collidedChunk.CreateBlockOutline(blockGlobalPosition - (Vector3I)collidedChunk.Position);

			if (Input.IsActionJustPressed("Break"))
			{
				collidedChunk.RemoveBlock(blockGlobalPosition - (Vector3I)collidedChunk.Position);
			}

			if (Input.IsActionJustPressed("Place"))
			{
				collidedChunk.PlaceBlock(blockGlobalPosition - (Vector3I)collidedChunk.Position + (Vector3I)GetCollisionNormal(), "Stone");
			}

			blockOutline.Show();
			blockOutline.Position = blockGlobalPosition;
		}

		else
		{
			blockOutline.Hide();
		}
	}
}
