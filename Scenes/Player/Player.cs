using Godot;
using System;
using System.Runtime.CompilerServices;

public partial class Player : CharacterBody3D
{
    float speed = 8;
    float verticalSpeed = 0;
    float sensitivity = 0.3f;

    Node3D playerHead;

    public override void _Ready()
    {
        playerHead = GetNode<Node3D>("Head");

        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _Process(double delta)
    {
    }


    public override void _PhysicsProcess(double delta)
    {
        if (Input.MouseMode != Input.MouseModeEnum.Captured) { return; }
        if (Input.IsActionPressed("MoveUp") && !Input.IsActionPressed("MoveDown"))
        {
            verticalSpeed = 1;
        }
        else if (!Input.IsActionPressed("MoveUp") && Input.IsActionPressed("MoveDown"))
        {
            verticalSpeed = -1;
        }
        else
        {
            verticalSpeed = 0;
        }

        Vector2 inputDirection = Input.GetVector("MoveLeft", "MoveRight", "MoveForward", "MoveBack");
        Vector3 direction = Transform.Basis * new Vector3(inputDirection.X, verticalSpeed, inputDirection.Y);
        Velocity = direction * speed;

        MoveAndSlide();
    }

    public override void _Input(InputEvent @event)
    {
        if (Input.IsMouseButtonPressed(MouseButton.Left) && Input.MouseMode != Input.MouseModeEnum.Captured)
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
        }

        if (Input.MouseMode != Input.MouseModeEnum.Captured) { return; }

        if (@event is InputEventMouseMotion)
        {
            InputEventMouseMotion mouseMotion = (InputEventMouseMotion)@event;
            RotateY(-Mathf.DegToRad(mouseMotion.Relative.X * sensitivity));
            playerHead.RotateX(-Mathf.DegToRad(mouseMotion.Relative.Y * sensitivity));
        }

        if (Input.IsKeyPressed(Key.Escape))
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }
    }
}
