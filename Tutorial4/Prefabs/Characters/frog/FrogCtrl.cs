using Godot;
using System;


public partial class FrogCtrl : CharacterBody3D
{
	private AnimationPlayer myAnimationPlayer;


	private string currentAnimation = "idle";
	PlayerData character;

	CharacterBody3D frog;
	Node3D armature;
	Camera3D camera;

	Node3D springArmPivot;
	SpringArm3D springArm;

	private Vector3 direction;
	private Vector3 velocity;

	public float Speed = 5.0f;
	public float RunSpeed = 15.0f;
	public float WalkSpeed = 5.0f;
	public const float JumpVelocity = 15.0f;
	public float afkTime = 0.0f;

	[Export] public int Sensitivity = 5;

	public const float LERP_VAL = 0.15f;


	public override void _Ready()
	{
		//load character saved in slot
		if (GameMaster.currentSlotNum == 1)
		{
			character = GameMaster.loadedPlayerDataSlot1;
		}
		if (GameMaster.currentSlotNum == 2)
		{
			character = GameMaster.loadedPlayerDataSlot2;
		}
		if (GameMaster.currentSlotNum == 3)
		{
			character = GameMaster.loadedPlayerDataSlot3;
		}

		myAnimationPlayer = GetNode("AnimationPlayer") as AnimationPlayer;
		ChangeAnimation(currentAnimation);
		Input.MouseMode = Input.MouseModeEnum.Captured;
		frog = GetTree().GetNodesInGroup("Player")[0] as CharacterBody3D;
		camera = frog.GetNode<Camera3D>("SpringArmPivot/SpringArm3D/Camera3D");
		springArmPivot = frog.GetNode<Node3D>("SpringArmPivot");
		armature = frog.GetNode<Node3D>("Armature_004");
		camera.Fov = 50;
		frog.GlobalPosition = character.PlayerPosition;
		armature.Rotation = character.PlayerRotation;
		springArmPivot.Rotation = character.CameraRotation;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (Input.IsActionJustPressed("quit"))
		{
			character.PlayerPosition = frog.GlobalPosition;
			character.PlayerRotation = armature.Rotation;
			character.CameraRotation = springArmPivot.Rotation;
			GameMaster.SavePlayerData(GameMaster.currentSlotNum); 
			GetTree().Quit();
		}

		if (@event is InputEventMouseMotion)
		{
			InputEventMouseMotion motion = (InputEventMouseMotion)@event;
			afkTime = 0.0f;
			camera.Fov = 50;
			springArmPivot.Rotation = new Vector3(Mathf.Clamp(springArmPivot.Rotation.X - motion.Relative.Y/200, -1, .25f),
				springArmPivot.Rotation.Y - motion.Relative.X/200, 0);

		}
	}

	public override void _Process(double delta)
	{
		DoGfx();
		GlobalPosition = frog.GlobalPosition;
		camera.LookAt(springArmPivot.GlobalPosition);
		if (Input.IsAnythingPressed())
		{
			afkTime = 0.0f;
			camera.Fov = 50;
			armature.Rotation = new Vector3(frog.Rotation.X, Mathf.LerpAngle(armature.Rotation.Y,
				Mathf.Atan2(-velocity.X, -velocity.Z), 8f * (float)delta), frog.Rotation.Z);
		}
		else
		{
			// idle animation
			afkTime += (float)delta;
			if (afkTime >= 5f)
			{
				if (camera.Fov < 100) { camera.Fov += (float)delta; }
				springArmPivot.RotateY(0.1f * (float)delta);
			}
		}
	}


	public override void _PhysicsProcess(double delta)
	{
		velocity = Velocity;

		if (Input.IsActionPressed("run")) { Speed = RunSpeed; }
		else { Speed = WalkSpeed; }

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
			ChangeAnimation("goofy_ahh_jump");
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = Input.GetVector("left", "right", "forward", "back");
		Vector3 inputVector = new Vector3(inputDir.X, 0, inputDir.Y);
		direction = (springArmPivot.GlobalTransform.Basis * inputVector).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}


	public void DoGfx()
	{
		if (IsOnFloor() == true)
		{
			if (MathF.Abs(direction.X) >= 0.1f || MathF.Abs(direction.Z) >= 0.1f) { ChangeAnimation("hop"); }
			if (MathF.Abs(direction.X) < 0.1f && MathF.Abs(direction.Y) < 0.1f && MathF.Abs(direction.Z) < 0.1f) { ChangeAnimation("idle"); }
		}
	}

	private void ChangeAnimation(string requestedAnimation)
	{
		if (currentAnimation == requestedAnimation) { return; }

		myAnimationPlayer.Play(requestedAnimation);
		currentAnimation = requestedAnimation;
	}
}