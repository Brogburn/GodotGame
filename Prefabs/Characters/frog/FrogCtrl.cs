using Godot;
using System;
using System.Data.Common;
using System.IO.Pipes;


public partial class FrogCtrl : CharacterBody3D
{
	private AnimationPlayer myAnimationPlayer;

	Label3D interactNote;
	private string currentAnimation = "default";
	PlayerData character;

	CharacterBody3D frog;

	CharacterBody3D npc;
	Node3D armature;
	Camera3D camera;

	Node3D springArmPivot;
	SpringArm3D springArm;
	public bool interactable;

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
		ChangeAnimation("idle");
		Input.MouseMode = Input.MouseModeEnum.Captured;
		frog = GetTree().GetNodesInGroup("Player")[0] as CharacterBody3D;
		camera = frog.GetNode<Camera3D>("SpringArmPivot/SpringArm3D/Camera3D");
		springArmPivot = frog.GetNode<Node3D>("SpringArmPivot");
		armature = frog.GetNode<Node3D>("Armature_004");
		camera.Fov = 40;
		interactable = false;
		interactNote = frog.GetNode<Label3D>("SpringArmPivot/SpringArm3D/Camera3D/InteractNote");
		frog.GlobalPosition = character.PlayerPosition;
		armature.Rotation = character.PlayerRotation;
		springArmPivot.Rotation = character.CameraRotation;
		GameMaster.paused = false;
		GameMaster.menu = false;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (Input.IsActionJustPressed("pause")) // pausing
		{
			if (!GameMaster.paused && !GameMaster.menu) // if not paused yet, pausing, saving game, opening pause menu
			{
				if (currentAnimation == "hop") ChangeAnimation("idle");
				GameMaster.paused = true; // pausing
				character.PlayerPosition = frog.GlobalPosition; // saving character info
				character.PlayerRotation = armature.Rotation;
				character.CameraRotation = springArmPivot.Rotation;
				GameMaster.SavePlayerData(GameMaster.currentSlotNum);
				GameMaster.instance.openMenu(true);
			}
			else if(GameMaster.menu) // some menu open, then pressing esc again unpauses
			{
				GameMaster.paused = false;
				GameMaster.menu = false;
				Input.MouseMode = Input.MouseModeEnum.Captured;
				GameMaster.instance.canvasLayers[0].Hide();
			}
		}

		if (Input.IsActionJustPressed("interact") && interactable && !GameMaster.menu) { GameMaster.instance.openMenu(true); } // interacting, interactable, and not currently in menu

		if (@event is InputEventMouseMotion)
		{
			if (GameMaster.menu == true) { return; }// if paused, ignore
	
			InputEventMouseMotion motion = (InputEventMouseMotion)@event; // mouse movement means not afk, reset timer and FOV
			afkTime = 0.0f;
			camera.Fov = 40;
			springArmPivot.Rotation = new Vector3(Mathf.Clamp(springArmPivot.Rotation.X - motion.Relative.Y / 200, -1, .25f), // camera rotation
				springArmPivot.Rotation.Y - motion.Relative.X / 200, 0);

		}
	}

	public override void _Process(double delta)
	{

		if (GameMaster.menu == true) // if game paused, ignore everything
		{
			return;
		}

		DoGfx();
		GlobalPosition = frog.GlobalPosition;
		camera.LookAt(springArmPivot.GlobalPosition);
		if (Input.IsAnythingPressed()) // check for interaction to avoid afk
		{
			afkTime = 0.0f;
			camera.Fov = 40;
			armature.Rotation = new Vector3(frog.Rotation.X, Mathf.LerpAngle(armature.Rotation.Y, // character rotation to match camera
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
		if (GameMaster.menu == true) // if paused, ignore everything
		{
			return;
		}
		velocity = Velocity;

		if (Input.IsActionPressed("run")) { Speed = RunSpeed; } // sprinting vs walking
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


	public void DoGfx() // animation depending on velocity
	{
		if (IsOnFloor() == true)
		{
			if (MathF.Abs(direction.X) >= 0.1f || MathF.Abs(direction.Z) >= 0.1f) { ChangeAnimation("hop"); }
			if (MathF.Abs(direction.X) < 0.1f && MathF.Abs(direction.Y) < 0.1f && MathF.Abs(direction.Z) < 0.1f) { ChangeAnimation("idle"); }
		}
	}

	private void ChangeAnimation(string requestedAnimation) // change animation
	{
		if (currentAnimation == requestedAnimation) { return; }

		myAnimationPlayer.Play(requestedAnimation);
		currentAnimation = requestedAnimation;
	}

	private void _on_body_entered(Node3D body)
	{
		if (body.IsInGroup("Interactable"))
		{
			if (body.IsInGroup("NPC"))
			{
				npc = body as CharacterBody3D;
				//ID = npc.GetMeta()
				interactNote.Show();
				interactable = true;
			}
		}
	}

	private void _on_body_exited(Node3D body)
	{
		if (body.IsInGroup("Interactable"))
		{
			if (body.IsInGroup("NPC"))
			{
				interactNote.Hide();
				interactable = false;
				//GameMaster.menu = false;
				Input.MouseMode = Input.MouseModeEnum.Captured;
			}
		}
	}
}