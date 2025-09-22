using Godot;
using System;

public partial class Coords : Label
{
    Player player;

    public override void _Ready()
    {
        player = GetNode<Player>("/root/Main/Player");
    }

    public override void _Process(double delta)
    {
        Text = player.Position.ToString();
    }

}
