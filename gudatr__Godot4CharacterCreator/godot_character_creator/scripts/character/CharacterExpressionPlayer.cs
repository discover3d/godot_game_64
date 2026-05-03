using Godot;
using System;

namespace GAC {

public partial class CharacterExpressionPlayer : Skeleton3D
{	
	private AudioStreamPlayer3D audioPlayer;
	
	private bool setup = false;
	
	private CharacterMood currentMood = CharacterMood.Indifferent;
	
	private float currentMoodIntensity = 1f;
	
	private CharacterMood nextMood = CharacterMood.Indifferent;
	
	private float nextMoodIntensity = 1f;
	
	private int jawIndex = 0;
	
	private int neckIndex = 0;
	
	private int headIndex = 0;
	
	private int rightEyeIndex = 0;
	
	private int rightLowerLidIndex= 0;
	
	private int rightUpperLidIndex = 0;
	
	private int leftEyeIndex = 0;
	
	private int leftLowerLidIndex= 0;
	
	private int leftUpperLidIndex = 0;
	
	private Vector3 lookAtTarget = Vector3.Zero;
	
	private bool lookAtActive = false;
	
	private float lookAtIntensity = 0;
	
	private Vector3 lookAtBoneAdjustmentNeck = Vector3.Zero;
	
	private Vector3 lookAtBoneAdjustmentHead = Vector3.Zero;
	
	private bool autoBlink = false;
	
	private float sinceLastBlink = 0;
	
	private string audioBus = "None";
		
	public void Setup(){
		jawIndex = FindBone("jaw");
		neckIndex = FindBone("neck");
		headIndex = FindBone("head");
		
		leftEyeIndex = FindBone("eye_l");
		leftLowerLidIndex = FindBone("lolid_l");
		leftUpperLidIndex = FindBone("uplid_l");
		
		rightEyeIndex = FindBone("eye_r");
		rightLowerLidIndex = FindBone("lolid_r");
		rightUpperLidIndex = FindBone("uplid_r");
		
		audioPlayer = GetParent().GetNode("AudioStreamPlayer3D") as AudioStreamPlayer3D;
		
		setup = true;
	}
	
	public (CharacterMood,float,CharacterMood,float) GetMoodInfo(){
		return (currentMood, currentMoodIntensity, nextMood, nextMoodIntensity);
	}
	
	public void SetMood(CharacterMood mood, float intensity){
		
	}
	
	public void FadeToMood(CharacterMood mood, float intensity, float time = 0.66f){
		
	}
	
	public override void _Process(double delta){
		if(!setup) return;
	}
	
	public bool Speak(AudioStream stream, Action callback) {
		return true;
	}
	
	public void LookAt(){
		
	}
	
	public void StopLookingAt(){
		
	}
	
	public void LetEyesWander(float intensity, float duration){
		
	}
	
	public void LetHeadWander(float intensity, float duration){
		
	}
	
	public void Blink(float intensity, float duration){
		
	}
	
	public void EnableAutoBlink(float averageTime, float maxDeviation){
		
	}
	
	public void DisableAutoBlink(){
		autoBlink = false;
	}
	
}

public enum CharacterMood {
	Indifferent,
	Angry,
	Sad,
	Disgusted
}

	
}
