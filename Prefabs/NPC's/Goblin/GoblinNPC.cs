using Godot;
using System;

public partial class GoblinNPC : CharacterBody3D
{
	private AnimationPlayer myAnimationPlayer;
	Label3D dialogue;

	public Timer myTime;

	CharacterBody3D goblin;

	private string currentAnimation = "default";

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		myAnimationPlayer = GetNode("AnimationPlayer") as AnimationPlayer;
		ChangeAnimation("idle");
		goblin = GetTree().GetNodesInGroup("NPC")[0] as CharacterBody3D;
		dialogue = goblin.GetNode<Label3D>("Dialogue");
		myTime = goblin.GetNode<Timer>("Timer");
		myTime.Stop();
		myTime.Timeout += onTimerTimeout;
		myTime.WaitTime = 1;
	}

	private void ChangeAnimation(string requestedAnimation) // change animation
	{
		if (currentAnimation == requestedAnimation) { return; }

		myAnimationPlayer.Play(requestedAnimation);
		currentAnimation = requestedAnimation;
	}

	private void _on_body_entered(Node3D body)
	{
		if (body.IsInGroup("Player"))
		{
			//GameMaster.currentInteractable
			myTime.Stop();
			ChangeAnimation("talk");
			dialogue.Text = "Hello!";
			dialogue.Show();
			if (GameMaster.menu && !GameMaster.paused) //in a menu but not paused, I.E. you are interacting :D
			{
				dialogue.Text = "How may I help you?";
			} 
		}
	}

	private void _on_body_exited(Node3D body)
	{
		if (body.IsInGroup("Player") && !GameMaster.menu)
		{
			ChangeAnimation("idle");
			dialogue.Text = "Goodbye!";
			myTime.Start();
		}
	}

	private void onTimerTimeout()
	{
		myTime.Stop();
		dialogue.Hide();
	}
	
}
