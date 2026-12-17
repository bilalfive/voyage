using System;
using UnityEngine;

public class GUIScript : MonoBehaviour
{
	private void OnGUI()
	{
		this.scrollPos2 = GUI.BeginScrollView(new Rect(10f, 10f, 120f, 285f), this.scrollPos2, new Rect(0f, 0f, 100f, 525f));
		if (GUI.Button(new Rect(0f, 0f, 100f, 20f), "Idle Stand"))
		{
			this.IdleStand();
		}
		if (GUI.Button(new Rect(0f, 25f, 100f, 20f), "Idle Ready"))
		{
			this.IdleReady();
		}
		if (GUI.Button(new Rect(0f, 50f, 100f, 20f), "Idle Monster"))
		{
			this.IdleMonster();
		}
		if (GUI.Button(new Rect(0f, 75f, 100f, 20f), "Weapon Stand"))
		{
			this.WeaponStand();
		}
		if (GUI.Button(new Rect(0f, 100f, 100f, 20f), "Pistol Ready"))
		{
			this.PistolReady();
		}
		if (GUI.Button(new Rect(0f, 125f, 100f, 20f), "1 Hand Sword"))
		{
			this.OneHandSwordIdle();
		}
		if (GUI.Button(new Rect(0f, 150f, 100f, 20f), "Bow"))
		{
			this.BowIdle();
		}
		if (GUI.Button(new Rect(0f, 175f, 100f, 20f), "Motorbike"))
		{
			this.MotorbikeIdle();
		}
		if (GUI.Button(new Rect(0f, 200f, 100f, 20f), "RollerBlade"))
		{
			this.RollerBladeStand();
		}
		if (GUI.Button(new Rect(0f, 225f, 100f, 20f), "Skateboard"))
		{
			this.SkateboardIdle();
		}
		if (GUI.Button(new Rect(0f, 250f, 100f, 20f), "Climbing"))
		{
			this.ClimbIdle();
		}
		if (GUI.Button(new Rect(0f, 275f, 100f, 20f), "Office"))
		{
			this.OfficeSitting();
		}
		if (GUI.Button(new Rect(0f, 300f, 100f, 20f), "Swimming"))
		{
			this.Swim();
		}
		if (GUI.Button(new Rect(0f, 325f, 100f, 20f), "Wand/Staff"))
		{
			this.WandStand();
		}
		if (GUI.Button(new Rect(0f, 350f, 100f, 20f), "Cards"))
		{
			this.DealerIdle();
		}
		if (GUI.Button(new Rect(0f, 375f, 100f, 20f), "Breakdancing"))
		{
			this.SixStep();
		}
		if (GUI.Button(new Rect(0f, 400f, 100f, 20f), "Katana"))
		{
			this.KatanaNinjaDraw();
		}
		if (GUI.Button(new Rect(0f, 425f, 100f, 20f), "Soccer"))
		{
			this.Soccer();
		}
		if (GUI.Button(new Rect(0f, 450f, 100f, 20f), "Giant"))
		{
			this.Giant();
		}
		if (GUI.Button(new Rect(0f, 475f, 100f, 20f), "Zombie"))
		{
			this.Zombie();
		}
		if (GUI.Button(new Rect(0f, 500f, 100f, 20f), "IceHockey"))
		{
			this.IceHockeyIdle();
		}
		GUI.EndScrollView();
		if (this.idleStandbool)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 150f, 285f), this.scrollPosition, new Rect(0f, 0f, 120f, 2600f));
			if (GUI.Button(new Rect(0f, 0f, 100f, 20f), "Idle Cheer"))
			{
				this.IdleCheer();
			}
			if (GUI.Button(new Rect(0f, 25f, 120f, 20f), "Idle Come Here"))
			{
				this.ComeHere();
			}
			if (GUI.Button(new Rect(0f, 50f, 120f, 20f), "Idle Keep Back"))
			{
				this.IdleKeepBack();
			}
			if (GUI.Button(new Rect(0f, 75f, 100f, 20f), "Idle Sad"))
			{
				this.IdleSad();
			}
			if (GUI.Button(new Rect(0f, 100f, 100f, 20f), "Idle Walk"))
			{
				this.IdleWalk();
			}
			if (GUI.Button(new Rect(0f, 125f, 120f, 20f), "Idle Strafe Right"))
			{
				this.IdleStrafeRight();
			}
			if (GUI.Button(new Rect(0f, 150f, 120f, 20f), "Idle Strafe Left"))
			{
				this.IdleStrafeLeft();
			}
			if (GUI.Button(new Rect(0f, 175f, 120f, 20f), "Strafe Run Left"))
			{
				this.StrafeRunLeft();
			}
			if (GUI.Button(new Rect(0f, 200f, 120f, 20f), "Strafe Run Right"))
			{
				this.StrafeRunRight();
			}
			if (GUI.Button(new Rect(0f, 225f, 120f, 20f), "Run Backward"))
			{
				this.RunBackward();
			}
			if (GUI.Button(new Rect(0f, 250f, 120f, 20f), "Run Back Left"))
			{
				this.RunBackLeft();
			}
			if (GUI.Button(new Rect(0f, 275f, 120f, 20f), "Run Back Right"))
			{
				this.RunBackRight();
			}
			if (GUI.Button(new Rect(0f, 300f, 120f, 20f), "Cowboy1HandDraw"))
			{
				this.Cowboy1HandDraw();
			}
			if (GUI.Button(new Rect(0f, 325f, 120f, 20f), "Crate Push"))
			{
				this.CratePush();
			}
			if (GUI.Button(new Rect(0f, 350f, 120f, 20f), "Crate Pull"))
			{
				this.CratePull();
			}
			if (GUI.Button(new Rect(0f, 375f, 120f, 20f), "Idle 90 Deg Turns"))
			{
				this.IdleTurns();
			}
			if (GUI.Button(new Rect(0f, 400f, 120f, 20f), "Idle Meditate"))
			{
				this.IdleMeditate();
			}
			if (GUI.Button(new Rect(0f, 425f, 120f, 20f), "Idle 180"))
			{
				this.Idle180();
			}
			if (GUI.Button(new Rect(0f, 450f, 120f, 20f), "Idle Button Press"))
			{
				this.IdleButtonPress();
			}
			if (GUI.Button(new Rect(0f, 475f, 120f, 20f), "Idle Typing"))
			{
				this.IdleTyping();
			}
			if (GUI.Button(new Rect(0f, 500f, 120f, 20f), "Idle Stun"))
			{
				this.IdleStun();
			}
			if (GUI.Button(new Rect(0f, 525f, 120f, 20f), "Wood Cut"))
			{
				this.WoodCut();
			}
			if (GUI.Button(new Rect(0f, 550f, 120f, 20f), "Worker Hammer"))
			{
				this.WorkerHammer();
			}
			if (GUI.Button(new Rect(0f, 575f, 120f, 20f), "Worker Hammer 2"))
			{
				this.WorkerHammer2();
			}
			if (GUI.Button(new Rect(0f, 600f, 120f, 20f), "Worker Pickaxe"))
			{
				this.WorkerPickaxe();
			}
			if (GUI.Button(new Rect(0f, 625f, 120f, 20f), "Worker Pickaxe 2"))
			{
				this.WorkerPickaxe2();
			}
			if (GUI.Button(new Rect(0f, 650f, 120f, 20f), "Worker Shovel"))
			{
				this.WorkerShovel();
			}
			if (GUI.Button(new Rect(0f, 675f, 120f, 20f), "Worker Shovel 2"))
			{
				this.WorkerShovel2();
			}
			if (GUI.Button(new Rect(0f, 700f, 120f, 20f), "Idle Spew"))
			{
				this.IdleSpew();
			}
			if (GUI.Button(new Rect(0f, 725f, 120f, 20f), "Idle Mouth Wipe"))
			{
				this.IdleMouthWipe();
			}
			if (GUI.Button(new Rect(0f, 750f, 120f, 20f), "Crawl Idle"))
			{
				this.CrawlIdle();
			}
			if (GUI.Button(new Rect(0f, 775f, 120f, 20f), "Crawl Locomotion"))
			{
				this.CrawlLocomotion();
			}
			if (GUI.Button(new Rect(0f, 800f, 120f, 20f), "Prone Idle"))
			{
				this.ProneIdle();
			}
			if (GUI.Button(new Rect(0f, 825f, 120f, 20f), "Prone Locomotion"))
			{
				this.ProneLocomotion();
			}
			if (GUI.Button(new Rect(0f, 850f, 120f, 20f), "Idle Feed Throw"))
			{
				this.IdleFeedThrow();
			}
			if (GUI.Button(new Rect(0f, 875f, 120f, 20f), "Idle Standing Jump"))
			{
				this.IdleStandingJump();
			}
			if (GUI.Button(new Rect(0f, 900f, 120f, 20f), "Yawn"))
			{
				this.Yawn();
			}
			if (GUI.Button(new Rect(0f, 925f, 120f, 20f), "Heel Click"))
			{
				this.HeelClick();
			}
			if (GUI.Button(new Rect(0f, 950f, 120f, 20f), "Vader Choke"))
			{
				this.VaderChoke();
			}
			if (GUI.Button(new Rect(0f, 975f, 120f, 20f), "Watering Can Idle"))
			{
				this.WateringCan();
			}
			if (GUI.Button(new Rect(0f, 1000f, 120f, 20f), "Watering Can Watering"))
			{
				this.WateringCanWatering();
			}
			if (GUI.Button(new Rect(0f, 1025f, 120f, 20f), "Up Hill Walk"))
			{
				this.UpHillWalk();
			}
			if (GUI.Button(new Rect(0f, 1050f, 120f, 20f), "UphillWalk Hand Grab"))
			{
				this.UpHillWalkHandGrab();
			}
			if (GUI.Button(new Rect(0f, 1075f, 120f, 20f), "Walk Dehydrated"))
			{
				this.WalkDehydrated();
			}
			if (GUI.Button(new Rect(0f, 1100f, 120f, 20f), "Idle Sand Cover"))
			{
				this.IdleSandCover();
			}
			if (GUI.Button(new Rect(0f, 1125f, 120f, 20f), "Battle Roar"))
			{
				this.BattleRoar();
			}
			if (GUI.Button(new Rect(0f, 1150f, 120f, 20f), "Channel Cast Directed"))
			{
				this.ChannelCastDirected();
			}
			if (GUI.Button(new Rect(0f, 1175f, 120f, 20f), "Channel Cast Omni"))
			{
				this.ChannelCastOmni();
			}
			if (GUI.Button(new Rect(0f, 1200f, 120f, 20f), "Fire Breath"))
			{
				this.FireBreath();
			}
			if (GUI.Button(new Rect(0f, 1225f, 120f, 20f), "Mutilate"))
			{
				this.Mutilate();
			}
			if (GUI.Button(new Rect(0f, 1250f, 120f, 20f), "Storm Strike"))
			{
				this.StormStrike();
			}
			if (GUI.Button(new Rect(0f, 1275f, 120f, 20f), "Walk Backward"))
			{
				this.WalkBackward();
			}
			if (GUI.Button(new Rect(0f, 1300f, 120f, 20f), "Flashlight"))
			{
				this.Flashlight();
			}
			if (GUI.Button(new Rect(0f, 1325f, 120f, 20f), "ApplePick"))
			{
				this.ApplePick();
			}
			if (GUI.Button(new Rect(0f, 1350f, 120f, 20f), "Arm Flex"))
			{
				this.ArmFlex();
			}
			if (GUI.Button(new Rect(0f, 1375f, 120f, 20f), "Arm Flex 2"))
			{
				this.ArmFlex2();
			}
			if (GUI.Button(new Rect(0f, 1400f, 120f, 20f), "Arm Flex 3"))
			{
				this.ArmFlex3();
			}
			if (GUI.Button(new Rect(0f, 1425f, 120f, 20f), "Arm Flex 4"))
			{
				this.ArmFlex4();
			}
			if (GUI.Button(new Rect(0f, 1450f, 120f, 20f), "Cheer Knees"))
			{
				this.CheerKnees();
			}
			if (GUI.Button(new Rect(0f, 1475f, 120f, 20f), "Cheer Jump"))
			{
				this.CheerJump();
			}
			if (GUI.Button(new Rect(0f, 1500f, 120f, 20f), "Elvis Legs"))
			{
				this.ElvisLegs();
			}
			if (GUI.Button(new Rect(0f, 1525f, 120f, 20f), "Face Palm"))
			{
				this.FacePalm();
			}
			if (GUI.Button(new Rect(0f, 1550f, 120f, 20f), "Fishing"))
			{
				this.Fishing();
			}
			if (GUI.Button(new Rect(0f, 1575f, 120f, 20f), "Fist Pump"))
			{
				this.FistPump();
			}
			if (GUI.Button(new Rect(0f, 1600f, 120f, 20f), "Fist Pump 2"))
			{
				this.FistPump2();
			}
			if (GUI.Button(new Rect(0f, 1625f, 120f, 20f), "Gesture Crowd Pump"))
			{
				this.GestureCrowdPump();
			}
			if (GUI.Button(new Rect(0f, 1650f, 120f, 20f), "Gesture Cut Throat"))
			{
				this.GestureCutThroat();
			}
			if (GUI.Button(new Rect(0f, 1675f, 120f, 20f), "Gesture Hand Up"))
			{
				this.GestureHandUp();
			}
			if (GUI.Button(new Rect(0f, 1700f, 120f, 20f), "Gesture No Fear"))
			{
				this.GestureNoFear();
			}
			if (GUI.Button(new Rect(0f, 1725f, 120f, 20f), "Gesture Wonderful"))
			{
				this.GestureWonderful();
			}
			if (GUI.Button(new Rect(0f, 1750f, 120f, 20f), "Gesture Chest Pump Salute"))
			{
				this.GestureChestPumpSalute();
			}
			if (GUI.Button(new Rect(0f, 1775f, 120f, 20f), "Idle Sad Hips"))
			{
				this.IdleSadHips();
			}
			if (GUI.Button(new Rect(0f, 1800f, 120f, 20f), "Karate Greet"))
			{
				this.KarateGreet();
			}
			if (GUI.Button(new Rect(0f, 1825f, 120f, 20f), "Look Up"))
			{
				this.LookUp();
			}
			if (GUI.Button(new Rect(0f, 1850f, 120f, 20f), "Reveling"))
			{
				this.Reveling();
			}
			if (GUI.Button(new Rect(0f, 1875f, 120f, 20f), "Roar"))
			{
				this.Roar();
			}
			if (GUI.Button(new Rect(0f, 1900f, 120f, 20f), "Pointing"))
			{
				this.Pointing();
			}
			if (GUI.Button(new Rect(0f, 1925f, 120f, 20f), "Russian Dance"))
			{
				this.RussianDance();
			}
			if (GUI.Button(new Rect(0f, 1950f, 120f, 20f), "Running Dance"))
			{
				this.RunningDance();
			}
			if (GUI.Button(new Rect(0f, 1975f, 120f, 20f), "Sat Night Fever"))
			{
				this.SatNightFever();
			}
			if (GUI.Button(new Rect(0f, 2025f, 120f, 20f), "Walk Injured"))
			{
				this.WalkInjured();
			}
			if (GUI.Button(new Rect(0f, 2050f, 120f, 20f), "Knees Idle"))
			{
				this.KneesIdle();
			}
			if (GUI.Button(new Rect(0f, 2075f, 120f, 20f), "BackPack Off"))
			{
				this.BackPackOff();
			}
			if (GUI.Button(new Rect(0f, 2100f, 120f, 20f), "BackPackSearch"))
			{
				this.BackPackSearch();
			}
			if (GUI.Button(new Rect(0f, 2125f, 120f, 20f), "Idle Eat"))
			{
				this.IdleEat();
			}
			if (GUI.Button(new Rect(0f, 2150f, 120f, 20f), "Idle Drink"))
			{
				this.IdleDrink();
			}
			if (GUI.Button(new Rect(0f, 2175f, 120f, 20f), "IdleBandage"))
			{
				this.IdleBandage();
			}
			if (GUI.Button(new Rect(0f, 2200f, 120f, 20f), "Loser"))
			{
				this.Loser();
			}
			if (GUI.Button(new Rect(0f, 2225f, 120f, 20f), "Handstand"))
			{
				this.Handstand();
			}
			if (GUI.Button(new Rect(0f, 2250f, 120f, 20f), "ArmFlex5"))
			{
				this.ArmFlex5();
			}
			if (GUI.Button(new Rect(0f, 2275f, 120f, 20f), "ArmFlex6"))
			{
				this.ArmFlex6();
			}
			if (GUI.Button(new Rect(0f, 2300f, 120f, 20f), "BackPackGrab"))
			{
				this.BackPackGrab();
			}
			if (GUI.Button(new Rect(0f, 2325f, 120f, 20f), "Whistle"))
			{
				this.Whistle();
			}
			if (GUI.Button(new Rect(0f, 2350f, 120f, 20f), "Suicide Head Shot"))
			{
				this.SuicideHeadShot();
			}
			if (GUI.Button(new Rect(0f, 2375f, 120f, 20f), "Sexy Dance"))
			{
				this.SexyDance();
			}
			if (GUI.Button(new Rect(0f, 2400f, 120f, 20f), "Sexy Dance 2"))
			{
				this.SexyDance2();
			}
			if (GUI.Button(new Rect(0f, 2425f, 120f, 20f), "Sexy Dance 3"))
			{
				this.SexyDance3();
			}
			if (GUI.Button(new Rect(0f, 2450f, 120f, 20f), "Wall Sit"))
			{
				this.WallSit();
			}
			if (GUI.Button(new Rect(0f, 2475f, 120f, 20f), "WoodSaw"))
			{
				this.WoodSaw();
			}
			if (GUI.Button(new Rect(0f, 2500f, 120f, 20f), "BlackSmithHammer"))
			{
				this.BlackSmithHammer();
			}
			if (GUI.Button(new Rect(0f, 2525f, 120f, 20f), "BlackSmithForge"))
			{
				this.BlackSmithForge();
			}
			if (GUI.Button(new Rect(0f, 2550f, 120f, 20f), "Smoking 1"))
			{
				this.Smoking1();
			}
			if (GUI.Button(new Rect(0f, 2575f, 120f, 20f), "Smoking 2"))
			{
				this.Smoking2();
			}
			GUI.EndScrollView();
		}
		else if (this.idleReadybool)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 975f));
			if (GUI.Button(new Rect(0f, 0f, 100f, 20f), "Ready Fight") && this.animator.GetFloat("Curve") == 0f)
			{
				this.IdleFight();
			}
			if (GUI.Button(new Rect(0f, 25f, 100f, 20f), "Ready Crouch"))
			{
				this.IdleReadyCrouch();
			}
			if (GUI.Button(new Rect(0f, 50f, 100f, 20f), "Crouch 180"))
			{
				this.Crouch180();
			}
			if (GUI.Button(new Rect(0f, 75f, 100f, 20f), "Crouch Walk"))
			{
				this.CrouchWalk();
			}
			if (GUI.Button(new Rect(0f, 100f, 150f, 20f), "Crouch Walk Backward"))
			{
				this.CrouchWalkBackward();
			}
			if (GUI.Button(new Rect(0f, 125f, 150f, 20f), "Crouch Strafe Left"))
			{
				this.CrouchStrafeLeft();
			}
			if (GUI.Button(new Rect(0f, 150f, 150f, 20f), "Crouch Strafe Right"))
			{
				this.CrouchStrafeRight();
			}
			if (GUI.Button(new Rect(0f, 175f, 100f, 20f), "Ready Look"))
			{
				this.IdleReadyLook();
			}
			if (GUI.Button(new Rect(0f, 200f, 150f, 20f), "Wizard 1 Hand Throw"))
			{
				this.Wizard1HandThrow();
			}
			if (GUI.Button(new Rect(0f, 225f, 150f, 20f), "Wizard 2 Hand Throw"))
			{
				this.Wizard2HandThrow();
			}
			if (GUI.Button(new Rect(0f, 250f, 150f, 20f), "Wizard Block"))
			{
				this.WizardBlock();
			}
			if (GUI.Button(new Rect(0f, 275f, 150f, 20f), "Wizard Overhead"))
			{
				this.WizardOverhead();
			}
			if (GUI.Button(new Rect(0f, 300f, 150f, 20f), "Wizard Power Up"))
			{
				this.WizardPowerUp();
			}
			if (GUI.Button(new Rect(0f, 325f, 150f, 20f), "Wizard Eye Beam"))
			{
				this.WizardEyeBeam();
			}
			if (GUI.Button(new Rect(0f, 350f, 150f, 20f), "Wizard Neo Block"))
			{
				this.WizardNeoBlock();
			}
			if (GUI.Button(new Rect(0f, 375f, 150f, 20f), "Idle Dodge Left"))
			{
				this.IdleDodgeLeft();
			}
			if (GUI.Button(new Rect(0f, 400f, 150f, 20f), "Idle Dodge Right"))
			{
				this.IdleDodgeRight();
			}
			if (GUI.Button(new Rect(0f, 425f, 150f, 20f), "Idle Die"))
			{
				this.IdleDie();
			}
			if (GUI.Button(new Rect(0f, 450f, 150f, 20f), "Idle Run"))
			{
				this.IdleRun();
			}
			if (GUI.Button(new Rect(0f, 475f, 150f, 20f), "Run Jump"))
			{
				this.RunJump();
			}
			if (GUI.Button(new Rect(0f, 500f, 150f, 20f), "Run Dive"))
			{
				this.RunDive();
			}
			if (GUI.Button(new Rect(0f, 525f, 150f, 20f), "Idle Fly"))
			{
				this.IdleFly();
			}
			if (GUI.Button(new Rect(0f, 550f, 150f, 20f), "Fly Forward"))
			{
				this.FlyForward();
			}
			if (GUI.Button(new Rect(0f, 575f, 150f, 20f), "Fly Backward"))
			{
				this.FlyBackward();
			}
			if (GUI.Button(new Rect(0f, 600f, 150f, 20f), "Fly Left"))
			{
				this.FlyLeft();
			}
			if (GUI.Button(new Rect(0f, 625f, 150f, 20f), "Fly Right"))
			{
				this.FlyRight();
			}
			if (GUI.Button(new Rect(0f, 650f, 150f, 20f), "Fly Up"))
			{
				this.FlyUp();
			}
			if (GUI.Button(new Rect(0f, 675f, 150f, 20f), "Fly Down"))
			{
				this.FlyDown();
			}
			if (GUI.Button(new Rect(0f, 700f, 120f, 20f), "Running Slide"))
			{
				this.IdleSlide();
			}
			if (GUI.Button(new Rect(0f, 725f, 120f, 20f), "Idle Die 2"))
			{
				this.IdleDie2();
			}
			if (GUI.Button(new Rect(0f, 750f, 120f, 20f), "Loot"))
			{
				this.Loot();
			}
			if (GUI.Button(new Rect(0f, 775f, 120f, 20f), "SneakIdle"))
			{
				this.SneakIdle();
			}
			if (GUI.Button(new Rect(0f, 800f, 120f, 20f), "SneakForward"))
			{
				this.SneakForward();
			}
			if (GUI.Button(new Rect(0f, 825f, 120f, 20f), "SneakBackward"))
			{
				this.SneakBackward();
			}
			if (GUI.Button(new Rect(0f, 850f, 120f, 20f), "SneakLeft"))
			{
				this.SneakLeft();
			}
			if (GUI.Button(new Rect(0f, 875f, 120f, 20f), "SneakRight"))
			{
				this.SneakRight();
			}
			if (GUI.Button(new Rect(0f, 900f, 120f, 20f), "Wall Run Left"))
			{
				this.WallRunLeft();
			}
			if (GUI.Button(new Rect(0f, 925f, 120f, 20f), "Wall Run Right"))
			{
				this.WallRunRight();
			}
			if (GUI.Button(new Rect(0f, 950f, 120f, 20f), "Roll"))
			{
				this.Roll();
			}
			GUI.EndScrollView();
		}
		else if (this.idleFightbool)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 110f), this.scrollPosition, new Rect(0f, 0f, 150f, 175f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Back to Idle Ready"))
			{
				this.IdleReady();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "Front Kick"))
			{
				this.FrontKick();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Face Hit"))
			{
				this.FaceHit();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "L Hand Punch"))
			{
				this.LHandPunch();
			}
			if (GUI.Button(new Rect(0f, 100f, 150f, 20f), "R Hand Punch"))
			{
				this.RHandPunch();
			}
			if (GUI.Button(new Rect(0f, 125f, 150f, 20f), "360 Death"))
			{
				this.SpinDeath();
			}
			if (GUI.Button(new Rect(0f, 150f, 150f, 20f), "RoundHouse"))
			{
				this.RoundHouse();
			}
			GUI.EndScrollView();
		}
		else if (this.weaponStandbool)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 375f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Weapon Ready"))
			{
				this.WeaponReady();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "Weapon Instant"))
			{
				this.WeaponInstant();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Weapon Fire"))
			{
				this.WeaponFire();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "Weapon Ready Fire"))
			{
				this.WeaponReadyFire();
			}
			if (GUI.Button(new Rect(0f, 100f, 150f, 20f), "Weapon Reload"))
			{
				this.WeaponReload();
			}
			if (GUI.Button(new Rect(0f, 125f, 150f, 20f), "Shotgun Fire"))
			{
				this.ShotgunFire();
			}
			if (GUI.Button(new Rect(0f, 150f, 150f, 20f), "Shotgun Ready Fire"))
			{
				this.ShotgunReadyFire();
			}
			if (GUI.Button(new Rect(0f, 175f, 175f, 20f), "Shotgun Reload Chamber"))
			{
				this.ShotgunReloadChamber();
			}
			if (GUI.Button(new Rect(0f, 200f, 175f, 20f), "Shotgun Reload Magazine"))
			{
				this.ShotgunReloadMagazine();
			}
			if (GUI.Button(new Rect(0f, 225f, 150f, 20f), "Nade Throw"))
			{
				this.NadeThrow();
			}
			if (GUI.Button(new Rect(0f, 250f, 150f, 20f), "Weapon Run"))
			{
				this.WeaponRun();
			}
			if (GUI.Button(new Rect(0f, 275f, 150f, 20f), "Weapon Strafe Run Left"))
			{
				this.WeaponStrafeRunLeft();
			}
			if (GUI.Button(new Rect(0f, 300f, 150f, 20f), "Weapon Strafe Run Right"))
			{
				this.WeaponStrafeRunRight();
			}
			if (GUI.Button(new Rect(0f, 325f, 150f, 20f), "Weapon Run Backward"))
			{
				this.WeaponRunBackward();
			}
			if (GUI.Button(new Rect(0f, 350f, 150f, 20f), "Weapon Stab"))
			{
				this.WeaponStab();
			}
			GUI.EndScrollView();
		}
		else if (this.pistolReadybool)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 100f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Pistol Instant"))
			{
				this.PistolInstant();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "Pistol Fire"))
			{
				this.PistolFire();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Pistol Reload"))
			{
				this.PistolReload();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "Pistol Quick Stab"))
			{
				this.PistolLeftHandStab();
			}
			GUI.EndScrollView();
		}
		else if (this.oneHandSwordIdle)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 220f, 285f), this.scrollPosition, new Rect(0f, 0f, 200f, 525f));
			if (GUI.Button(new Rect(0f, 0f, 200f, 20f), "1 Hand Sword Ready"))
			{
				this.OneHandSwordReady();
			}
			if (GUI.Button(new Rect(0f, 25f, 200f, 20f), "1 Hand Sword Swing"))
			{
				this.OneHandSwordSwing();
			}
			if (GUI.Button(new Rect(0f, 50f, 200f, 20f), "1 Hand Sword Back Swing"))
			{
				this.OneHandSwordBackSwing();
			}
			if (GUI.Button(new Rect(0f, 75f, 200f, 20f), "1 Hand Sword Jab"))
			{
				this.OneHandSwordJab();
			}
			if (GUI.Button(new Rect(0f, 100f, 200f, 20f), "1 Hand Sword Block"))
			{
				this.OneHandSwordBlock();
			}
			if (GUI.Button(new Rect(0f, 125f, 200f, 20f), "1 Hand Sword Shield Bash"))
			{
				this.OneHandSwordShieldBash();
			}
			if (GUI.Button(new Rect(0f, 150f, 200f, 20f), "1 Hand Sword Charge Up"))
			{
				this.OneHandSwordChargeUp();
			}
			if (GUI.Button(new Rect(0f, 175f, 200f, 20f), "1 H Sword Charge Heavy Bash"))
			{
				this.OneHandSwordChargeHeavyBash();
			}
			if (GUI.Button(new Rect(0f, 200f, 200f, 20f), "1 Hand Sword Charge Swipe"))
			{
				this.OneHandSwordChargeSwipe();
			}
			if (GUI.Button(new Rect(0f, 225f, 200f, 20f), "1 Hand Sword Run"))
			{
				this.OneHandSwordRun();
			}
			if (GUI.Button(new Rect(0f, 250f, 200f, 20f), "1 Hand Sword Strafe Left"))
			{
				this.OneHandSwordStrafeLeft();
			}
			if (GUI.Button(new Rect(0f, 275f, 200f, 20f), "1 Hand Sword Strafe Right"))
			{
				this.OneHandSwordStrafeRight();
			}
			if (GUI.Button(new Rect(0f, 300f, 200f, 20f), "1 Hand Sword Roll Attack"))
			{
				this.OneHandSwordRollAttack();
			}
			if (GUI.Button(new Rect(0f, 325f, 200f, 20f), "1 Hand Heavy Swing"))
			{
				this.OneHandHeavySwing();
			}
			if (GUI.Button(new Rect(0f, 350f, 200f, 20f), "1 Hand Heavy Swing 2"))
			{
				this.OneHandHeavySwing2();
			}
			if (GUI.Button(new Rect(0f, 375f, 200f, 20f), "1 Hand Heavy Overhead"))
			{
				this.OneHandHeavyOverhead();
			}
			if (GUI.Button(new Rect(0f, 400f, 200f, 20f), "1 Hand Small Weapon Combo"))
			{
				this.OneHandSmallWeaponCombo();
			}
			if (GUI.Button(new Rect(0f, 425f, 200f, 20f), "1 Hand Sword Jab Combo"))
			{
				this.OneHandSwordJabCombo();
			}
			if (GUI.Button(new Rect(0f, 450f, 200f, 20f), "1 Hand Sword Jab Foot Push"))
			{
				this.OneHandSwordJabFootPush();
			}
			if (GUI.Button(new Rect(0f, 475f, 200f, 20f), "1 Hand Sword Jab ready strafe left"))
			{
				this.OneHSwordStrafeLeft();
			}
			if (GUI.Button(new Rect(0f, 500f, 200f, 20f), "1 Hand Sword Jab ready strafe right"))
			{
				this.OneHSwordStrafeRight();
			}
			GUI.EndScrollView();
		}
		else if (this.bowIdle)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 100f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Bow Idle"))
			{
				this.BowIdle();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "Bow Ready"))
			{
				this.BowReady();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Bow Instant"))
			{
				this.BowInstant();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "Bow Fire"))
			{
				this.BowFire();
			}
			if (GUI.Button(new Rect(0f, 100f, 150f, 20f), "Bow Ready2"))
			{
				this.BowReady2();
			}
			if (GUI.Button(new Rect(0f, 125f, 150f, 20f), "Bow Instant2"))
			{
				this.BowInstant2();
			}
			if (GUI.Button(new Rect(0f, 150f, 150f, 20f), "Bow Fire2"))
			{
				this.BowFire2();
			}
			GUI.EndScrollView();
		}
		else if (this.motorbikeIdle)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 650f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Airwalk"))
			{
				this.MotorbikeAirWalk();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "Backward Sitting"))
			{
				this.MotorbikeBackwardSitting();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Backward Sitting Cheer"))
			{
				this.MotorbikeBackwardSittingCheer();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "Backward Stand"))
			{
				this.MotorbikeBackwardStand();
			}
			if (GUI.Button(new Rect(0f, 100f, 150f, 20f), "Handlebar Sit"))
			{
				this.MotorbikeHandlebarSit();
			}
			if (GUI.Button(new Rect(0f, 125f, 150f, 20f), "Hand stand"))
			{
				this.MotorbikeHandstand();
			}
			if (GUI.Button(new Rect(0f, 150f, 150f, 20f), "Head stand"))
			{
				this.MotorbikeHeadstand();
			}
			if (GUI.Button(new Rect(0f, 175f, 150f, 20f), "Heart Attack"))
			{
				this.MotorbikeHeartAttack();
			}
			if (GUI.Button(new Rect(0f, 200f, 150f, 20f), "Look Back"))
			{
				this.MotorbikeLookBack();
			}
			if (GUI.Button(new Rect(0f, 225f, 150f, 20f), "Seat Stand"))
			{
				this.MotorbikeSeatStand();
			}
			if (GUI.Button(new Rect(0f, 250f, 150f, 20f), "Seat Stand Wheely"))
			{
				this.MotorbikeSeatStandWheely();
			}
			if (GUI.Button(new Rect(0f, 275f, 150f, 20f), "Wheely"))
			{
				this.MotorbikeWheely();
			}
			if (GUI.Button(new Rect(0f, 300f, 150f, 20f), "Wheely No Hands"))
			{
				this.MotorbikeWheelyNoHands();
			}
			if (GUI.Button(new Rect(0f, 325f, 150f, 20f), "Lasso"))
			{
				this.MotorbikeLasso();
			}
			if (GUI.Button(new Rect(0f, 350f, 150f, 20f), "Lasso Forward"))
			{
				this.MotorbikeLassoFwd();
			}
			if (GUI.Button(new Rect(0f, 375f, 150f, 20f), "Lasso Back"))
			{
				this.MotorbikeLassoBack();
			}
			if (GUI.Button(new Rect(0f, 400f, 150f, 20f), "Lasso Left"))
			{
				this.MotorbikeLassoLeft();
			}
			if (GUI.Button(new Rect(0f, 425f, 150f, 20f), "Lasso Right"))
			{
				this.MotorbikeLassoRight();
			}
			if (GUI.Button(new Rect(0f, 450f, 150f, 20f), "Shoot Back"))
			{
				this.MotorbikeShootBack();
			}
			if (GUI.Button(new Rect(0f, 475f, 150f, 20f), "Shoot Forward"))
			{
				this.MotorbikeShootFwd();
			}
			if (GUI.Button(new Rect(0f, 500f, 150f, 20f), "Shoot Left"))
			{
				this.MotorbikeShootLeft();
			}
			if (GUI.Button(new Rect(0f, 525f, 150f, 20f), "Shoot Right"))
			{
				this.MotorbikeShootRight();
			}
			if (GUI.Button(new Rect(0f, 550f, 150f, 20f), "Turn Left"))
			{
				this.MotorbikeTurnLeft();
			}
			if (GUI.Button(new Rect(0f, 575f, 150f, 20f), "Turn Right"))
			{
				this.MotorbikeTurnRight();
			}
			if (GUI.Button(new Rect(0f, 600f, 150f, 20f), "Special Flip"))
			{
				this.MotorbikeSpecialFlip();
			}
			if (GUI.Button(new Rect(0f, 625f, 150f, 20f), "Superman"))
			{
				this.MotorbikeSuperman();
			}
			GUI.EndScrollView();
		}
		else if (this.rollerBlade)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 275f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Roller Blade Roll"))
			{
				this.RollerBladeRoll();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "Roller Blade Stop"))
			{
				this.RollerBladeStop();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Roller Blade Jump"))
			{
				this.RollerBladeJump();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "Roller Crossover Right"))
			{
				this.RollerBladeCrossoverRight();
			}
			if (GUI.Button(new Rect(0f, 100f, 150f, 20f), "Roller Crossover Left"))
			{
				this.RollerBladeCrossoverLeft();
			}
			if (GUI.Button(new Rect(0f, 125f, 150f, 20f), "Roller Blade Back Flip"))
			{
				this.RollerBladeBackFlip();
			}
			if (GUI.Button(new Rect(0f, 150f, 150f, 20f), "Roller Blade Front Flip"))
			{
				this.RollerBladeFrontFlip();
			}
			if (GUI.Button(new Rect(0f, 175f, 150f, 20f), "Roller Blade Skate Fwd"))
			{
				this.RollerBladeSkateFwd();
			}
			if (GUI.Button(new Rect(0f, 200f, 150f, 20f), "Roller Blade Turn Left"))
			{
				this.RollerBladeTurnLeft();
			}
			if (GUI.Button(new Rect(0f, 225f, 150f, 20f), "Roller Blade Turn Right"))
			{
				this.RollerBladeTurnRight();
			}
			if (GUI.Button(new Rect(0f, 250f, 150f, 20f), "Roller Blade Grind Royale"))
			{
				this.RollerBladeGrindRoyale();
			}
			GUI.EndScrollView();
		}
		else if (this.skateboard)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 50f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Skateboard Idle"))
			{
				this.SkateboardIdle();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "SkateboardKickPush"))
			{
				this.SkateboardKickPush();
			}
			GUI.EndScrollView();
		}
		else if (this.climbing)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 100f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Climbing Idle"))
			{
				this.ClimbIdle();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "Climb Up"))
			{
				this.ClimbUp();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Climb Left"))
			{
				this.ClimbLeft();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "Climb Right"))
			{
				this.ClimbRight();
			}
			GUI.EndScrollView();
		}
		else if (this.office)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 300f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Sitting Idle"))
			{
				this.OfficeSitting();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "Sitting Leg Cross"))
			{
				this.OfficeSittingLegCross();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Sitting 45 Degress leg"))
			{
				this.OfficeSitting45DegLeg();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "Sitting 1 Leg Straight"))
			{
				this.OfficeSitting1LegStraight();
			}
			if (GUI.Button(new Rect(0f, 100f, 150f, 20f), "Sitting Eyes Rub"))
			{
				this.OfficeSittingEyesRub();
			}
			if (GUI.Button(new Rect(0f, 125f, 150f, 20f), "Sitting Hand Rest Finger Tap"))
			{
				this.OfficeSittingHandRestFingerTap();
			}
			if (GUI.Button(new Rect(0f, 150f, 150f, 20f), "Sitting Mouse Movement"))
			{
				this.OfficeSittingMouseMovement();
			}
			if (GUI.Button(new Rect(0f, 175f, 150f, 20f), "Sitting Reading"))
			{
				this.OfficeSittingReading();
			}
			if (GUI.Button(new Rect(0f, 200f, 150f, 20f), "Sitting Reading Lean Back"))
			{
				this.OfficeSittingReadingLeanBack();
			}
			if (GUI.Button(new Rect(0f, 225f, 150f, 20f), "Sitting Reading Page Flip"))
			{
				this.OfficeSittingReadingPageFlip();
			}
			if (GUI.Button(new Rect(0f, 250f, 150f, 20f), "Sitting Reading Coffee Sip"))
			{
				this.OfficeSittingReadingCoffeeSip();
			}
			if (GUI.Button(new Rect(0f, 275f, 120f, 20f), "Sewing"))
			{
				this.Sewing();
			}
			GUI.EndScrollView();
		}
		else if (this.swim)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 275f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Swim Idle"))
			{
				this.Swim();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "Swim Freestyle"))
			{
				this.SwimFreestyle();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Swim Dog Paddle"))
			{
				this.SwimDogPaddle();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "Scuba Swim"))
			{
				this.ScubaSwim();
			}
			if (GUI.Button(new Rect(0f, 100f, 150f, 20f), "Scuba OK"))
			{
				this.ScubaOK();
			}
			GUI.EndScrollView();
		}
		else if (this.wand)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 275f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Wand Stand"))
			{
				this.WandStand();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "Wand Attack"))
			{
				this.WandAttack();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Wand Attack 2"))
			{
				this.WandAttack2();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "Staff Stand"))
			{
				this.StaffStand();
			}
			if (GUI.Button(new Rect(0f, 100f, 150f, 20f), "Staff Attack"))
			{
				this.StaffAttack();
			}
			if (GUI.Button(new Rect(0f, 125f, 150f, 20f), "Staff Heal"))
			{
				this.StaffHeal();
			}
			if (GUI.Button(new Rect(0f, 150f, 150f, 20f), "Staff Power Up"))
			{
				this.StaffPowerUp();
			}
			GUI.EndScrollView();
		}
		else if (this.cards)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 125f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Dealer Idle"))
			{
				this.DealerIdle();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "Dealer Shuffle"))
			{
				this.DealerShuffle();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Dealer Fan"))
			{
				this.DealerFan();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "Card Player Idle"))
			{
				this.CardPlayerIdle();
			}
			if (GUI.Button(new Rect(0f, 100f, 150f, 20f), "Card Player Look"))
			{
				this.CardPlayerLook();
			}
			GUI.EndScrollView();
		}
		else if (this.breakdance)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 125f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Six Step"))
			{
				this.SixStep();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "2000"))
			{
				this.TwoThousand();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Deadman Float"))
			{
				this.DeadmanFloat();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "Flares"))
			{
				this.Flares();
			}
			if (GUI.Button(new Rect(0f, 100f, 150f, 20f), "Criticals"))
			{
				this.Criticals();
			}
			if (GUI.Button(new Rect(0f, 125f, 150f, 20f), "Windmill"))
			{
				this.Windmill();
			}
			GUI.EndScrollView();
		}
		else if (this.katana)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 125f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Katana Ninja Draw"))
			{
				this.KatanaNinjaDraw();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "Katana Ready"))
			{
				this.KatanaReady();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Katana Ready High"))
			{
				this.KatanaReadyHigh();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "Katana Ready Low"))
			{
				this.KatanaReadyLow();
			}
			if (GUI.Button(new Rect(0f, 100f, 150f, 20f), "Katana Vertical Swing"))
			{
				this.KatanaVerticalSwing();
			}
			if (GUI.Button(new Rect(0f, 125f, 150f, 20f), "Katana 45Deg Swing"))
			{
				this.Katana45DegSwing();
			}
			if (GUI.Button(new Rect(0f, 150f, 150f, 20f), "Katana Horizontal Swing"))
			{
				this.KatanaHorizontalSwing();
			}
			if (GUI.Button(new Rect(0f, 175f, 150f, 20f), "Katana Upper Block"))
			{
				this.KatanaUpperBlock();
			}
			GUI.EndScrollView();
		}
		else if (this.soccer)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 400f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Keeper Ready"))
			{
				this.SoccerKeeperReady();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "Keeper Strafe Right"))
			{
				this.SoccerKeeperStrafeRight();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Keeper Strafe Left"))
			{
				this.SoccerKeeperStrafeLeft();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "Keeper Jump"))
			{
				this.SoccerKeeperJump();
			}
			if (GUI.Button(new Rect(0f, 100f, 150f, 20f), "Keeper Strafe Dive Far Left"))
			{
				this.SoccerKeeperStrafeDiveFarLeft();
			}
			if (GUI.Button(new Rect(0f, 125f, 150f, 20f), "Keeper Strafe Dive Far Right"))
			{
				this.SoccerKeeperStrafeDiveFarRight();
			}
			if (GUI.Button(new Rect(0f, 150f, 150f, 20f), "Keeper Strafe Dive Close Left"))
			{
				this.SoccerKeeperStrafeDiveCloseLeft();
			}
			if (GUI.Button(new Rect(0f, 175f, 150f, 20f), "Keeper Strafe Dive Close Right"))
			{
				this.SoccerKeeperStrafeDiveCloseRight();
			}
			if (GUI.Button(new Rect(0f, 200f, 150f, 20f), "Soccer Throw"))
			{
				this.SoccerThrow();
			}
			if (GUI.Button(new Rect(0f, 225f, 150f, 20f), "Soccer Tackle"))
			{
				this.SoccerTackle();
			}
			if (GUI.Button(new Rect(0f, 250f, 150f, 20f), "Soccer Walk"))
			{
				this.SoccerWalk();
			}
			if (GUI.Button(new Rect(0f, 275f, 150f, 20f), "Soccer Start Kick"))
			{
				this.SoccerStartKick();
			}
			if (GUI.Button(new Rect(0f, 300f, 150f, 20f), "Soccer Sprint"))
			{
				this.SoccerSprint();
			}
			if (GUI.Button(new Rect(0f, 325f, 150f, 20f), "Soccer Run"))
			{
				this.SoccerRun();
			}
			if (GUI.Button(new Rect(0f, 350f, 150f, 20f), "Soccer Pass Heavy"))
			{
				this.SoccerPassHeavy();
			}
			if (GUI.Button(new Rect(0f, 375f, 150f, 20f), "Soccer Pass Light"))
			{
				this.SoccerPassLight();
			}
			GUI.EndScrollView();
		}
		else if (this.giant)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 275f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Giant 2 Hand Slam Idle"))
			{
				this.Giant2HandSlamIdle();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "Giant 2 Hand Slam Swing"))
			{
				this.Giant2HandSlamSwing();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Giant 3 Hit Combo"))
			{
				this.Giant3HitCombo();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "Giant 3 Hit Combo 2"))
			{
				this.Giant3HitCombo2();
			}
			if (GUI.Button(new Rect(0f, 100f, 150f, 20f), "GiantGrabIdle"))
			{
				this.GiantGrabIdle();
			}
			if (GUI.Button(new Rect(0f, 125f, 150f, 20f), "GiantGrabIdle2"))
			{
				this.GiantGrabIdle2();
			}
			if (GUI.Button(new Rect(0f, 150f, 150f, 20f), "Giant Grab Throw"))
			{
				this.GiantGrabThrow();
			}
			if (GUI.Button(new Rect(0f, 175f, 150f, 20f), "Giant Grab Throw 2"))
			{
				this.GiantGrabThrow2();
			}
			if (GUI.Button(new Rect(0f, 200f, 150f, 20f), "Giant Eat"))
			{
				this.GiantEat();
			}
			if (GUI.Button(new Rect(0f, 225f, 150f, 20f), "Giant 2 Hand Grab/Throw"))
			{
				this.Giant2HandGrab();
			}
			GUI.EndScrollView();
		}
		else if (this.zombie)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 125f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "Zombie Idle"))
			{
				this.Zombie();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "Zombie Idle 2"))
			{
				this.ZombieIdle2();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "Zombie Walk"))
			{
				this.ZombieWalk();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "Zombie Crawl"))
			{
				this.ZombieCrawl();
			}
			GUI.EndScrollView();
		}
		else if (this.iceHockey)
		{
			this.scrollPosition = GUI.BeginScrollView(new Rect(150f, 10f, 180f, 285f), this.scrollPosition, new Rect(0f, 0f, 150f, 250f));
			if (GUI.Button(new Rect(0f, 0f, 150f, 20f), "IceHockey Idle"))
			{
				this.IceHockeyIdle();
			}
			if (GUI.Button(new Rect(0f, 25f, 150f, 20f), "IceHockey Deke Middle"))
			{
				this.IceHockeyDekeMiddle();
			}
			if (GUI.Button(new Rect(0f, 50f, 150f, 20f), "IceHockey Goalie Ready"))
			{
				this.IceHockeyGoalieReady();
			}
			if (GUI.Button(new Rect(0f, 75f, 150f, 20f), "IceHockey Pass Left"))
			{
				this.IceHockeyPassLeft();
			}
			if (GUI.Button(new Rect(0f, 100f, 150f, 20f), "IceHockey Pass Right"))
			{
				this.IceHockeyPassRight();
			}
			if (GUI.Button(new Rect(0f, 125f, 150f, 20f), "IceHockey Shot Left"))
			{
				this.IceHockeyShotLeft();
			}
			if (GUI.Button(new Rect(0f, 150f, 150f, 20f), "IceHockey Shot Right"))
			{
				this.IceHockeyShotRight();
			}
			if (GUI.Button(new Rect(0f, 175f, 150f, 20f), "IceHockey Goalie Save 2"))
			{
				this.IceHockeyGoalieSave1();
			}
			if (GUI.Button(new Rect(0f, 200f, 150f, 20f), "IceHockey Goalie Save 2"))
			{
				this.IceHockeyGoalieSave2();
			}
			GUI.EndScrollView();
		}
	}

	private void IceHockeyGoalieSave2()
	{
		this.IceHockeyGoalieReady();
		this.animator.SetTrigger("IceHockeyGoalieSave2");
		this.animator2.SetTrigger("IceHockeyGoalieSave2");
		this.animator3.SetTrigger("IceHockeyGoalieSave2");
	}

	private void IceHockeyGoalieSave1()
	{
		this.IceHockeyGoalieReady();
		this.animator.SetTrigger("IceHockeyGoalieSave1");
		this.animator2.SetTrigger("IceHockeyGoalieSave1");
		this.animator3.SetTrigger("IceHockeyGoalieSave1");
	}

	private void IceHockeyShotRight()
	{
		this.IceHockeyDekeMiddle();
		this.animator.SetTrigger("IceHockeyShotRight");
		this.animator2.SetTrigger("IceHockeyShotRight");
		this.animator3.SetTrigger("IceHockeyShotRight");
	}

	private void IceHockeyShotLeft()
	{
		this.IceHockeyDekeMiddle();
		this.animator.SetTrigger("IceHockeyShotLeft");
		this.animator2.SetTrigger("IceHockeyShotLeft");
		this.animator3.SetTrigger("IceHockeyShotLeft");
	}

	private void IceHockeyPassRight()
	{
		this.IceHockeyDekeMiddle();
		this.animator.SetTrigger("IceHockeyPassRight");
		this.animator2.SetTrigger("IceHockeyPassRight");
		this.animator3.SetTrigger("IceHockeyPassRight");
	}

	private void IceHockeyPassLeft()
	{
		this.IceHockeyDekeMiddle();
		this.animator.SetTrigger("IceHockeyPassLeft");
		this.animator2.SetTrigger("IceHockeyPassLeft");
		this.animator3.SetTrigger("IceHockeyPassLeft");
	}

	private void IceHockeyGoalieReady()
	{
		this.IceHockeyIdle();
		this.animator.SetBool("IceHockeyGoalieReady", true);
		this.animator2.SetBool("IceHockeyGoalieReady", true);
		this.animator3.SetBool("IceHockeyGoalieReady", true);
	}

	private void IceHockeyDekeMiddle()
	{
		this.IceHockeyIdle();
		this.animator.SetBool("IceHockeyDekeMiddle", true);
		this.animator2.SetBool("IceHockeyDekeMiddle", true);
		this.animator3.SetBool("IceHockeyDekeMiddle", true);
	}

	private void IceHockeyIdle()
	{
		this.Falses();
		this.iceHockey = true;
		this.animator.SetBool("IdleStand", true);
		this.animator2.SetBool("IdleStand", true);
		this.animator3.SetBool("IdleStand", true);
		this.animator.SetBool("IceHockeyIdle", true);
		this.animator2.SetBool("IceHockeyIdle", true);
		this.animator3.SetBool("IceHockeyIdle", true);
	}

	private void Smoking2()
	{
		this.IdleStand();
		this.animator.SetTrigger("Smoking2");
		this.animator2.SetTrigger("Smoking2");
		this.animator3.SetTrigger("Smoking2");
	}

	private void Smoking1()
	{
		this.IdleStand();
		this.animator.SetTrigger("Smoking1");
		this.animator2.SetTrigger("Smoking1");
		this.animator3.SetTrigger("Smoking1");
	}

	private void OneHSwordStrafeLeft()
	{
		this.OneHandSwordReady();
		this.animator.SetBool("1HandSwordStrafeLeft", true);
		this.animator2.SetBool("1HandSwordStrafeLeft", true);
		this.animator3.SetBool("1HandSwordStrafeLeft", true);
	}

	private void OneHSwordStrafeRight()
	{
		this.OneHandSwordReady();
		this.animator.SetBool("1HandSwordStrafeRight", true);
		this.animator2.SetBool("1HandSwordStrafeRight", true);
		this.animator3.SetBool("1HandSwordStrafeRight", true);
	}

	private void WeaponStab()
	{
		this.WeaponReady();
		this.animator.SetTrigger("WeaponStab");
		this.animator2.SetTrigger("WeaponStab");
		this.animator3.SetTrigger("WeaponStab");
	}

	private void Giant2HandGrab()
	{
		this.Giant();
		this.animator.SetTrigger("Giant2HandGrab");
		this.animator2.SetTrigger("Giant2HandGrab");
		this.animator3.SetTrigger("Giant2HandGrab");
	}

	private void ZombieCrawl()
	{
		this.ZombieWalk();
		this.animator.SetBool("ZombieCrawl", true);
		this.animator2.SetBool("ZombieCrawl", true);
		this.animator3.SetBool("ZombieCrawl", true);
	}

	private void ZombieWalk()
	{
		this.Zombie();
		this.animator.SetBool("ZombieWalk", true);
		this.animator2.SetBool("ZombieWalk", true);
		this.animator3.SetBool("ZombieWalk", true);
	}

	private void ZombieIdle2()
	{
		this.Zombie();
		this.animator.SetTrigger("ZombieIdle2");
		this.animator2.SetTrigger("ZombieIdle2");
		this.animator3.SetTrigger("ZombieIdle2");
	}

	private void Zombie()
	{
		this.Falses();
		this.zombie = true;
		this.animator.SetBool("IdleStand", true);
		this.animator2.SetBool("IdleStand", true);
		this.animator3.SetBool("IdleStand", true);
		this.animator.SetBool("ZombieIdle", true);
		this.animator2.SetBool("ZombieIdle", true);
		this.animator3.SetBool("ZombieIdle", true);
	}

	private void BlackSmithForge()
	{
		this.IdleStand();
		this.animator.SetTrigger("BlackSmithForge");
		this.animator2.SetTrigger("BlackSmithForge");
		this.animator3.SetTrigger("BlackSmithForge");
	}

	private void BlackSmithHammer()
	{
		this.IdleStand();
		this.animator.SetBool("BlackSmithHammer", true);
		this.animator2.SetBool("BlackSmithHammer", true);
		this.animator3.SetBool("BlackSmithHammer", true);
	}

	private void WoodSaw()
	{
		this.IdleStand();
		this.animator.SetBool("WoodSaw", true);
		this.animator2.SetBool("WoodSaw", true);
		this.animator3.SetBool("WoodSaw", true);
	}

	private void GiantEat()
	{
		this.GiantGrabIdle();
		this.animator.SetTrigger("GiantEat");
		this.animator2.SetTrigger("GiantEat");
		this.animator3.SetTrigger("GiantEat");
	}

	private void GiantGrabThrow2()
	{
		this.GiantGrabIdle2();
		this.animator.SetTrigger("GiantGrabThrow2");
		this.animator2.SetTrigger("GiantGrabThrow2");
		this.animator3.SetTrigger("GiantGrabThrow2");
	}

	private void GiantGrabThrow()
	{
		this.GiantGrabIdle2();
		this.animator.SetTrigger("GiantGrabThrow");
		this.animator2.SetTrigger("GiantGrabThrow");
		this.animator3.SetTrigger("GiantGrabThrow");
	}

	private void GiantGrabIdle()
	{
		this.Giant();
		this.animator.SetBool("GiantGrabIdle", true);
		this.animator2.SetBool("GiantGrabIdle", true);
		this.animator3.SetBool("GiantGrabIdle", true);
	}

	private void GiantGrabIdle2()
	{
		this.Giant();
		this.animator.SetBool("GiantGrabIdle2", true);
		this.animator2.SetBool("GiantGrabIdle2", true);
		this.animator3.SetBool("GiantGrabIdle2", true);
	}

	private void Giant3HitCombo2()
	{
		this.Giant();
		this.animator.SetTrigger("Giant3HitCombo2");
		this.animator2.SetTrigger("Giant3HitCombo2");
		this.animator3.SetTrigger("Giant3HitCombo2");
	}

	private void Giant3HitCombo()
	{
		this.Giant();
		this.animator.SetTrigger("Giant3HitCombo");
		this.animator2.SetTrigger("Giant3HitCombo");
		this.animator3.SetTrigger("Giant3HitCombo");
	}

	private void Giant2HandSlamSwing()
	{
		this.Giant2HandSlamIdle();
		this.animator.SetTrigger("Giant2HandSlamSwing");
		this.animator2.SetTrigger("Giant2HandSlamSwing");
		this.animator3.SetTrigger("Giant2HandSlamSwing");
	}

	private void Giant2HandSlamIdle()
	{
		this.Giant();
		this.animator.SetBool("Giant2HandSlamIdle", true);
		this.animator2.SetBool("Giant2HandSlamIdle", true);
		this.animator3.SetBool("Giant2HandSlamIdle", true);
	}

	private void Giant()
	{
		this.Falses();
		this.giant = true;
		this.animator.SetBool("IdleStand", true);
		this.animator2.SetBool("IdleStand", true);
		this.animator3.SetBool("IdleStand", true);
	}

	private void SuicideHeadShot()
	{
		this.IdleStand();
		this.animator.SetTrigger("SuicideHeadShot");
		this.animator2.SetTrigger("SuicideHeadShot");
		this.animator3.SetTrigger("SuicideHeadShot");
	}

	private void SexyDance()
	{
		this.IdleStand();
		this.animator.SetTrigger("SexyDance");
		this.animator2.SetTrigger("SexyDance");
		this.animator3.SetTrigger("SexyDance");
	}

	private void SexyDance2()
	{
		this.IdleStand();
		this.animator.SetTrigger("SexyDance2");
		this.animator2.SetTrigger("SexyDance2");
		this.animator3.SetTrigger("SexyDance2");
	}

	private void SexyDance3()
	{
		this.IdleStand();
		this.animator.SetTrigger("SexyDance3");
		this.animator2.SetTrigger("SexyDance3");
		this.animator3.SetTrigger("SexyDance3");
	}

	private void IceHockeySlapShot()
	{
		this.IdleStand();
		this.animator.SetTrigger("IceHockeySlapShot");
		this.animator2.SetTrigger("IceHockeySlapShot");
		this.animator3.SetTrigger("IceHockeySlapShot");
	}

	private void WallSit()
	{
		this.IdleStand();
		this.animator.SetBool("WallSit", true);
		this.animator2.SetBool("WallSit", true);
		this.animator3.SetBool("WallSit", true);
	}

	private void Whistle()
	{
		this.IdleStand();
		this.animator.SetTrigger("Whistle");
		this.animator2.SetTrigger("Whistle");
		this.animator3.SetTrigger("Whistle");
	}

	private void OneHandHeavySwing()
	{
		this.OneHandSwordReady();
		this.animator.SetTrigger("1HandHeavySwing");
		this.animator2.SetTrigger("1HandHeavySwing");
		this.animator3.SetTrigger("1HandHeavySwing");
	}

	private void OneHandHeavySwing2()
	{
		this.OneHandSwordReady();
		this.animator.SetTrigger("1HandHeavySwing2");
		this.animator2.SetTrigger("1HandHeavySwing2");
		this.animator3.SetTrigger("1HandHeavySwing2");
	}

	private void OneHandHeavyOverhead()
	{
		this.OneHandSwordReady();
		this.animator.SetTrigger("1HandHeavyOverhead");
		this.animator2.SetTrigger("1HandHeavyOverhead");
		this.animator3.SetTrigger("1HandHeavyOverhead");
	}

	private void OneHandSmallWeaponCombo()
	{
		this.OneHandSwordReady();
		this.animator.SetTrigger("1HandSmallWeaponCombo");
		this.animator2.SetTrigger("1HandSmallWeaponCombo");
		this.animator3.SetTrigger("1HandSmallWeaponCombo");
	}

	private void OneHandSwordJabCombo()
	{
		this.OneHandSwordReady();
		this.animator.SetTrigger("1HandSwordJabCombo");
		this.animator2.SetTrigger("1HandSwordJabCombo");
		this.animator3.SetTrigger("1HandSwordJabCombo");
	}

	private void OneHandSwordJabFootPush()
	{
		this.OneHandSwordReady();
		this.animator.SetTrigger("1HandSwordJabFootPush");
		this.animator2.SetTrigger("1HandSwordJabFootPush");
		this.animator3.SetTrigger("1HandSwordJabFootPush");
	}

	private void Loser()
	{
		this.IdleStand();
		this.animator.SetTrigger("Loser");
		this.animator2.SetTrigger("Loser");
		this.animator3.SetTrigger("Loser");
	}

	private void Handstand()
	{
		this.IdleStand();
		this.animator.SetTrigger("Handstand");
		this.animator2.SetTrigger("Handstand");
		this.animator3.SetTrigger("Handstand");
	}

	private void ArmFlex5()
	{
		this.IdleStand();
		this.animator.SetTrigger("ArmFlex5");
		this.animator2.SetTrigger("ArmFlex5");
		this.animator3.SetTrigger("ArmFlex5");
	}

	private void ArmFlex6()
	{
		this.IdleStand();
		this.animator.SetTrigger("ArmFlex6");
		this.animator2.SetTrigger("ArmFlex6");
		this.animator3.SetTrigger("ArmFlex6");
	}

	private void BackPackGrab()
	{
		this.IdleStand();
		this.animator.SetTrigger("BackPackGrab");
		this.animator2.SetTrigger("BackPackGrab");
		this.animator3.SetTrigger("BackPackGrab");
	}

	private void Roll()
	{
		this.IdleRun();
		this.animator.SetTrigger("Roll");
		this.animator2.SetTrigger("Roll");
		this.animator3.SetTrigger("Roll");
	}

	private void WallRunRight()
	{
		this.IdleRun();
		this.animator.SetBool("WallRunRight", true);
		this.animator2.SetBool("WallRunRight", true);
		this.animator3.SetBool("WallRunRight", true);
	}

	private void WallRunLeft()
	{
		this.IdleRun();
		this.animator.SetBool("WallRunLeft", true);
		this.animator2.SetBool("WallRunLeft", true);
		this.animator3.SetBool("WallRunLeft", true);
	}

	private void ScubaOK()
	{
		this.animator.SetTrigger("ScubaOK");
		this.animator2.SetTrigger("ScubaOK");
		this.animator3.SetTrigger("ScubaOK");
	}

	private void ScubaSwim()
	{
		this.Swim();
		this.animator.SetBool("ScubaSwim", true);
		this.animator2.SetBool("ScubaSwim", true);
		this.animator3.SetBool("ScubaSwim", true);
	}

	private void RoundHouse()
	{
		this.IdleFight();
		this.animator.SetTrigger("RoundHouse");
		this.animator2.SetTrigger("RoundHouse");
		this.animator3.SetTrigger("RoundHouse");
	}

	private void IdleEat()
	{
		this.IdleStand();
		this.animator.SetTrigger("IdleEat");
		this.animator2.SetTrigger("IdleEat");
		this.animator3.SetTrigger("IdleEat");
	}

	private void IdleDrink()
	{
		this.IdleStand();
		this.animator.SetTrigger("IdleDrink");
		this.animator2.SetTrigger("IdleDrink");
		this.animator3.SetTrigger("IdleDrink");
	}

	private void IdleBandage()
	{
		this.IdleStand();
		this.animator.SetTrigger("IdleBandage");
		this.animator2.SetTrigger("IdleBandage");
		this.animator3.SetTrigger("IdleBandage");
	}

	private void BackPackSearch()
	{
		this.BackPackOff();
		this.animator.SetTrigger("BackPackSearch");
		this.animator2.SetTrigger("BackPackSearch");
		this.animator3.SetTrigger("BackPackSearch");
	}

	private void BackPackOff()
	{
		this.IdleStand();
		this.animator.SetBool("BackPackOff", true);
		this.animator2.SetBool("BackPackOff", true);
		this.animator3.SetBool("BackPackOff", true);
	}

	private void SneakRight()
	{
		this.SneakIdle();
		this.animator.SetBool("SneakRight", true);
		this.animator2.SetBool("SneakRight", true);
		this.animator3.SetBool("SneakRight", true);
	}

	private void SneakLeft()
	{
		this.SneakIdle();
		this.animator.SetBool("SneakLeft", true);
		this.animator2.SetBool("SneakLeft", true);
		this.animator3.SetBool("SneakLeft", true);
	}

	private void SneakBackward()
	{
		this.SneakIdle();
		this.animator.SetBool("SneakBackward", true);
		this.animator2.SetBool("SneakBackward", true);
		this.animator3.SetBool("SneakBackward", true);
	}

	private void SneakForward()
	{
		this.SneakIdle();
		this.animator.SetBool("SneakForward", true);
		this.animator2.SetBool("SneakForward", true);
		this.animator3.SetBool("SneakForward", true);
	}

	private void SneakIdle()
	{
		this.IdleReady();
		this.animator.SetBool("SneakIdle", true);
		this.animator2.SetBool("SneakIdle", true);
		this.animator3.SetBool("SneakIdle", true);
	}

	private void SoccerPassHeavy()
	{
		this.SoccerRun();
		this.animator.SetTrigger("SoccerPassHeavy");
		this.animator2.SetTrigger("SoccerPassHeavy");
		this.animator3.SetTrigger("SoccerPassHeavy");
	}

	private void SoccerPassLight()
	{
		this.SoccerRun();
		this.animator.SetTrigger("SoccerPassLight");
		this.animator2.SetTrigger("SoccerPassLight");
		this.animator3.SetTrigger("SoccerPassLight");
	}

	private void SoccerRun()
	{
		this.Soccer();
		this.animator.SetBool("SoccerRun", true);
		this.animator2.SetBool("SoccerRun", true);
		this.animator3.SetBool("SoccerRun", true);
	}

	private void SoccerSprint()
	{
		this.Soccer();
		this.animator.SetBool("SoccerSprint", true);
		this.animator2.SetBool("SoccerSprint", true);
		this.animator3.SetBool("SoccerSprint", true);
	}

	private void SoccerStartKick()
	{
		this.Soccer();
		this.animator.SetTrigger("SoccerStartKick");
		this.animator2.SetTrigger("SoccerStartKick");
		this.animator3.SetTrigger("SoccerStartKick");
	}

	private void SoccerWalk()
	{
		this.Soccer();
		this.animator.SetBool("SoccerWalk", true);
		this.animator2.SetBool("SoccerWalk", true);
		this.animator3.SetBool("SoccerWalk", true);
	}

	private void SoccerTackle()
	{
		this.Soccer();
		this.animator.SetTrigger("SoccerTackle");
		this.animator2.SetTrigger("SoccerTackle");
		this.animator3.SetTrigger("SoccerTackle");
	}

	private void SoccerThrow()
	{
		this.Soccer();
		this.animator.SetTrigger("SoccerThrow");
		this.animator2.SetTrigger("SoccerThrow");
		this.animator3.SetTrigger("SoccerThrow");
	}

	private void Soccer()
	{
		this.Falses();
		this.soccer = true;
		this.animator.SetBool("IdleStand", true);
		this.animator2.SetBool("IdleStand", true);
		this.animator3.SetBool("IdleStand", true);
	}

	private void SoccerKeeperReady()
	{
		this.Soccer();
		this.animator.SetBool("SoccerKeeperReady", true);
		this.animator2.SetBool("SoccerKeeperReady", true);
		this.animator3.SetBool("SoccerKeeperReady", true);
	}

	private void SoccerKeeperStrafeRight()
	{
		this.SoccerKeeperReady();
		this.animator.SetTrigger("SoccerKeeperStrafeRight");
		this.animator2.SetTrigger("SoccerKeeperStrafeRight");
		this.animator3.SetTrigger("SoccerKeeperStrafeRight");
	}

	private void SoccerKeeperStrafeLeft()
	{
		this.SoccerKeeperReady();
		this.animator.SetTrigger("SoccerKeeperStrafeLeft");
		this.animator2.SetTrigger("SoccerKeeperStrafeLeft");
		this.animator3.SetTrigger("SoccerKeeperStrafeLeft");
	}

	private void SoccerKeeperJump()
	{
		this.SoccerKeeperReady();
		this.animator.SetTrigger("SoccerKeeperJump");
		this.animator2.SetTrigger("SoccerKeeperJump");
		this.animator3.SetTrigger("SoccerKeeperJump");
	}

	private void SoccerKeeperStrafeDiveFarLeft()
	{
		this.SoccerKeeperReady();
		this.animator.SetTrigger("SoccerKeeperDiveStrafeFarLeft");
		this.animator2.SetTrigger("SoccerKeeperDiveStrafeFarLeft");
		this.animator3.SetTrigger("SoccerKeeperDiveStrafeFarLeft");
	}

	private void SoccerKeeperStrafeDiveFarRight()
	{
		this.SoccerKeeperReady();
		this.animator.SetTrigger("SoccerKeeperDiveStrafeFarRight");
		this.animator2.SetTrigger("SoccerKeeperDiveStrafeFarRight");
		this.animator3.SetTrigger("SoccerKeeperDiveStrafeFarRight");
	}

	private void SoccerKeeperStrafeDiveCloseLeft()
	{
		this.SoccerKeeperReady();
		this.animator.SetTrigger("SoccerKeeperDiveStrafeCloseLeft");
		this.animator2.SetTrigger("SoccerKeeperDiveStrafeCloseLeft");
		this.animator3.SetTrigger("SoccerKeeperDiveStrafeCloseLeft");
	}

	private void SoccerKeeperStrafeDiveCloseRight()
	{
		this.SoccerKeeperReady();
		this.animator.SetTrigger("SoccerKeeperDiveStrafeCloseRight");
		this.animator2.SetTrigger("SoccerKeeperDiveStrafeCloseRight");
		this.animator3.SetTrigger("SoccerKeeperDiveStrafeCloseRight");
	}

	private void Katana45DegSwing()
	{
		this.animator.SetTrigger("Katana45DegSwing");
		this.animator2.SetTrigger("Katana45DegSwing");
		this.animator3.SetTrigger("Katana45DegSwing");
	}

	private void KatanaHorizontalSwing()
	{
		this.animator.SetTrigger("KatanaHorizontalSwing");
		this.animator2.SetTrigger("KatanaHorizontalSwing");
		this.animator3.SetTrigger("KatanaHorizontalSwing");
	}

	private void KatanaUpperBlock()
	{
		this.animator.SetTrigger("KatanaUpperBlock");
		this.animator2.SetTrigger("KatanaUpperBlock");
		this.animator3.SetTrigger("KatanaUpperBlock");
	}

	private void KatanaVerticalSwing()
	{
		this.animator.SetTrigger("KatanaVerticalSwing");
		this.animator2.SetTrigger("KatanaVerticalSwing");
		this.animator3.SetTrigger("KatanaVerticalSwing");
	}

	private void KatanaReadyLow()
	{
		this.katana = true;
		this.animator.SetBool("KatanaReadyHigh", false);
		this.animator2.SetBool("KatanaReadyHigh", false);
		this.animator3.SetBool("KatanaReadyHigh", false);
		this.animator.SetBool("KatanaReady", false);
		this.animator2.SetBool("KatanaReady", false);
		this.animator3.SetBool("KatanaReady", false);
		this.animator.SetBool("KatanaReadyLow", true);
		this.animator2.SetBool("KatanaReadyLow", true);
		this.animator3.SetBool("KatanaReadyLow", true);
	}

	private void KatanaReadyHigh()
	{
		this.katana = true;
		this.animator.SetBool("KatanaReadyHigh", true);
		this.animator2.SetBool("KatanaReadyHigh", true);
		this.animator3.SetBool("KatanaReadyHigh", true);
		this.animator.SetBool("KatanaReady", false);
		this.animator2.SetBool("KatanaReady", false);
		this.animator3.SetBool("KatanaReady", false);
		this.animator.SetBool("KatanaReadyLow", false);
		this.animator2.SetBool("KatanaReadyLow", false);
		this.animator3.SetBool("KatanaReadyLow", false);
	}

	private void KatanaReady()
	{
		this.katana = true;
		this.animator.SetBool("KatanaReadyHigh", false);
		this.animator2.SetBool("KatanaReadyHigh", false);
		this.animator3.SetBool("KatanaReadyHigh", false);
		this.animator.SetBool("KatanaReady", true);
		this.animator2.SetBool("KatanaReady", true);
		this.animator3.SetBool("KatanaReady", true);
		this.animator.SetBool("KatanaReadyLow", false);
		this.animator2.SetBool("KatanaReadyLow", false);
		this.animator3.SetBool("KatanaReadyLow", false);
	}

	private void KatanaNinjaDraw()
	{
		this.IdleStand();
		this.Falses();
		this.katana = true;
		this.animator.SetTrigger("KatanaNinjaDraw");
		this.animator2.SetTrigger("KatanaNinjaDraw");
		this.animator3.SetTrigger("KatanaNinjaDraw");
		this.KatanaReady();
		this.animator.SetBool("Katana", true);
		this.animator2.SetBool("Katana", true);
		this.animator3.SetBool("Katana", true);
	}

	private void KneesIdle()
	{
		this.IdleStand();
		this.animator.SetBool("KneesIdle", true);
		this.animator2.SetBool("KneesIdle", true);
		this.animator3.SetBool("KneesIdle", true);
	}

	private void WalkInjured()
	{
		this.IdleStand();
		this.animator.SetBool("WalkInjured", true);
		this.animator2.SetBool("WalkInjured", true);
		this.animator3.SetBool("WalkInjured", true);
	}

	private void SatNightFever()
	{
		this.IdleStand();
		this.animator.SetBool("SatNightFever", true);
		this.animator2.SetBool("SatNightFever", true);
		this.animator3.SetBool("SatNightFever", true);
	}

	private void RunningDance()
	{
		this.IdleStand();
		this.animator.SetBool("RunningDance", true);
		this.animator2.SetBool("RunningDance", true);
		this.animator3.SetBool("RunningDance", true);
	}

	private void RussianDance()
	{
		this.IdleStand();
		this.animator.SetBool("RussianDance", true);
		this.animator2.SetBool("RussianDance", true);
		this.animator3.SetBool("RussianDance", true);
	}

	private void Sewing()
	{
		this.OfficeSittingLegCross();
		this.animator.SetTrigger("Sewing");
		this.animator2.SetTrigger("Sewing");
		this.animator3.SetTrigger("Sewing");
	}

	private void Pointing()
	{
		this.IdleStand();
		this.animator.SetTrigger("Pointing");
		this.animator2.SetTrigger("Pointing");
		this.animator3.SetTrigger("Pointing");
	}

	private void Roar()
	{
		this.IdleStand();
		this.animator.SetTrigger("Roar");
		this.animator2.SetTrigger("Roar");
		this.animator3.SetTrigger("Roar");
	}

	private void Reveling()
	{
		this.IdleStand();
		this.animator.SetTrigger("Reveling");
		this.animator2.SetTrigger("Reveling");
		this.animator3.SetTrigger("Reveling");
	}

	private void LookUp()
	{
		this.IdleStand();
		this.animator.SetTrigger("LookUp");
		this.animator2.SetTrigger("LookUp");
		this.animator3.SetTrigger("LookUp");
	}

	private void KarateGreet()
	{
		this.IdleStand();
		this.animator.SetTrigger("KarateGreet");
		this.animator2.SetTrigger("KarateGreet");
		this.animator3.SetTrigger("KarateGreet");
	}

	private void IdleSadHips()
	{
		this.IdleStand();
		this.animator.SetTrigger("IdleSadHips");
		this.animator2.SetTrigger("IdleSadHips");
		this.animator3.SetTrigger("IdleSadHips");
	}

	private void GestureChestPumpSalute()
	{
		this.IdleStand();
		this.animator.SetTrigger("GestureChestPumpSalute");
		this.animator2.SetTrigger("GestureChestPumpSalute");
		this.animator3.SetTrigger("GestureChestPumpSalute");
	}

	private void GestureWonderful()
	{
		this.IdleStand();
		this.animator.SetTrigger("GestureWonderful");
		this.animator2.SetTrigger("GestureWonderful");
		this.animator3.SetTrigger("GestureWonderful");
	}

	private void GestureNoFear()
	{
		this.IdleStand();
		this.animator.SetTrigger("GestureNoFear");
		this.animator2.SetTrigger("GestureNoFear");
		this.animator3.SetTrigger("GestureNoFear");
	}

	private void GestureHandUp()
	{
		this.IdleStand();
		this.animator.SetTrigger("GestureHandUp");
		this.animator2.SetTrigger("GestureHandUp");
		this.animator3.SetTrigger("GestureHandUp");
	}

	private void GestureCutThroat()
	{
		this.IdleStand();
		this.animator.SetTrigger("GestureCutThroat");
		this.animator2.SetTrigger("GestureCutThroat");
		this.animator3.SetTrigger("GestureCutThroat");
	}

	private void GestureCrowdPump()
	{
		this.IdleStand();
		this.animator.SetTrigger("GestureCrowdPump");
		this.animator2.SetTrigger("GestureCrowdPump");
		this.animator3.SetTrigger("GestureCrowdPump");
	}

	private void FistPump2()
	{
		this.IdleStand();
		this.animator.SetTrigger("FistPump2");
		this.animator2.SetTrigger("FistPump2");
		this.animator3.SetTrigger("FistPump2");
	}

	private void FistPump()
	{
		this.IdleStand();
		this.animator.SetTrigger("FistPump");
		this.animator2.SetTrigger("FistPump");
		this.animator3.SetTrigger("FistPump");
	}

	private void Fishing()
	{
		this.IdleStand();
		this.animator.SetTrigger("Fishing");
		this.animator2.SetTrigger("Fishing");
		this.animator3.SetTrigger("Fishing");
	}

	private void FacePalm()
	{
		this.IdleStand();
		this.animator.SetTrigger("FacePalm");
		this.animator2.SetTrigger("FacePalm");
		this.animator3.SetTrigger("FacePalm");
	}

	private void ElvisLegs()
	{
		this.IdleStand();
		this.animator.SetBool("ElvisLegsLoop", true);
		this.animator2.SetBool("ElvisLegsLoop", true);
		this.animator3.SetBool("ElvisLegsLoop", true);
	}

	private void CheerJump()
	{
		this.IdleStand();
		this.animator.SetTrigger("CheerJump");
		this.animator2.SetTrigger("CheerJump");
		this.animator3.SetTrigger("CheerJump");
	}

	private void CheerKnees()
	{
		this.IdleStand();
		this.animator.SetTrigger("CheerKnees");
		this.animator2.SetTrigger("CheerKnees");
		this.animator3.SetTrigger("CheerKnees");
	}

	private void ArmFlex()
	{
		this.IdleStand();
		this.animator.SetTrigger("ArmFlex");
		this.animator2.SetTrigger("ArmFlex");
		this.animator3.SetTrigger("ArmFlex");
	}

	private void ArmFlex2()
	{
		this.IdleStand();
		this.animator.SetTrigger("ArmFlex2");
		this.animator2.SetTrigger("ArmFlex2");
		this.animator3.SetTrigger("ArmFlex2");
	}

	private void ArmFlex3()
	{
		this.IdleStand();
		this.animator.SetTrigger("ArmFlex3");
		this.animator2.SetTrigger("ArmFlex3");
		this.animator3.SetTrigger("ArmFlex3");
	}

	private void ArmFlex4()
	{
		this.IdleStand();
		this.animator.SetTrigger("ArmFlex4");
		this.animator2.SetTrigger("ArmFlex4");
		this.animator3.SetTrigger("ArmFlex4");
	}

	private void ApplePick()
	{
		this.IdleStand();
		this.animator.SetTrigger("ApplePick");
		this.animator2.SetTrigger("ApplePick");
		this.animator3.SetTrigger("ApplePick");
	}

	private void Flashlight()
	{
		this.IdleStand();
		this.animator.SetBool("Flashlight", true);
		this.animator2.SetBool("Flashlight", true);
		this.animator3.SetBool("Flashlight", true);
	}

	private void WalkBackward()
	{
		this.IdleStand();
		this.animator.SetBool("WalkBackward", true);
		this.animator2.SetBool("WalkBackward", true);
		this.animator3.SetBool("WalkBackward", true);
	}

	private void Loot()
	{
		this.IdleReady();
		this.animator.SetTrigger("Loot");
		this.animator2.SetTrigger("Loot");
		this.animator3.SetTrigger("Loot");
	}

	private void IdleDie2()
	{
		this.IdleReady();
		this.animator.SetTrigger("IdleDie2");
		this.animator2.SetTrigger("IdleDie2");
		this.animator3.SetTrigger("IdleDie2");
	}

	private void Windmill()
	{
		this.SixStep();
		this.animator.SetBool("Windmill", true);
		this.animator2.SetBool("Windmill", true);
		this.animator3.SetBool("Windmill", true);
	}

	private void Criticals()
	{
		this.SixStep();
		this.animator.SetTrigger("Criticals");
		this.animator2.SetTrigger("Criticals");
		this.animator3.SetTrigger("Criticals");
	}

	private void Flares()
	{
		this.SixStep();
		this.animator.SetBool("Flares", true);
		this.animator2.SetBool("Flares", true);
		this.animator3.SetBool("Flares", true);
	}

	private void DeadmanFloat()
	{
		this.SixStep();
		this.animator.SetBool("DeadmanFloat", true);
		this.animator2.SetBool("DeadmanFloat", true);
		this.animator3.SetBool("DeadmanFloat", true);
	}

	private void TwoThousand()
	{
		this.SixStep();
		this.animator.SetBool("2000", true);
		this.animator2.SetBool("2000", true);
		this.animator3.SetBool("2000", true);
	}

	private void SixStep()
	{
		this.IdleStand();
		this.breakdance = true;
		this.idleStandbool = false;
		this.animator.SetBool("SixStep", true);
		this.animator2.SetBool("SixStep", true);
		this.animator3.SetBool("SixStep", true);
	}

	private void StormStrike()
	{
		this.IdleStand();
		this.animator.SetTrigger("StormStrike");
		this.animator2.SetTrigger("StormStrike");
		this.animator3.SetTrigger("StormStrike");
	}

	private void Mutilate()
	{
		this.IdleStand();
		this.animator.SetTrigger("Mutilate");
		this.animator2.SetTrigger("Mutilate");
		this.animator3.SetTrigger("Mutilate");
	}

	private void FireBreath()
	{
		this.IdleStand();
		this.animator.SetTrigger("FireBreath");
		this.animator2.SetTrigger("FireBreath");
		this.animator3.SetTrigger("FireBreath");
	}

	private void ChannelCastOmni()
	{
		this.IdleStand();
		this.animator.SetBool("ChannelCastOmni", true);
		this.animator2.SetBool("ChannelCastOmni", true);
		this.animator3.SetBool("ChannelCastOmni", true);
	}

	private void ChannelCastDirected()
	{
		this.IdleStand();
		this.animator.SetBool("ChannelCastDirected", true);
		this.animator2.SetBool("ChannelCastDirected", true);
		this.animator3.SetBool("ChannelCastDirected", true);
	}

	private void BattleRoar()
	{
		this.IdleStand();
		this.animator.SetTrigger("BattleRoar");
		this.animator2.SetTrigger("BattleRoar");
		this.animator3.SetTrigger("BattleRoar");
	}

	private void BowFire2()
	{
		this.BowInstant2();
		this.animator.SetTrigger("BowFire2");
		this.animator2.SetTrigger("BowFire2");
		this.animator3.SetTrigger("BowFire2");
	}

	private void BowInstant2()
	{
		this.BowReady2();
		this.animator.SetBool("BowInstant2", true);
		this.animator2.SetBool("BowInstant2", true);
		this.animator3.SetBool("BowInstant2", true);
	}

	private void BowReady2()
	{
		this.BowIdle();
		this.animator.SetBool("BowReady2", true);
		this.animator2.SetBool("BowReady2", true);
		this.animator3.SetBool("BowReady2", true);
	}

	private void IdleSandCover()
	{
		this.IdleStand();
		this.animator.SetTrigger("IdleSandCover");
		this.animator2.SetTrigger("IdleSandCover");
		this.animator3.SetTrigger("IdleSandCover");
	}

	private void WalkDehydrated()
	{
		this.IdleStand();
		this.animator.SetBool("WalkDehydrated", true);
		this.animator2.SetBool("WalkDehydrated", true);
		this.animator3.SetBool("WalkDehydrated", true);
	}

	private void UpHillWalkHandGrab()
	{
		this.UpHillWalk();
		this.animator.SetTrigger("UpHillWalkHandGrab");
		this.animator2.SetTrigger("UpHillWalkHandGrab");
		this.animator3.SetTrigger("UpHillWalkHandGrab");
	}

	private void UpHillWalk()
	{
		this.IdleStand();
		this.animator.SetBool("UpHillWalk", true);
		this.animator2.SetBool("UpHillWalk", true);
		this.animator3.SetBool("UpHillWalk", true);
	}

	private void CardPlayerLook()
	{
		this.CardPlayerIdle();
		this.animator.SetTrigger("CardPlayerLook");
		this.animator2.SetTrigger("CardPlayerLook");
		this.animator3.SetTrigger("CardPlayerLook");
	}

	private void CardPlayerIdle()
	{
		this.DealerIdle();
		this.animator.SetBool("CardPlayerIdle", true);
		this.animator2.SetBool("CardPlayerIdle", true);
		this.animator3.SetBool("CardPlayerIdle", true);
	}

	private void DealerFan()
	{
		this.DealerIdle();
		this.animator.SetTrigger("DealerFan");
		this.animator2.SetTrigger("DealerFan");
		this.animator3.SetTrigger("DealerFan");
	}

	private void DealerShuffle()
	{
		this.DealerIdle();
		this.animator.SetTrigger("DealerShuffle");
		this.animator2.SetTrigger("DealerShuffle");
		this.animator3.SetTrigger("DealerShuffle");
	}

	private void DealerIdle()
	{
		this.IdleStand();
		this.cards = true;
		this.idleStandbool = false;
		this.animator.SetBool("DealerIdle", true);
		this.animator2.SetBool("DealerIdle", true);
		this.animator3.SetBool("DealerIdle", true);
	}

	private void StaffPowerUp()
	{
		this.StaffStand();
		this.animator.SetTrigger("StaffPowerUp");
		this.animator2.SetTrigger("StaffPowerUp");
		this.animator3.SetTrigger("StaffPowerUp");
	}

	private void StaffHeal()
	{
		this.StaffStand();
		this.animator.SetTrigger("StaffHeal");
		this.animator2.SetTrigger("StaffHeal");
		this.animator3.SetTrigger("StaffHeal");
	}

	private void StaffAttack()
	{
		this.StaffStand();
		this.animator.SetTrigger("StaffAttack");
		this.animator2.SetTrigger("StaffAttack");
		this.animator3.SetTrigger("StaffAttack");
	}

	private void StaffStand()
	{
		this.IdleStand();
		this.wand = true;
		this.idleStandbool = false;
		this.animator.SetBool("StaffStand", true);
		this.animator2.SetBool("StaffStand", true);
		this.animator3.SetBool("StaffStand", true);
	}

	private void WandAttack()
	{
		this.WandStand();
		this.animator.SetTrigger("WandAttack");
		this.animator2.SetTrigger("WandAttack");
		this.animator3.SetTrigger("WandAttack");
	}

	private void WandAttack2()
	{
		this.WandStand();
		this.animator.SetTrigger("WandAttack2");
		this.animator2.SetTrigger("WandAttack2");
		this.animator3.SetTrigger("WandAttack2");
	}

	private void WandStand()
	{
		this.IdleStand();
		this.wand = true;
		this.idleStandbool = false;
		this.animator.SetBool("WandStand", true);
		this.animator2.SetBool("WandStand", true);
		this.animator3.SetBool("WandStand", true);
	}

	private void SwimDogPaddle()
	{
		this.Swim();
		this.animator.SetBool("SwimDogPaddle", true);
		this.animator2.SetBool("SwimDogPaddle", true);
		this.animator3.SetBool("SwimDogPaddle", true);
	}

	private void SwimFreestyle()
	{
		this.Swim();
		this.animator.SetBool("SwimFreestyle", true);
		this.animator2.SetBool("SwimFreestyle", true);
		this.animator3.SetBool("SwimFreestyle", true);
	}

	private void Swim()
	{
		this.IdleStand();
		this.swim = true;
		this.idleStandbool = false;
		this.animator.SetBool("Swim", true);
		this.animator2.SetBool("Swim", true);
		this.animator3.SetBool("Swim", true);
	}

	private void WateringCanWatering()
	{
		this.WateringCan();
		this.animator.SetBool("WateringCanWatering", true);
		this.animator2.SetBool("WateringCanWatering", true);
		this.animator3.SetBool("WateringCanWatering", true);
	}

	private void WateringCan()
	{
		this.IdleStand();
		this.animator.SetBool("WateringCan", true);
		this.animator2.SetBool("WateringCan", true);
		this.animator3.SetBool("WateringCan", true);
	}

	private void OfficeSittingReadingPageFlip()
	{
		this.OfficeSittingReading();
		this.animator.SetBool("OfficeSittingReadingPageFlip", true);
		this.animator2.SetBool("OfficeSittingReadingPageFlip", true);
		this.animator3.SetBool("OfficeSittingReadingPageFlip", true);
	}

	private void OfficeSittingReadingLeanBack()
	{
		this.OfficeSittingReading();
		this.animator.SetBool("OfficeSittingReadingLeanBack", true);
		this.animator2.SetBool("OfficeSittingReadingLeanBack", true);
		this.animator3.SetBool("OfficeSittingReadingLeanBack", true);
	}

	private void OfficeSittingReading()
	{
		this.OfficeSitting();
		this.animator.SetBool("OfficeSittingReading", true);
		this.animator2.SetBool("OfficeSittingReading", true);
		this.animator3.SetBool("OfficeSittingReading", true);
	}

	private void OfficeSittingReadingCoffeeSip()
	{
		this.OfficeSittingReading();
		this.animator.SetBool("OfficeSittingReadingCoffeeSip", true);
		this.animator2.SetBool("OfficeSittingReadingCoffeeSip", true);
		this.animator3.SetBool("OfficeSittingReadingCoffeeSip", true);
	}

	private void OfficeSittingMouseMovement()
	{
		this.OfficeSitting();
		this.animator.SetBool("OfficeSittingMouseMovement", true);
		this.animator2.SetBool("OfficeSittingMouseMovement", true);
		this.animator3.SetBool("OfficeSittingMouseMovement", true);
	}

	private void OfficeSittingHandRestFingerTap()
	{
		this.OfficeSitting();
		this.animator.SetBool("OfficeSittingHandRestFingerTap", true);
		this.animator2.SetBool("OfficeSittingHandRestFingerTap", true);
		this.animator3.SetBool("OfficeSittingHandRestFingerTap", true);
	}

	private void OfficeSittingEyesRub()
	{
		this.OfficeSitting();
		this.animator.SetBool("OfficeSittingEyesRub", true);
		this.animator2.SetBool("OfficeSittingEyesRub", true);
		this.animator3.SetBool("OfficeSittingEyesRub", true);
	}

	private void OfficeSitting1LegStraight()
	{
		this.OfficeSitting();
		this.animator.SetBool("OfficeSitting1LegStraight", true);
		this.animator2.SetBool("OfficeSitting1LegStraight", true);
		this.animator3.SetBool("OfficeSitting1LegStraight", true);
	}

	private void OfficeSitting45DegLeg()
	{
		this.OfficeSitting();
		this.animator.SetBool("OfficeSitting45DegLeg", true);
		this.animator2.SetBool("OfficeSitting45DegLeg", true);
		this.animator3.SetBool("OfficeSitting45DegLeg", true);
	}

	private void OfficeSittingBack()
	{
		this.OfficeSitting();
		this.animator.SetBool("OfficeSittingBack", true);
		this.animator2.SetBool("OfficeSittingBack", true);
		this.animator3.SetBool("OfficeSittingBack", true);
	}

	private void OfficeSittingLegCross()
	{
		this.OfficeSitting();
		this.animator.SetBool("OfficeSittingLegCross", true);
		this.animator2.SetBool("OfficeSittingLegCross", true);
		this.animator3.SetBool("OfficeSittingLegCross", true);
	}

	private void OfficeSitting()
	{
		this.IdleStand();
		this.office = true;
		this.idleStandbool = false;
		this.animator.SetBool("OfficeSitting", true);
		this.animator2.SetBool("OfficeSitting", true);
		this.animator3.SetBool("OfficeSitting", true);
	}

	private void Yawn()
	{
		this.IdleStand();
		this.animator.SetBool("Yawn", true);
		this.animator2.SetBool("Yawn", true);
		this.animator3.SetBool("Yawn", true);
	}

	private void HeelClick()
	{
		this.IdleStand();
		this.animator.SetBool("HeelClick", true);
		this.animator2.SetBool("HeelClick", true);
		this.animator3.SetBool("HeelClick", true);
	}

	private void VaderChoke()
	{
		this.IdleStand();
		this.animator.SetBool("VaderChoke", true);
		this.animator2.SetBool("VaderChoke", true);
		this.animator3.SetBool("VaderChoke", true);
	}

	private void SpinDeath()
	{
		this.IdleFight();
		this.animator.SetBool("360SpinDeath", true);
		this.animator2.SetBool("360SpinDeath", true);
		this.animator3.SetBool("360SpinDeath", true);
	}

	private void ClimbRight()
	{
		this.ClimbIdle();
		this.animator.SetBool("ClimbRight", true);
		this.animator2.SetBool("ClimbRight", true);
		this.animator3.SetBool("ClimbRight", true);
	}

	private void ClimbLeft()
	{
		this.ClimbIdle();
		this.animator.SetBool("ClimbLeft", true);
		this.animator2.SetBool("ClimbLeft", true);
		this.animator3.SetBool("ClimbLeft", true);
	}

	private void ClimbUp()
	{
		this.ClimbIdle();
		this.animator.SetBool("ClimbUp", true);
		this.animator2.SetBool("ClimbUp", true);
		this.animator3.SetBool("ClimbUp", true);
	}

	private void ClimbIdle()
	{
		this.IdleStand();
		this.climbing = true;
		this.idleStandbool = false;
		this.animator.SetBool("ClimbIdle", true);
		this.animator2.SetBool("ClimbIdle", true);
		this.animator3.SetBool("ClimbIdle", true);
	}

	private void SkateboardKickPush()
	{
		this.SkateboardIdle();
		this.animator.SetBool("SkateboardKickPush", true);
		this.animator2.SetBool("SkateboardKickPush", true);
		this.animator3.SetBool("SkateboardKickPush", true);
	}

	private void SkateboardIdle()
	{
		this.IdleStand();
		this.skateboard = true;
		this.idleStandbool = false;
		this.animator.SetBool("SkateboardIdle", true);
		this.animator2.SetBool("SkateboardIdle", true);
		this.animator3.SetBool("SkateboardIdle", true);
	}

	private void IdleStandingJump()
	{
		this.IdleStand();
		this.animator.SetBool("IdleStandingJump", true);
		this.animator2.SetBool("IdleStandingJump", true);
		this.animator3.SetBool("IdleStandingJump", true);
	}

	private void IdleFeedThrow()
	{
		this.IdleStand();
		this.animator.SetBool("IdleFeedThrow", true);
		this.animator2.SetBool("IdleFeedThrow", true);
		this.animator3.SetBool("IdleFeedThrow", true);
	}

	private void IdleSlide()
	{
		this.IdleRun();
		this.animator.SetBool("IdleSlide", true);
		this.animator2.SetBool("IdleSlide", true);
		this.animator3.SetBool("IdleSlide", true);
	}

	private void RollerBladeTurnRight()
	{
		this.RollerBladeRoll();
		this.animator.SetBool("RollerBladeTurnRight", true);
		this.animator2.SetBool("RollerBladeTurnRight", true);
		this.animator3.SetBool("RollerBladeTurnRight", true);
	}

	private void RollerBladeTurnLeft()
	{
		this.RollerBladeRoll();
		this.animator.SetBool("RollerBladeTurnLeft", true);
		this.animator2.SetBool("RollerBladeTurnLeft", true);
		this.animator3.SetBool("RollerBladeTurnLeft", true);
	}

	private void RollerBladeCrossoverLeft()
	{
		this.RollerBladeRoll();
		this.animator.SetBool("RollerBladeCrossoverLeft", true);
		this.animator2.SetBool("RollerBladeCrossoverLeft", true);
		this.animator3.SetBool("RollerBladeCrossoverLeft", true);
	}

	private void RollerBladeSkateFwd()
	{
		this.RollerBladeRoll();
		this.animator.SetBool("RollerBladeSkateFwd", true);
		this.animator2.SetBool("RollerBladeSkateFwd", true);
		this.animator3.SetBool("RollerBladeSkateFwd", true);
	}

	private void RollerBladeFrontFlip()
	{
		this.RollerBladeRoll();
		this.animator.SetBool("RollerBladeFrontFlip", true);
		this.animator2.SetBool("RollerBladeFrontFlip", true);
		this.animator3.SetBool("RollerBladeFrontFlip", true);
	}

	private void RollerBladeBackFlip()
	{
		this.RollerBladeRoll();
		this.animator.SetBool("RollerBladeBackFlip", true);
		this.animator2.SetBool("RollerBladeBackFlip", true);
		this.animator3.SetBool("RollerBladeBackFlip", true);
	}

	private void RollerBladeCrossoverRight()
	{
		this.RollerBladeRoll();
		this.animator.SetBool("RollerBladeCrossoverRight", true);
		this.animator2.SetBool("RollerBladeCrossoverRight", true);
		this.animator3.SetBool("RollerBladeCrossoverRight", true);
	}

	private void RollerBladeGrindRoyale()
	{
		this.RollerBladeJump();
		this.animator.SetBool("RollerBladeGrindRoyale", true);
		this.animator2.SetBool("RollerBladeGrindRoyale", true);
		this.animator3.SetBool("RollerBladeGrindRoyale", true);
	}

	private void RollerBladeJump()
	{
		this.RollerBladeRoll();
		this.animator.SetBool("RollerBladeJump", true);
		this.animator2.SetBool("RollerBladeJump", true);
		this.animator3.SetBool("RollerBladeJump", true);
	}

	private void RollerBladeStop()
	{
		this.RollerBladeStand();
		this.animator.SetBool("RollerBladeStop", true);
		this.animator2.SetBool("RollerBladeStop", true);
		this.animator3.SetBool("RollerBladeStop", true);
	}

	private void RollerBladeRoll()
	{
		this.RollerBladeStand();
		this.animator.SetBool("RollerBladeRoll", true);
		this.animator2.SetBool("RollerBladeRoll", true);
		this.animator3.SetBool("RollerBladeRoll", true);
	}

	private void RollerBladeStand()
	{
		this.Falses();
		this.IdleStand();
		this.idleStandbool = false;
		this.rollerBlade = true;
		this.animator.SetBool("RollerBladeStand", true);
		this.animator2.SetBool("RollerBladeStand", true);
		this.animator3.SetBool("RollerBladeStand", true);
	}

	private void MotorbikeSuperman()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeSuperman", true);
		this.animator2.SetBool("MotorbikeSuperman", true);
		this.animator3.SetBool("MotorbikeSuperman", true);
	}

	private void MotorbikeSpecialFlip()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeSpecialFlip", true);
		this.animator2.SetBool("MotorbikeSpecialFlip", true);
		this.animator3.SetBool("MotorbikeSpecialFlip", true);
	}

	private void PistolLeftHandStab()
	{
		this.PistolReady();
		this.animator.SetBool("PistolLeftHandStab", true);
		this.animator2.SetBool("PistolLeftHandStab", true);
		this.animator3.SetBool("PistolLeftHandStab", true);
	}

	private void CrouchStrafeRight()
	{
		this.IdleReadyCrouch();
		this.animator.SetBool("CrouchStrafeRight", true);
		this.animator2.SetBool("CrouchStrafeRight", true);
		this.animator3.SetBool("CrouchStrafeRight", true);
	}

	private void CrouchStrafeLeft()
	{
		this.IdleReadyCrouch();
		this.animator.SetBool("CrouchStrafeLeft", true);
		this.animator2.SetBool("CrouchStrafeLeft", true);
		this.animator3.SetBool("CrouchStrafeLeft", true);
	}

	private void CrouchWalkBackward()
	{
		this.IdleReadyCrouch();
		this.animator.SetBool("CrouchWalkBackward", true);
		this.animator2.SetBool("CrouchWalkBackward", true);
		this.animator3.SetBool("CrouchWalkBackward", true);
	}

	private void ProneLocomotion()
	{
		this.ProneIdle();
		this.animator.SetBool("ProneLocomotion", true);
		this.animator2.SetBool("ProneLocomotion", true);
		this.animator3.SetBool("ProneLocomotion", true);
	}

	private void ProneIdle()
	{
		this.IdleStand();
		this.animator.SetBool("ProneIdle", true);
		this.animator2.SetBool("ProneIdle", true);
		this.animator3.SetBool("ProneIdle", true);
	}

	private void CrawlLocomotion()
	{
		this.CrawlIdle();
		this.animator.SetBool("CrawlLocomotion", true);
		this.animator2.SetBool("CrawlLocomotion", true);
		this.animator3.SetBool("CrawlLocomotion", true);
	}

	private void CrawlIdle()
	{
		this.IdleStand();
		this.animator.SetBool("CrawlIdle", true);
		this.animator2.SetBool("CrawlIdle", true);
		this.animator3.SetBool("CrawlIdle", true);
	}

	private void IdleMouthWipe()
	{
		this.IdleStand();
		this.animator.SetBool("IdleMouthWipe", true);
		this.animator2.SetBool("IdleMouthWipe", true);
		this.animator3.SetBool("IdleMouthWipe", true);
	}

	private void IdleSpew()
	{
		this.IdleStand();
		this.animator.SetBool("IdleSpew", true);
		this.animator2.SetBool("IdleSpew", true);
		this.animator3.SetBool("IdleSpew", true);
	}

	private void RunBackRight()
	{
		this.RunBackward();
		this.animator.SetBool("RunBackRight", true);
		this.animator2.SetBool("RunBackRight", true);
		this.animator3.SetBool("RunBackRight", true);
	}

	private void RunBackLeft()
	{
		this.RunBackward();
		this.animator.SetBool("RunBackLeft", true);
		this.animator2.SetBool("RunBackLeft", true);
		this.animator3.SetBool("RunBackLeft", true);
	}

	private void WorkerShovel2()
	{
		this.IdleStand();
		this.animator.SetBool("WorkerShovel2", true);
		this.animator2.SetBool("WorkerShovel2", true);
		this.animator3.SetBool("WorkerShovel2", true);
	}

	private void WorkerShovel()
	{
		this.IdleStand();
		this.animator.SetBool("WorkerShovel", true);
		this.animator2.SetBool("WorkerShovel", true);
		this.animator3.SetBool("WorkerShovel", true);
	}

	private void WorkerPickaxe2()
	{
		this.IdleStand();
		this.animator.SetBool("WorkerPickaxe2", true);
		this.animator2.SetBool("WorkerPickaxe2", true);
		this.animator3.SetBool("WorkerPickaxe2", true);
	}

	private void WorkerPickaxe()
	{
		this.IdleStand();
		this.animator.SetBool("WorkerPickaxe", true);
		this.animator2.SetBool("WorkerPickaxe", true);
		this.animator3.SetBool("WorkerPickaxe", true);
	}

	private void WorkerHammer2()
	{
		this.IdleStand();
		this.animator.SetBool("WorkerHammer2", true);
		this.animator2.SetBool("WorkerHammer2", true);
		this.animator3.SetBool("WorkerHammer2", true);
	}

	private void WorkerHammer()
	{
		this.IdleStand();
		this.animator.SetBool("WorkerHammer", true);
		this.animator2.SetBool("WorkerHammer", true);
		this.animator3.SetBool("WorkerHammer", true);
	}

	private void WoodCut()
	{
		this.IdleStand();
		this.animator.SetBool("WoodCut", true);
		this.animator2.SetBool("WoodCut", true);
		this.animator3.SetBool("WoodCut", true);
	}

	private void OneHandSwordRollAttack()
	{
		this.OneHandSwordReady();
		this.animator.SetBool("1HandSwordRollAttack", true);
		this.animator2.SetBool("1HandSwordRollAttack", true);
		this.animator3.SetBool("1HandSwordRollAttack", true);
	}

	private void MotorbikeTurnRight()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeTurnRight", true);
		this.animator2.SetBool("MotorbikeTurnRight", true);
		this.animator3.SetBool("MotorbikeTurnRight", true);
	}

	private void MotorbikeTurnLeft()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeTurnLeft", true);
		this.animator2.SetBool("MotorbikeTurnLeft", true);
		this.animator3.SetBool("MotorbikeTurnLeft", true);
	}

	private void MotorbikeShootRight()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeShootRight", true);
		this.animator2.SetBool("MotorbikeShootRight", true);
		this.animator3.SetBool("MotorbikeShootRight", true);
	}

	private void MotorbikeShootLeft()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeShootLeft", true);
		this.animator2.SetBool("MotorbikeShootLeft", true);
		this.animator3.SetBool("MotorbikeShootLeft", true);
	}

	private void MotorbikeShootFwd()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeShootFwd", true);
		this.animator2.SetBool("MotorbikeShootFwd", true);
		this.animator3.SetBool("MotorbikeShootFwd", true);
	}

	private void MotorbikeShootBack()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeShootBack", true);
		this.animator2.SetBool("MotorbikeShootBack", true);
		this.animator3.SetBool("MotorbikeShootBack", true);
	}

	private void MotorbikeLassoRight()
	{
		this.MotorbikeLasso();
		this.animator.SetBool("MotorbikeLassoRight", true);
		this.animator2.SetBool("MotorbikeLassoRight", true);
		this.animator3.SetBool("MotorbikeLassoRight", true);
	}

	private void MotorbikeLassoLeft()
	{
		this.MotorbikeLasso();
		this.animator.SetBool("MotorbikeLassoLeft", true);
		this.animator2.SetBool("MotorbikeLassoLeft", true);
		this.animator3.SetBool("MotorbikeLassoLeft", true);
	}

	private void MotorbikeLassoBack()
	{
		this.MotorbikeLasso();
		this.animator.SetBool("MotorbikeLassoBack", true);
		this.animator2.SetBool("MotorbikeLassoBack", true);
		this.animator3.SetBool("MotorbikeLassoBack", true);
	}

	private void MotorbikeLassoFwd()
	{
		this.MotorbikeLasso();
		this.animator.SetBool("MotorbikeLassoFwd", true);
		this.animator2.SetBool("MotorbikeLassoFwd", true);
		this.animator3.SetBool("MotorbikeLassoFwd", true);
	}

	private void MotorbikeLasso()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeLasso", true);
		this.animator2.SetBool("MotorbikeLasso", true);
		this.animator3.SetBool("MotorbikeLasso", true);
	}

	private void MotorbikeWheelyNoHands()
	{
		this.MotorbikeWheely();
		this.animator.SetBool("MotorbikeWheelyNoHands", true);
		this.animator2.SetBool("MotorbikeWheelyNoHands", true);
		this.animator3.SetBool("MotorbikeWheelyNoHands", true);
	}

	private void MotorbikeWheely()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeWheely", true);
		this.animator2.SetBool("MotorbikeWheely", true);
		this.animator3.SetBool("MotorbikeWheely", true);
	}

	private void MotorbikeSeatStandWheely()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeSeatStandWheely", true);
		this.animator2.SetBool("MotorbikeSeatStandWheely", true);
		this.animator3.SetBool("MotorbikeSeatStandWheely", true);
	}

	private void MotorbikeSeatStand()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeSeatStand", true);
		this.animator2.SetBool("MotorbikeSeatStand", true);
		this.animator3.SetBool("MotorbikeSeatStand", true);
	}

	private void MotorbikeLookBack()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeLookBack", true);
		this.animator2.SetBool("MotorbikeLookBack", true);
		this.animator3.SetBool("MotorbikeLookBack", true);
	}

	private void MotorbikeHeartAttack()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeHeartAttack", true);
		this.animator2.SetBool("MotorbikeHeartAttack", true);
		this.animator3.SetBool("MotorbikeHeartAttack", true);
	}

	private void MotorbikeHeadstand()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeHeadstand", true);
		this.animator2.SetBool("MotorbikeHeadstand", true);
		this.animator3.SetBool("MotorbikeHeadstand", true);
	}

	private void MotorbikeHandstand()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeHandstand", true);
		this.animator2.SetBool("MotorbikeHandstand", true);
		this.animator3.SetBool("MotorbikeHandstand", true);
	}

	private void MotorbikeHandlebarSit()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeHandlebarSit", true);
		this.animator2.SetBool("MotorbikeHandlebarSit", true);
		this.animator3.SetBool("MotorbikeHandlebarSit", true);
	}

	private void MotorbikeBackwardStand()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeBackwardStand", true);
		this.animator2.SetBool("MotorbikeBackwardStand", true);
		this.animator3.SetBool("MotorbikeBackwardStand", true);
	}

	private void MotorbikeBackwardSittingCheer()
	{
		this.MotorbikeBackwardSitting();
		this.animator.SetBool("MotorbikeBackwardSittingCheer", true);
		this.animator2.SetBool("MotorbikeBackwardSittingCheer", true);
		this.animator3.SetBool("MotorbikeBackwardSittingCheer", true);
	}

	private void MotorbikeBackwardSitting()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeBackwardSitting", true);
		this.animator2.SetBool("MotorbikeBackwardSitting", true);
		this.animator3.SetBool("MotorbikeBackwardSitting", true);
	}

	private void MotorbikeAirWalk()
	{
		this.MotorbikeIdle();
		this.animator.SetBool("MotorbikeAirWalk", true);
		this.animator2.SetBool("MotorbikeAirWalk", true);
		this.animator3.SetBool("MotorbikeAirWalk", true);
	}

	private void MotorbikeIdle()
	{
		this.Falses();
		this.IdleStand();
		this.idleStandbool = false;
		this.motorbikeIdle = true;
		this.animator.SetBool("MotorbikeIdle", true);
		this.animator2.SetBool("MotorbikeIdle", true);
		this.animator3.SetBool("MotorbikeIdle", true);
	}

	private void WeaponReadyFire()
	{
		this.WeaponReady();
		this.animator.SetBool("WeaponReadyFire", true);
		this.animator2.SetBool("WeaponReadyFire", true);
		this.animator3.SetBool("WeaponReadyFire", true);
	}

	private void ShotgunReadyFire()
	{
		this.WeaponReady();
		this.animator.SetBool("ShotgunReadyFire", true);
		this.animator2.SetBool("ShotgunReadyFire", true);
		this.animator3.SetBool("ShotgunReadyFire", true);
	}

	private void IdleStun()
	{
		this.IdleStand();
		this.animator.SetBool("IdleStun", true);
		this.animator2.SetBool("IdleStun", true);
		this.animator3.SetBool("IdleStun", true);
	}

	private void OneHandSwordChargeSwipe()
	{
		this.OneHandSwordChargeUp();
		this.animator.SetBool("1HandSwordChargeSwipe", true);
		this.animator2.SetBool("1HandSwordChargeSwipe", true);
		this.animator3.SetBool("1HandSwordChargeSwipe", true);
	}

	private void OneHandSwordChargeHeavyBash()
	{
		this.OneHandSwordChargeUp();
		this.animator.SetBool("1HandSwordChargeHeavyBash", true);
		this.animator2.SetBool("1HandSwordChargeHeavyBash", true);
		this.animator3.SetBool("1HandSwordChargeHeavyBash", true);
	}

	private void OneHandSwordChargeUp()
	{
		this.OneHandSwordReady();
		this.animator.SetBool("1HandSwordChargeUp", true);
		this.animator2.SetBool("1HandSwordChargeUp", true);
		this.animator3.SetBool("1HandSwordChargeUp", true);
	}

	private void WeaponRunBackward()
	{
		this.WeaponReady();
		this.animator.SetBool("WeaponRunBackward", true);
		this.animator2.SetBool("WeaponRunBackward", true);
		this.animator3.SetBool("WeaponRunBackward", true);
	}

	private void RunBackward()
	{
		this.IdleStand();
		this.animator.SetBool("RunBackward", true);
		this.animator2.SetBool("RunBackward", true);
		this.animator3.SetBool("RunBackward", true);
	}

	private void OneHandSwordShieldBash()
	{
		this.OneHandSwordReady();
		this.animator.SetBool("1HandSwordShieldBash", true);
		this.animator2.SetBool("1HandSwordShieldBash", true);
		this.animator3.SetBool("1HandSwordShieldBash", true);
	}

	private void OneHandSwordStrafeLeft()
	{
		this.OneHandSwordReady();
		this.animator.SetBool("1HSwordStrafeRunLeft", true);
		this.animator2.SetBool("1HSwordStrafeRunLeft", true);
		this.animator3.SetBool("1HSwordStrafeRunLeft", true);
	}

	private void OneHandSwordStrafeRight()
	{
		this.OneHandSwordReady();
		this.animator.SetBool("1HSwordStrafeRunRight", true);
		this.animator2.SetBool("1HSwordStrafeRunRight", true);
		this.animator3.SetBool("1HSwordStrafeRunRight", true);
	}

	private void WeaponStrafeRunLeft()
	{
		this.WeaponReady();
		this.animator.SetBool("WeaponStrafeRunLeft", true);
		this.animator2.SetBool("WeaponStrafeRunLeft", true);
		this.animator3.SetBool("WeaponStrafeRunLeft", true);
	}

	private void WeaponStrafeRunRight()
	{
		this.WeaponReady();
		this.animator.SetBool("WeaponStrafeRunRight", true);
		this.animator2.SetBool("WeaponStrafeRunRight", true);
		this.animator3.SetBool("WeaponStrafeRunRight", true);
	}

	private void StrafeRunLeft()
	{
		this.IdleStand();
		this.animator.SetBool("StrafeRunLeft", true);
		this.animator2.SetBool("StrafeRunLeft", true);
		this.animator3.SetBool("StrafeRunLeft", true);
	}

	private void StrafeRunRight()
	{
		this.IdleStand();
		this.animator.SetBool("StrafeRunRight", true);
		this.animator2.SetBool("StrafeRunRight", true);
		this.animator3.SetBool("StrafeRunRight", true);
	}

	private void IdleTyping()
	{
		this.IdleStand();
		this.animator.SetBool("IdleTyping", true);
		this.animator2.SetBool("IdleTyping", true);
		this.animator3.SetBool("IdleTyping", true);
	}

	private void IdleButtonPress()
	{
		this.IdleStand();
		this.animator.SetBool("IdleButtonPress", true);
		this.animator2.SetBool("IdleButtonPress", true);
		this.animator3.SetBool("IdleButtonPress", true);
	}

	private void Idle180()
	{
		this.IdleStand();
		this.animator.SetBool("Idle180", true);
		this.animator2.SetBool("Idle180", true);
		this.animator3.SetBool("Idle180", true);
	}

	private void CrouchWalk()
	{
		this.IdleReadyCrouch();
		this.animator.SetBool("CrouchWalk", true);
		this.animator2.SetBool("CrouchWalk", true);
		this.animator3.SetBool("CrouchWalk", true);
	}

	private void Crouch180()
	{
		this.IdleReadyCrouch();
		this.animator.SetBool("Crouch180", true);
		this.animator2.SetBool("Crouch180", true);
		this.animator3.SetBool("Crouch180", true);
	}

	private void FlyDown()
	{
		this.IdleFly();
		this.animator.SetBool("FlyDown", true);
		this.animator2.SetBool("FlyDown", true);
		this.animator3.SetBool("FlyDown", true);
	}

	private void FlyUp()
	{
		this.IdleFly();
		this.animator.SetBool("FlyUp", true);
		this.animator2.SetBool("FlyUp", true);
		this.animator3.SetBool("FlyUp", true);
	}

	private void FlyRight()
	{
		this.IdleFly();
		this.animator.SetBool("FlyRight", true);
		this.animator2.SetBool("FlyRight", true);
		this.animator3.SetBool("FlyRight", true);
	}

	private void FlyLeft()
	{
		this.IdleFly();
		this.animator.SetBool("FlyLeft", true);
		this.animator2.SetBool("FlyLeft", true);
		this.animator3.SetBool("FlyLeft", true);
	}

	private void FlyBackward()
	{
		this.IdleFly();
		this.animator.SetBool("FlyBackward", true);
		this.animator2.SetBool("FlyBackward", true);
		this.animator3.SetBool("FlyBackward", true);
	}

	private void FlyForward()
	{
		this.IdleFly();
		this.animator.SetBool("FlyForward", true);
		this.animator2.SetBool("FlyForward", true);
		this.animator3.SetBool("FlyForward", true);
	}

	private void IdleFly()
	{
		this.IdleReady();
		this.animator.SetBool("IdleFly", true);
		this.animator2.SetBool("IdleFly", true);
		this.animator3.SetBool("IdleFly", true);
	}

	private void WizardNeoBlock()
	{
		this.IdleReady();
		this.animator.SetBool("WizardNeoBlock", true);
		this.animator2.SetBool("WizardNeoBlock", true);
		this.animator3.SetBool("WizardNeoBlock", true);
	}

	private void WizardEyeBeam()
	{
		this.IdleReady();
		this.animator.SetBool("WizardEyeBeam", true);
		this.animator2.SetBool("WizardEyeBeam", true);
		this.animator3.SetBool("WizardEyeBeam", true);
	}

	private void IdleMeditate()
	{
		this.IdleStand();
		this.animator.SetBool("IdleMeditate", true);
		this.animator2.SetBool("IdleMeditate", true);
		this.animator3.SetBool("IdleMeditate", true);
	}

	private void IdleDodgeLeft()
	{
		this.IdleReady();
		this.animator.SetBool("IdleDodgeLeft", true);
		this.animator2.SetBool("IdleDodgeLeft", true);
		this.animator3.SetBool("IdleDodgeLeft", true);
	}

	private void IdleDodgeRight()
	{
		this.IdleReady();
		this.animator.SetBool("IdleDodgeRight", true);
		this.animator2.SetBool("IdleDodgeRight", true);
		this.animator3.SetBool("IdleDodgeRight", true);
	}

	private void RunDive()
	{
		this.IdleRun();
		this.animator.SetBool("RunDive", true);
		this.animator2.SetBool("RunDive", true);
		this.animator3.SetBool("RunDive", true);
	}

	private void RunJump()
	{
		this.IdleRun();
		this.animator.SetBool("RunJump", true);
		this.animator2.SetBool("RunJump", true);
		this.animator3.SetBool("RunJump", true);
	}

	private void Cowboy1HandDraw()
	{
		this.IdleStand();
		this.animator.SetBool("Cowboy1HandDraw", true);
		this.animator2.SetBool("Cowboy1HandDraw", true);
		this.animator3.SetBool("Cowboy1HandDraw", true);
	}

	private void BowReady()
	{
		this.BowIdle();
		this.animator.SetBool("BowReady", true);
		this.animator2.SetBool("BowReady", true);
		this.animator3.SetBool("BowReady", true);
	}

	private void BowInstant()
	{
		this.BowReady();
		this.animator.SetBool("BowInstant", true);
		this.animator2.SetBool("BowInstant", true);
		this.animator3.SetBool("BowInstant", true);
	}

	private void BowFire()
	{
		this.BowInstant();
		this.animator.SetBool("BowFire", true);
		this.animator2.SetBool("BowFire", true);
		this.animator3.SetBool("BowFire", true);
	}

	private void BowIdle()
	{
		this.Falses();
		this.bowIdle = true;
		this.animator.SetBool("BowIdle", true);
		this.animator2.SetBool("BowIdle", true);
		this.animator3.SetBool("BowIdle", true);
	}

	private void OneHandSwordRun()
	{
		this.Falses();
		this.OneHandSwordReady();
		this.animator.SetBool("OneHandSwordRun", true);
		this.animator2.SetBool("OneHandSwordRun", true);
		this.animator3.SetBool("OneHandSwordRun", true);
	}

	private void OneHandSwordBlock()
	{
		this.OneHandSwordReady();
		this.animator.SetBool("OneHandSwordBlock", true);
		this.animator2.SetBool("OneHandSwordBlock", true);
		this.animator3.SetBool("OneHandSwordBlock", true);
	}

	private void OneHandSwordJab()
	{
		this.OneHandSwordReady();
		this.animator.SetBool("OneHandSwordJab", true);
		this.animator2.SetBool("OneHandSwordJab", true);
		this.animator3.SetBool("OneHandSwordJab", true);
	}

	private void OneHandSwordBackSwing()
	{
		this.OneHandSwordReady();
		this.animator.SetBool("OneHandSwordBackSwing", true);
		this.animator2.SetBool("OneHandSwordBackSwing", true);
		this.animator3.SetBool("OneHandSwordBackSwing", true);
	}

	private void OneHandSwordSwing()
	{
		this.OneHandSwordReady();
		this.animator.SetBool("OneHandSwordSwing", true);
		this.animator2.SetBool("OneHandSwordSwing", true);
		this.animator3.SetBool("OneHandSwordSwing", true);
	}

	private void OneHandSwordReady()
	{
		this.OneHandSwordIdle();
		this.animator.SetBool("OneHandSwordReady", true);
		this.animator2.SetBool("OneHandSwordReady", true);
		this.animator3.SetBool("OneHandSwordReady", true);
	}

	private void OneHandSwordIdle()
	{
		this.Falses();
		this.oneHandSwordIdle = true;
		this.animator.SetBool("OneHandSwordIdle", true);
		this.animator2.SetBool("OneHandSwordIdle", true);
		this.animator3.SetBool("OneHandSwordIdle", true);
	}

	private void WeaponRun()
	{
		this.WeaponReady();
		this.weaponRun = true;
		this.animator.SetBool("WeaponRun", true);
		this.animator2.SetBool("WeaponRun", true);
		this.animator3.SetBool("WeaponRun", true);
	}

	private void PistolReload()
	{
		this.PistolReady();
		this.animator.SetBool("PistolReload", true);
		this.animator2.SetBool("PistolReload", true);
		this.animator3.SetBool("PistolReload", true);
	}

	private void PistolFire()
	{
		this.PistolInstant();
		this.animator.SetBool("PistolFire", true);
		this.animator2.SetBool("PistolFire", true);
		this.animator3.SetBool("PistolFire", true);
	}

	private void PistolInstant()
	{
		this.animator.SetBool("PistolInstant", true);
		this.animator2.SetBool("PistolInstant", true);
		this.animator3.SetBool("PistolInstant", true);
	}

	private void PistolReady()
	{
		this.Falses();
		this.pistolReadybool = true;
		this.animator.SetBool("PistolReady", true);
		this.animator2.SetBool("PistolReady", true);
		this.animator3.SetBool("PistolReady", true);
	}

	private void WeaponReload()
	{
		this.WeaponReady();
		this.animator.SetBool("WeaponReload", true);
		this.animator2.SetBool("WeaponReload", true);
		this.animator3.SetBool("WeaponReload", true);
	}

	private void WeaponFire()
	{
		this.WeaponInstant();
		this.animator.SetBool("WeaponFire", true);
		this.animator2.SetBool("WeaponFire", true);
		this.animator3.SetBool("WeaponFire", true);
	}

	private void ShotgunFire()
	{
		this.WeaponInstant();
		this.animator.SetBool("ShotgunFire", true);
		this.animator2.SetBool("ShotgunFire", true);
		this.animator3.SetBool("ShotgunFire", true);
	}

	private void ShotgunReloadChamber()
	{
		this.WeaponInstant();
		this.animator.SetBool("ShotgunReloadChamber", true);
		this.animator2.SetBool("ShotgunReloadChamber", true);
		this.animator3.SetBool("ShotgunReloadChamber", true);
		this.animator.SetBool("ShotgunReloadMagazine", true);
		this.animator2.SetBool("ShotgunReloadMagazine", true);
		this.animator3.SetBool("ShotgunReloadMagazine", true);
	}

	private void ShotgunReloadMagazine()
	{
		this.WeaponInstant();
		this.animator.SetBool("ShotgunReloadMagazine", true);
		this.animator2.SetBool("ShotgunReloadMagazine", true);
		this.animator3.SetBool("ShotgunReloadMagazine", true);
	}

	private void WeaponInstant()
	{
		this.WeaponReady();
		this.animator.SetBool("WeaponInstant", true);
		this.animator2.SetBool("WeaponInstant", true);
		this.animator3.SetBool("WeaponInstant", true);
	}

	private void NadeThrow()
	{
		this.WeaponInstant();
		this.animator.SetBool("NadeThrow", true);
		this.animator2.SetBool("NadeThrow", true);
		this.animator3.SetBool("NadeThrow", true);
	}

	private void WeaponReady()
	{
		this.Falses();
		this.weaponStandbool = true;
		this.animator.SetBool("WeaponReady", true);
		this.animator2.SetBool("WeaponReady", true);
		this.animator3.SetBool("WeaponReady", true);
	}

	private void WeaponStand()
	{
		this.Falses();
		this.weaponStandbool = true;
		this.animator.SetBool("WeaponStand", true);
		this.animator2.SetBool("WeaponStand", true);
		this.animator3.SetBool("WeaponStand", true);
	}

	private void RHandPunch()
	{
		this.animator.SetBool("RHandPunch", true);
		this.animator2.SetBool("RHandPunch", true);
		this.animator3.SetBool("RHandPunch", true);
	}

	private void LHandPunch()
	{
		this.animator.SetBool("LHandPunch", true);
		this.animator2.SetBool("LHandPunch", true);
		this.animator3.SetBool("LHandPunch", true);
	}

	private void FaceHit()
	{
		this.animator.SetBool("FaceHit", true);
		this.animator2.SetBool("FaceHit", true);
		this.animator3.SetBool("FaceHit", true);
	}

	private void FrontKick()
	{
		this.animator.SetBool("FrontKick", true);
		this.animator2.SetBool("FrontKick", true);
		this.animator3.SetBool("FrontKick", true);
	}

	private void IdleStand()
	{
		this.Falses();
		this.idleStandbool = true;
		this.animator.SetBool("IdleStand", true);
		this.animator2.SetBool("IdleStand", true);
		this.animator3.SetBool("IdleStand", true);
	}

	private void IdleReady()
	{
		this.Falses();
		this.idleReadybool = true;
		this.animator.SetBool("IdleReady", true);
		this.animator2.SetBool("IdleReady", true);
		this.animator3.SetBool("IdleReady", true);
	}

	private void IdleMonster()
	{
		this.Falses();
		this.idleMonsterbool = true;
		this.animator.SetBool("IdleMonster", true);
		this.animator2.SetBool("IdleMonster", true);
		this.animator3.SetBool("IdleMonster", true);
	}

	private void IdleCheer()
	{
		this.IdleStand();
		this.animator.SetBool("IdleCheer", true);
		this.animator2.SetBool("IdleCheer", true);
		this.animator3.SetBool("IdleCheer", true);
	}

	private void IdleWalk()
	{
		this.IdleStand();
		this.animator.SetBool("IdleWalk", true);
		this.animator2.SetBool("IdleWalk", true);
		this.animator3.SetBool("IdleWalk", true);
	}

	private void CratePush()
	{
		this.IdleStand();
		this.animator.SetBool("CratePush", true);
		this.animator2.SetBool("CratePush", true);
		this.animator3.SetBool("CratePush", true);
	}

	private void CratePull()
	{
		this.IdleStand();
		this.animator.SetBool("CratePull", true);
		this.animator2.SetBool("CratePull", true);
		this.animator3.SetBool("CratePull", true);
	}

	private void IdleStrafeRight()
	{
		this.IdleStand();
		this.animator.SetBool("IdleStrafeRight", true);
		this.animator2.SetBool("IdleStrafeRight", true);
		this.animator3.SetBool("IdleStrafeRight", true);
	}

	private void IdleStrafeLeft()
	{
		this.IdleStand();
		this.animator.SetBool("IdleStrafeLeft", true);
		this.animator2.SetBool("IdleStrafeLeft", true);
		this.animator3.SetBool("IdleStrafeLeft", true);
	}

	private void IdleRun()
	{
		this.IdleReady();
		this.animator.SetBool("IdleRun", true);
		this.animator2.SetBool("IdleRun", true);
		this.animator3.SetBool("IdleRun", true);
	}

	private void ComeHere()
	{
		this.IdleStand();
		this.animator.SetBool("ComeHere", true);
		this.animator2.SetBool("ComeHere", true);
		this.animator3.SetBool("ComeHere", true);
	}

	private void IdleKeepBack()
	{
		this.IdleStand();
		this.animator.SetBool("IdleKeepBack", true);
		this.animator2.SetBool("IdleKeepBack", true);
		this.animator3.SetBool("IdleKeepBack", true);
	}

	private void IdleFight()
	{
		this.Falses();
		this.idleFightbool = true;
		this.animator.SetBool("IdleFight", true);
		this.animator2.SetBool("IdleFight", true);
		this.animator3.SetBool("IdleFight", true);
	}

	private void IdleReadyCrouch()
	{
		this.IdleReady();
		this.animator.SetBool("IdleReadyCrouch", true);
		this.animator2.SetBool("IdleReadyCrouch", true);
		this.animator3.SetBool("IdleReadyCrouch", true);
	}

	private void IdleReadyLook()
	{
		this.IdleReady();
		this.animator.SetBool("IdleReadyLook", true);
		this.animator2.SetBool("IdleReadyLook", true);
		this.animator3.SetBool("IdleReadyLook", true);
	}

	private void IdleSad()
	{
		this.IdleStand();
		this.animator.SetBool("IdleSad", true);
		this.animator2.SetBool("IdleSad", true);
		this.animator3.SetBool("IdleSad", true);
	}

	private void IdleTurns()
	{
		this.IdleStand();
		this.animator.SetBool("IdleTurns", true);
		this.animator2.SetBool("IdleTurns", true);
		this.animator3.SetBool("IdleTurns", true);
	}

	private void Wizard1HandThrow()
	{
		this.IdleReady();
		this.animator.SetBool("Wizard1HandThrow", true);
		this.animator2.SetBool("Wizard1HandThrow", true);
		this.animator3.SetBool("Wizard1HandThrow", true);
	}

	private void Wizard2HandThrow()
	{
		this.IdleReady();
		this.animator.SetBool("Wizard2HandThrow", true);
		this.animator2.SetBool("Wizard2HandThrow", true);
		this.animator3.SetBool("Wizard2HandThrow", true);
	}

	private void WizardBlock()
	{
		this.IdleReady();
		this.animator.SetBool("WizardBlock", true);
		this.animator2.SetBool("WizardBlock", true);
		this.animator3.SetBool("WizardBlock", true);
	}

	private void WizardOverhead()
	{
		this.IdleReady();
		this.animator.SetBool("WizardOverhead", true);
		this.animator2.SetBool("WizardOverhead", true);
		this.animator3.SetBool("WizardOverhead", true);
	}

	private void WizardPowerUp()
	{
		this.IdleReady();
		this.animator.SetBool("WizardPowerUp", true);
		this.animator2.SetBool("WizardPowerUp", true);
		this.animator3.SetBool("WizardPowerUp", true);
	}

	private void IdleDie()
	{
		this.IdleReady();
		this.animator.SetBool("IdleDie", true);
		this.animator2.SetBool("IdleDie", true);
		this.animator3.SetBool("IdleDie", true);
	}

	private void Falses()
	{
		this.weaponStandbool = false;
		this.idleStandbool = false;
		this.idleReadybool = false;
		this.idleMonsterbool = false;
		this.idleFightbool = false;
		this.weaponRun = false;
		this.oneHandSwordIdle = false;
		this.pistolReadybool = false;
		this.bowIdle = false;
		this.motorbikeIdle = false;
		this.rollerBlade = false;
		this.skateboard = false;
		this.climbing = false;
		this.office = false;
		this.swim = false;
		this.wand = false;
		this.cards = false;
		this.breakdance = false;
		this.katana = false;
		this.soccer = false;
		this.giant = false;
		this.zombie = false;
		this.iceHockey = false;
		this.animator.SetBool("IceHockeyGoalieReady", false);
		this.animator2.SetBool("IceHockeyGoalieReady", false);
		this.animator3.SetBool("IceHockeyGoalieReady", false);
		this.animator.SetBool("IceHockeyDekeMiddle", false);
		this.animator2.SetBool("IceHockeyDekeMiddle", false);
		this.animator3.SetBool("IceHockeyDekeMiddle", false);
		this.animator.SetBool("IceHockeyIdle", false);
		this.animator2.SetBool("IceHockeyIdle", false);
		this.animator3.SetBool("IceHockeyIdle", false);
		this.animator.SetBool("1HandSwordStrafeLeft", false);
		this.animator2.SetBool("1HandSwordStrafeLeft", false);
		this.animator3.SetBool("1HandSwordStrafeLeft", false);
		this.animator.SetBool("1HandSwordStrafeRight", false);
		this.animator2.SetBool("1HandSwordStrafeRight", false);
		this.animator3.SetBool("1HandSwordStrafeRight", false);
		this.animator.SetBool("ZombieCrawl", false);
		this.animator2.SetBool("ZombieCrawl", false);
		this.animator3.SetBool("ZombieCrawl", false);
		this.animator.SetBool("ZombieWalk", false);
		this.animator2.SetBool("ZombieWalk", false);
		this.animator3.SetBool("ZombieWalk", false);
		this.animator.SetBool("ZombieIdle", false);
		this.animator2.SetBool("ZombieIdle", false);
		this.animator3.SetBool("ZombieIdle", false);
		this.animator.SetBool("WoodSaw", false);
		this.animator2.SetBool("WoodSaw", false);
		this.animator3.SetBool("WoodSaw", false);
		this.animator.SetBool("BlackSmithHammer", false);
		this.animator2.SetBool("BlackSmithHammer", false);
		this.animator3.SetBool("BlackSmithHammer", false);
		this.animator.SetBool("GiantGrabIdle2", false);
		this.animator2.SetBool("GiantGrabIdle2", false);
		this.animator3.SetBool("GiantGrabIdle2", false);
		this.animator.SetBool("GiantGrabIdle", false);
		this.animator2.SetBool("GiantGrabIdle", false);
		this.animator3.SetBool("GiantGrabIdle", false);
		this.animator.SetBool("WallSit", false);
		this.animator2.SetBool("WallSit", false);
		this.animator3.SetBool("WallSit", false);
		this.animator.SetBool("WallRunLeft", false);
		this.animator2.SetBool("WallRunLeft", false);
		this.animator3.SetBool("WallRunLeft", false);
		this.animator.SetBool("WallRunRight", false);
		this.animator2.SetBool("WallRunRight", false);
		this.animator3.SetBool("WallRunRight", false);
		this.animator.SetBool("ScubaSwim", false);
		this.animator2.SetBool("ScubaSwim", false);
		this.animator3.SetBool("ScubaSwim", false);
		this.animator.SetBool("BackPackOff", false);
		this.animator2.SetBool("BackPackOff", false);
		this.animator3.SetBool("BackPackOff", false);
		this.animator.SetBool("SneakForward", false);
		this.animator2.SetBool("SneakForward", false);
		this.animator3.SetBool("SneakForward", false);
		this.animator.SetBool("SneakBackward", false);
		this.animator2.SetBool("SneakBackward", false);
		this.animator3.SetBool("SneakBackward", false);
		this.animator.SetBool("SneakLeft", false);
		this.animator2.SetBool("SneakLeft", false);
		this.animator3.SetBool("SneakLeft", false);
		this.animator.SetBool("SneakRight", false);
		this.animator2.SetBool("SneakRight", false);
		this.animator3.SetBool("SneakRight", false);
		this.animator.SetBool("SneakIdle", false);
		this.animator2.SetBool("SneakIdle", false);
		this.animator3.SetBool("SneakIdle", false);
		this.animator.SetBool("SoccerRun", false);
		this.animator2.SetBool("SoccerRun", false);
		this.animator3.SetBool("SoccerRun", false);
		this.animator.SetBool("SoccerSprint", false);
		this.animator2.SetBool("SoccerSprint", false);
		this.animator3.SetBool("SoccerSprint", false);
		this.animator.SetBool("SoccerWalk", false);
		this.animator2.SetBool("SoccerWalk", false);
		this.animator3.SetBool("SoccerWalk", false);
		this.animator.SetBool("SoccerKeeperReady", false);
		this.animator2.SetBool("SoccerKeeperReady", false);
		this.animator3.SetBool("SoccerKeeperReady", false);
		this.animator.SetBool("Katana", false);
		this.animator2.SetBool("Katana", false);
		this.animator3.SetBool("Katana", false);
		this.animator.SetBool("KatanaReadyHigh", false);
		this.animator2.SetBool("KatanaReadyHigh", false);
		this.animator3.SetBool("KatanaReadyHigh", false);
		this.animator.SetBool("KatanaReady", false);
		this.animator2.SetBool("KatanaReady", false);
		this.animator3.SetBool("KatanaReady", false);
		this.animator.SetBool("KatanaReadyLow", false);
		this.animator2.SetBool("KatanaReadyLow", false);
		this.animator3.SetBool("KatanaReadyLow", false);
		this.animator.SetBool("KatanaReady", false);
		this.animator2.SetBool("KatanaReady", false);
		this.animator3.SetBool("KatanaReady", false);
		this.animator.SetBool("KneesIdle", false);
		this.animator2.SetBool("KneesIdle", false);
		this.animator3.SetBool("KneesIdle", false);
		this.animator.SetBool("WalkInjured", false);
		this.animator2.SetBool("WalkInjured", false);
		this.animator3.SetBool("WalkInjured", false);
		this.animator.SetBool("SatNightFever", false);
		this.animator2.SetBool("SatNightFever", false);
		this.animator3.SetBool("SatNightFever", false);
		this.animator.SetBool("RunningDance", false);
		this.animator2.SetBool("RunningDance", false);
		this.animator3.SetBool("RunningDance", false);
		this.animator.SetBool("RussianDance", false);
		this.animator2.SetBool("RussianDance", false);
		this.animator3.SetBool("RussianDance", false);
		this.animator.SetBool("ElvisLegsLoop", false);
		this.animator2.SetBool("ElvisLegsLoop", false);
		this.animator3.SetBool("ElvisLegsLoop", false);
		this.animator.SetBool("Flashlight", false);
		this.animator2.SetBool("Flashlight", false);
		this.animator3.SetBool("Flashlight", false);
		this.animator.SetBool("WalkBackward", false);
		this.animator2.SetBool("WalkBackward", false);
		this.animator3.SetBool("WalkBackward", false);
		this.animator.SetBool("Windmill", false);
		this.animator2.SetBool("Windmill", false);
		this.animator3.SetBool("Windmill", false);
		this.animator.SetBool("Flares", false);
		this.animator2.SetBool("Flares", false);
		this.animator3.SetBool("Flares", false);
		this.animator.SetBool("DeadmanFloat", false);
		this.animator2.SetBool("DeadmanFloat", false);
		this.animator3.SetBool("DeadmanFloat", false);
		this.animator.SetBool("2000", false);
		this.animator2.SetBool("2000", false);
		this.animator3.SetBool("2000", false);
		this.animator.SetBool("SixStep", false);
		this.animator2.SetBool("SixStep", false);
		this.animator3.SetBool("SixStep", false);
		this.animator.SetBool("ChannelCastOmni", false);
		this.animator2.SetBool("ChannelCastOmni", false);
		this.animator3.SetBool("ChannelCastOmni", false);
		this.animator.SetBool("ChannelCastDirected", false);
		this.animator2.SetBool("ChannelCastDirected", false);
		this.animator3.SetBool("ChannelCastDirected", false);
		this.animator.SetBool("BowInstant2", false);
		this.animator2.SetBool("BowInstant2", false);
		this.animator3.SetBool("BowInstant2", false);
		this.animator.SetBool("BowReady2", false);
		this.animator2.SetBool("BowReady2", false);
		this.animator3.SetBool("BowReady2", false);
		this.animator.SetBool("WalkDehydrated", false);
		this.animator2.SetBool("WalkDehydrated", false);
		this.animator3.SetBool("WalkDehydrated", false);
		this.animator.SetBool("UpHillWalk", false);
		this.animator2.SetBool("UpHillWalk", false);
		this.animator3.SetBool("UpHillWalk", false);
		this.animator.SetBool("CardPlayerIdle", false);
		this.animator2.SetBool("CardPlayerIdle", false);
		this.animator3.SetBool("CardPlayerIdle", false);
		this.animator.SetBool("DealerIdle", false);
		this.animator2.SetBool("DealerIdle", false);
		this.animator3.SetBool("DealerIdle", false);
		this.animator.SetBool("StaffStand", false);
		this.animator2.SetBool("StaffStand", false);
		this.animator3.SetBool("StaffStand", false);
		this.animator.SetBool("WandStand", false);
		this.animator2.SetBool("WandStand", false);
		this.animator3.SetBool("WandStand", false);
		this.animator.SetBool("SwimDogPaddle", false);
		this.animator2.SetBool("SwimDogPaddle", false);
		this.animator3.SetBool("SwimDogPaddle", false);
		this.animator.SetBool("SwimFreestyle", false);
		this.animator2.SetBool("SwimFreestyle", false);
		this.animator3.SetBool("SwimFreestyle", false);
		this.animator.SetBool("Swim", false);
		this.animator2.SetBool("Swim", false);
		this.animator3.SetBool("Swim", false);
		this.animator.SetBool("WateringCan", false);
		this.animator2.SetBool("WateringCan", false);
		this.animator3.SetBool("WateringCan", false);
		this.animator.SetBool("OfficeSittingReadingLeanBack", false);
		this.animator2.SetBool("OfficeSittingReadingLeanBack", false);
		this.animator3.SetBool("OfficeSittingReadingLeanBack", false);
		this.animator.SetBool("OfficeSittingReading", false);
		this.animator2.SetBool("OfficeSittingReading", false);
		this.animator3.SetBool("OfficeSittingReading", false);
		this.animator.SetBool("OfficeSittingLegCross", false);
		this.animator2.SetBool("OfficeSittingLegCross", false);
		this.animator3.SetBool("OfficeSittingLegCross", false);
		this.animator.SetBool("OfficeSittingBack", false);
		this.animator2.SetBool("OfficeSittingBack", false);
		this.animator3.SetBool("OfficeSittingBack", false);
		this.animator.SetBool("OfficeSitting45DegLeg", false);
		this.animator2.SetBool("OfficeSitting45DegLeg", false);
		this.animator3.SetBool("OfficeSitting45DegLeg", false);
		this.animator.SetBool("OfficeSitting1LegStraight", false);
		this.animator2.SetBool("OfficeSitting1LegStraight", false);
		this.animator3.SetBool("OfficeSitting1LegStraight", false);
		this.animator.SetBool("OfficeSitting", false);
		this.animator2.SetBool("OfficeSitting", false);
		this.animator3.SetBool("OfficeSitting", false);
		this.animator.SetBool("ClimbUp", false);
		this.animator2.SetBool("ClimbUp", false);
		this.animator3.SetBool("ClimbUp", false);
		this.animator.SetBool("ClimbIdle", false);
		this.animator2.SetBool("ClimbIdle", false);
		this.animator3.SetBool("ClimbIdle", false);
		this.animator.SetBool("SkateboardIdle", false);
		this.animator2.SetBool("SkateboardIdle", false);
		this.animator3.SetBool("SkateboardIdle", false);
		this.animator.SetBool("IdleFeedThrow", false);
		this.animator2.SetBool("IdleFeedThrow", false);
		this.animator3.SetBool("IdleFeedThrow", false);
		this.animator.SetBool("RollerBladeCrossoverLeft", false);
		this.animator2.SetBool("RollerBladeCrossoverLeft", false);
		this.animator3.SetBool("RollerBladeCrossoverLeft", false);
		this.animator.SetBool("RollerBladeTurnLeft", false);
		this.animator2.SetBool("RollerBladeTurnLeft", false);
		this.animator3.SetBool("RollerBladeTurnLeft", false);
		this.animator.SetBool("RollerBladeTurnRight", false);
		this.animator2.SetBool("RollerBladeTurnRight", false);
		this.animator3.SetBool("RollerBladeTurnRight", false);
		this.animator.SetBool("RollerBladeSkateFwd", false);
		this.animator2.SetBool("RollerBladeSkateFwd", false);
		this.animator3.SetBool("RollerBladeSkateFwd", false);
		this.animator.SetBool("RollerBladeCrossoverRight", false);
		this.animator2.SetBool("RollerBladeCrossoverRight", false);
		this.animator3.SetBool("RollerBladeCrossoverRight", false);
		this.animator.SetBool("RollerBladeGrindRoyale", false);
		this.animator2.SetBool("RollerBladeGrindRoyale", false);
		this.animator3.SetBool("RollerBladeGrindRoyale", false);
		this.animator.SetBool("RollerBladeRoll", false);
		this.animator2.SetBool("RollerBladeRoll", false);
		this.animator3.SetBool("RollerBladeRoll", false);
		this.animator.SetBool("RollerBladeStand", false);
		this.animator2.SetBool("RollerBladeStand", false);
		this.animator3.SetBool("RollerBladeStand", false);
		this.animator.SetBool("CrouchStrafeLeft", false);
		this.animator2.SetBool("CrouchStrafeLeft", false);
		this.animator3.SetBool("CrouchStrafeLeft", false);
		this.animator.SetBool("CrouchStrafeRight", false);
		this.animator2.SetBool("CrouchStrafeRight", false);
		this.animator3.SetBool("CrouchStrafeRight", false);
		this.animator.SetBool("CrouchWalkBackward", false);
		this.animator2.SetBool("CrouchWalkBackward", false);
		this.animator3.SetBool("CrouchWalkBackward", false);
		this.animator.SetBool("ProneLocomotion", false);
		this.animator2.SetBool("ProneLocomotion", false);
		this.animator3.SetBool("ProneLocomotion", false);
		this.animator.SetBool("ProneIdle", false);
		this.animator2.SetBool("ProneIdle", false);
		this.animator3.SetBool("ProneIdle", false);
		this.animator.SetBool("CrawlLocomotion", false);
		this.animator2.SetBool("CrawlLocomotion", false);
		this.animator3.SetBool("CrawlLocomotion", false);
		this.animator.SetBool("CrawlIdle", false);
		this.animator2.SetBool("CrawlIdle", false);
		this.animator3.SetBool("CrawlIdle", false);
		this.animator.SetBool("RunBackRight", false);
		this.animator2.SetBool("RunBackRight", false);
		this.animator3.SetBool("RunBackRight", false);
		this.animator.SetBool("RunBackLeft", false);
		this.animator2.SetBool("RunBackLeft", false);
		this.animator3.SetBool("RunBackLeft", false);
		this.animator.SetBool("WorkerShovel2", false);
		this.animator2.SetBool("WorkerShovel2", false);
		this.animator3.SetBool("WorkerShovel2", false);
		this.animator.SetBool("WorkerShovel", false);
		this.animator2.SetBool("WorkerShovel", false);
		this.animator3.SetBool("WorkerShovel", false);
		this.animator.SetBool("WorkerPickaxe", false);
		this.animator2.SetBool("WorkerPickaxe", false);
		this.animator3.SetBool("WorkerPickaxe", false);
		this.animator.SetBool("WorkerPickaxe2", false);
		this.animator2.SetBool("WorkerPickaxe2", false);
		this.animator3.SetBool("WorkerPickaxe2", false);
		this.animator.SetBool("WorkerHammer2", false);
		this.animator2.SetBool("WorkerHammer2", false);
		this.animator3.SetBool("WorkerHammer2", false);
		this.animator.SetBool("WorkerHammer", false);
		this.animator2.SetBool("WorkerHammer", false);
		this.animator3.SetBool("WorkerHammer", false);
		this.animator.SetBool("WoodCut", false);
		this.animator2.SetBool("WoodCut", false);
		this.animator3.SetBool("WoodCut", false);
		this.animator.SetBool("MotorbikeLasso", false);
		this.animator2.SetBool("MotorbikeLasso", false);
		this.animator3.SetBool("MotorbikeLasso", false);
		this.animator.SetBool("MotorbikeWheelyNoHands", false);
		this.animator2.SetBool("MotorbikeWheelyNoHands", false);
		this.animator3.SetBool("MotorbikeWheelyNoHands", false);
		this.animator.SetBool("MotorbikeWheely", false);
		this.animator2.SetBool("MotorbikeWheely", false);
		this.animator3.SetBool("MotorbikeWheely", false);
		this.animator.SetBool("MotorbikeSeatStandWheely", false);
		this.animator2.SetBool("MotorbikeSeatStandWheely", false);
		this.animator3.SetBool("MotorbikeSeatStandWheely", false);
		this.animator.SetBool("MotorbikeSeatStand", false);
		this.animator2.SetBool("MotorbikeSeatStand", false);
		this.animator3.SetBool("MotorbikeSeatStand", false);
		this.animator.SetBool("MotorbikeLookBack", false);
		this.animator2.SetBool("MotorbikeLookBack", false);
		this.animator3.SetBool("MotorbikeLookBack", false);
		this.animator.SetBool("MotorbikeHeartAttack", false);
		this.animator2.SetBool("MotorbikeHeartAttack", false);
		this.animator3.SetBool("MotorbikeHeartAttack", false);
		this.animator.SetBool("MotorbikeHeadstand", false);
		this.animator2.SetBool("MotorbikeHeadstand", false);
		this.animator3.SetBool("MotorbikeHeadstand", false);
		this.animator.SetBool("MotorbikeHandstand", false);
		this.animator2.SetBool("MotorbikeHandstand", false);
		this.animator3.SetBool("MotorbikeHandstand", false);
		this.animator.SetBool("MotorbikeHandlebarSit", false);
		this.animator2.SetBool("MotorbikeHandlebarSit", false);
		this.animator3.SetBool("MotorbikeHandlebarSit", false);
		this.animator.SetBool("MotorbikeBackwardStand", false);
		this.animator2.SetBool("MotorbikeBackwardStand", false);
		this.animator3.SetBool("MotorbikeBackwardStand", false);
		this.animator.SetBool("MotorbikeBackwardSitting", false);
		this.animator2.SetBool("MotorbikeBackwardSitting", false);
		this.animator3.SetBool("MotorbikeBackwardSitting", false);
		this.animator.SetBool("MotorbikeAirWalk", false);
		this.animator2.SetBool("MotorbikeAirWalk", false);
		this.animator3.SetBool("MotorbikeAirWalk", false);
		this.animator.SetBool("MotorbikeIdle", false);
		this.animator2.SetBool("MotorbikeIdle", false);
		this.animator3.SetBool("MotorbikeIdle", false);
		this.animator.SetBool("IdleStun", false);
		this.animator2.SetBool("IdleStun", false);
		this.animator3.SetBool("IdleStun", false);
		this.animator.SetBool("1HandSwordChargeUp", false);
		this.animator2.SetBool("1HandSwordChargeUp", false);
		this.animator3.SetBool("1HandSwordChargeUp", false);
		this.animator.SetBool("WeaponRunBackward", false);
		this.animator2.SetBool("WeaponRunBackward", false);
		this.animator3.SetBool("WeaponRunBackward", false);
		this.animator.SetBool("RunBackward", false);
		this.animator2.SetBool("RunBackward", false);
		this.animator3.SetBool("RunBackward", false);
		this.animator.SetBool("1HSwordStrafeRunRight", false);
		this.animator2.SetBool("1HSwordStrafeRunRight", false);
		this.animator3.SetBool("1HSwordStrafeRunRight", false);
		this.animator.SetBool("1HSwordStrafeRunLeft", false);
		this.animator2.SetBool("1HSwordStrafeRunLeft", false);
		this.animator3.SetBool("1HSwordStrafeRunLeft", false);
		this.animator.SetBool("WeaponStrafeRunRight", false);
		this.animator2.SetBool("WeaponStrafeRunRight", false);
		this.animator3.SetBool("WeaponStrafeRunRight", false);
		this.animator.SetBool("WeaponStrafeRunLeft", false);
		this.animator2.SetBool("WeaponStrafeRunLeft", false);
		this.animator3.SetBool("WeaponStrafeRunLeft", false);
		this.animator.SetBool("StrafeRunRight", false);
		this.animator2.SetBool("StrafeRunRight", false);
		this.animator3.SetBool("StrafeRunRight", false);
		this.animator.SetBool("StrafeRunLeft", false);
		this.animator2.SetBool("StrafeRunLeft", false);
		this.animator3.SetBool("StrafeRunLeft", false);
		this.animator.SetBool("FlyUp", false);
		this.animator2.SetBool("FlyUp", false);
		this.animator3.SetBool("FlyUp", false);
		this.animator.SetBool("FlyDown", false);
		this.animator2.SetBool("FlyDown", false);
		this.animator3.SetBool("FlyDown", false);
		this.animator.SetBool("FlyRight", false);
		this.animator2.SetBool("FlyRight", false);
		this.animator3.SetBool("FlyRight", false);
		this.animator.SetBool("FlyLeft", false);
		this.animator2.SetBool("FlyLeft", false);
		this.animator3.SetBool("FlyLeft", false);
		this.animator.SetBool("FlyBackward", false);
		this.animator2.SetBool("FlyBackward", false);
		this.animator3.SetBool("FlyBackward", false);
		this.animator.SetBool("FlyForward", false);
		this.animator2.SetBool("FlyForward", false);
		this.animator3.SetBool("FlyForward", false);
		this.animator.SetBool("IdleFly", false);
		this.animator2.SetBool("IdleFly", false);
		this.animator3.SetBool("IdleFly", false);
		this.animator.SetBool("IdleMeditate", false);
		this.animator2.SetBool("IdleMeditate", false);
		this.animator3.SetBool("IdleMeditate", false);
		this.animator.SetBool("ShotgunReloadMagazine", false);
		this.animator2.SetBool("ShotgunReloadMagazine", false);
		this.animator3.SetBool("ShotgunReloadMagazine", false);
		this.animator.SetBool("BowReady", false);
		this.animator2.SetBool("BowReady", false);
		this.animator3.SetBool("BowReady", false);
		this.animator.SetBool("BowInstant", false);
		this.animator2.SetBool("BowInstant", false);
		this.animator3.SetBool("BowInstant", false);
		this.animator.SetBool("BowFire", false);
		this.animator2.SetBool("BowFire", false);
		this.animator3.SetBool("BowFire", false);
		this.animator.SetBool("IdleStrafeLeft", false);
		this.animator2.SetBool("IdleStrafeLeft", false);
		this.animator3.SetBool("IdleStrafeLeft", false);
		this.animator.SetBool("IdleStrafeRight", false);
		this.animator2.SetBool("IdleStrafeRight", false);
		this.animator3.SetBool("IdleStrafeRight", false);
		this.animator.SetBool("CratePull", false);
		this.animator2.SetBool("CratePull", false);
		this.animator3.SetBool("CratePull", false);
		this.animator.SetBool("CratePush", false);
		this.animator2.SetBool("CratePush", false);
		this.animator3.SetBool("CratePush", false);
		this.animator.SetBool("IdleWalk", false);
		this.animator2.SetBool("IdleWalk", false);
		this.animator3.SetBool("IdleWalk", false);
		this.animator.SetBool("WeaponRun", false);
		this.animator2.SetBool("WeaponRun", false);
		this.animator3.SetBool("WeaponRun", false);
		this.animator.SetBool("WeaponStand", false);
		this.animator2.SetBool("WeaponStand", false);
		this.animator3.SetBool("WeaponStand", false);
		this.animator.SetBool("IdleReady", false);
		this.animator2.SetBool("IdleReady", false);
		this.animator3.SetBool("IdleReady", false);
		this.animator.SetBool("IdleStand", false);
		this.animator2.SetBool("IdleStand", false);
		this.animator3.SetBool("IdleStand", false);
		this.animator.SetBool("IdleMonster", false);
		this.animator2.SetBool("IdleMonster", false);
		this.animator3.SetBool("IdleMonster", false);
		this.animator.SetBool("WeaponReady", false);
		this.animator2.SetBool("WeaponReady", false);
		this.animator3.SetBool("WeaponReady", false);
		this.animator.SetBool("WeaponInstant", false);
		this.animator2.SetBool("WeaponInstant", false);
		this.animator3.SetBool("WeaponInstant", false);
		this.animator.SetBool("IdleFight", false);
		this.animator2.SetBool("IdleFight", false);
		this.animator3.SetBool("IdleFight", false);
		this.animator.SetBool("PistolReady", false);
		this.animator2.SetBool("PistolReady", false);
		this.animator3.SetBool("PistolReady", false);
		this.animator.SetBool("PistolInstant", false);
		this.animator2.SetBool("PistolInstant", false);
		this.animator3.SetBool("PistolInstant", false);
		this.animator.SetBool("OneHandSwordIdle", false);
		this.animator2.SetBool("OneHandSwordIdle", false);
		this.animator3.SetBool("OneHandSwordIdle", false);
		this.animator.SetBool("OneHandSwordReady", false);
		this.animator2.SetBool("OneHandSwordReady", false);
		this.animator3.SetBool("OneHandSwordReady", false);
		this.animator.SetBool("OneHandSwordRun", false);
		this.animator2.SetBool("OneHandSwordRun", false);
		this.animator3.SetBool("OneHandSwordRun", false);
		this.animator.SetBool("IdleRun", false);
		this.animator2.SetBool("IdleRun", false);
		this.animator3.SetBool("IdleRun", false);
		this.animator.SetBool("BowIdle", false);
		this.animator2.SetBool("BowIdle", false);
		this.animator3.SetBool("BowIdle", false);
		this.animator.SetBool("IdleReadyCrouch", false);
		this.animator2.SetBool("IdleReadyCrouch", false);
		this.animator3.SetBool("IdleReadyCrouch", false);
		this.animator.SetBool("CrouchWalk", false);
		this.animator2.SetBool("CrouchWalk", false);
		this.animator3.SetBool("CrouchWalk", false);
	}

	private void Update()
	{
		if (this.animator.GetFloat("Curve") > 0.1f)
		{
			if (this.animator.GetBool("BowFire"))
			{
				this.BowReady();
			}
			this.animator.SetBool("Giant2HandSlamIdle", false);
			this.animator2.SetBool("Giant2HandSlamIdle", false);
			this.animator3.SetBool("Giant2HandSlamIdle", false);
			this.animator.SetBool("GiantGrabIdle2", false);
			this.animator2.SetBool("GiantGrabIdle2", false);
			this.animator3.SetBool("GiantGrabIdle2", false);
			this.animator.SetBool("GiantGrabIdle", false);
			this.animator2.SetBool("GiantGrabIdle", false);
			this.animator3.SetBool("GiantGrabIdle", false);
			this.animator.SetBool("WateringCanWatering", false);
			this.animator2.SetBool("WateringCanWatering", false);
			this.animator3.SetBool("WateringCanWatering", false);
			this.animator.SetBool("OfficeSittingReadingPageFlip", false);
			this.animator2.SetBool("OfficeSittingReadingPageFlip", false);
			this.animator3.SetBool("OfficeSittingReadingPageFlip", false);
			this.animator.SetBool("OfficeSittingEyesRub", false);
			this.animator2.SetBool("OfficeSittingEyesRub", false);
			this.animator3.SetBool("OfficeSittingEyesRub", false);
			this.animator.SetBool("OfficeSittingHandRestFingerTap", false);
			this.animator2.SetBool("OfficeSittingHandRestFingerTap", false);
			this.animator3.SetBool("OfficeSittingHandRestFingerTap", false);
			this.animator.SetBool("OfficeSittingMouseMovement", false);
			this.animator2.SetBool("OfficeSittingMouseMovement", false);
			this.animator3.SetBool("OfficeSittingMouseMovement", false);
			this.animator.SetBool("OfficeSittingReadingCoffeeSip", false);
			this.animator2.SetBool("OfficeSittingReadingCoffeeSip", false);
			this.animator3.SetBool("OfficeSittingReadingCoffeeSip", false);
			this.animator.SetBool("VaderChoke", false);
			this.animator2.SetBool("VaderChoke", false);
			this.animator3.SetBool("VaderChoke", false);
			this.animator.SetBool("HeelClick", false);
			this.animator2.SetBool("HeelClick", false);
			this.animator3.SetBool("HeelClick", false);
			this.animator.SetBool("Yawn", false);
			this.animator2.SetBool("Yawn", false);
			this.animator3.SetBool("Yawn", false);
			this.animator.SetBool("360SpinDeath", false);
			this.animator2.SetBool("360SpinDeath", false);
			this.animator3.SetBool("360SpinDeath", false);
			this.animator.SetBool("ClimbLeft", false);
			this.animator2.SetBool("ClimbLeft", false);
			this.animator3.SetBool("ClimbLeft", false);
			this.animator.SetBool("ClimbRight", false);
			this.animator2.SetBool("ClimbRight", false);
			this.animator3.SetBool("ClimbRight", false);
			this.animator.SetBool("SkateboardKickPush", false);
			this.animator2.SetBool("SkateboardKickPush", false);
			this.animator3.SetBool("SkateboardKickPush", false);
			this.animator.SetBool("IdleStandingJump", false);
			this.animator2.SetBool("IdleStandingJump", false);
			this.animator3.SetBool("IdleStandingJump", false);
			this.animator.SetBool("IdleSlide", false);
			this.animator2.SetBool("IdleSlide", false);
			this.animator3.SetBool("IdleSlide", false);
			this.animator.SetBool("RollerBladeFrontFlip", false);
			this.animator2.SetBool("RollerBladeFrontFlip", false);
			this.animator3.SetBool("RollerBladeFrontFlip", false);
			this.animator.SetBool("RollerBladeBackFlip", false);
			this.animator2.SetBool("RollerBladeBackFlip", false);
			this.animator3.SetBool("RollerBladeBackFlip", false);
			this.animator.SetBool("RollerBladeStop", false);
			this.animator2.SetBool("RollerBladeStop", false);
			this.animator3.SetBool("RollerBladeStop", false);
			this.animator.SetBool("RollerBladeJump", false);
			this.animator2.SetBool("RollerBladeJump", false);
			this.animator3.SetBool("RollerBladeJump", false);
			this.animator.SetBool("MotorbikeSuperman", false);
			this.animator2.SetBool("MotorbikeSuperman", false);
			this.animator3.SetBool("MotorbikeSuperman", false);
			this.animator.SetBool("MotorbikeSpecialFlip", false);
			this.animator2.SetBool("MotorbikeSpecialFlip", false);
			this.animator3.SetBool("MotorbikeSpecialFlip", false);
			this.animator.SetBool("PistolLeftHandStab", false);
			this.animator2.SetBool("PistolLeftHandStab", false);
			this.animator3.SetBool("PistolLeftHandStab", false);
			this.animator.SetBool("IdleMouthWipe", false);
			this.animator2.SetBool("IdleMouthWipe", false);
			this.animator3.SetBool("IdleMouthWipe", false);
			this.animator.SetBool("IdleSpew", false);
			this.animator2.SetBool("IdleSpew", false);
			this.animator3.SetBool("IdleSpew", false);
			this.animator.SetBool("1HandSwordRollAttack", false);
			this.animator2.SetBool("1HandSwordRollAttack", false);
			this.animator3.SetBool("1HandSwordRollAttack", false);
			this.animator.SetBool("MotorbikeTurnRight", false);
			this.animator2.SetBool("MotorbikeTurnRight", false);
			this.animator3.SetBool("MotorbikeTurnRight", false);
			this.animator.SetBool("MotorbikeTurnLeft", false);
			this.animator2.SetBool("MotorbikeTurnLeft", false);
			this.animator3.SetBool("MotorbikeTurnLeft", false);
			this.animator.SetBool("MotorbikeShootLeft", false);
			this.animator2.SetBool("MotorbikeShootLeft", false);
			this.animator3.SetBool("MotorbikeShootLeft", false);
			this.animator.SetBool("MotorbikeShootRight", false);
			this.animator2.SetBool("MotorbikeShootRight", false);
			this.animator3.SetBool("MotorbikeShootRight", false);
			this.animator.SetBool("MotorbikeShootFwd", false);
			this.animator2.SetBool("MotorbikeShootFwd", false);
			this.animator3.SetBool("MotorbikeShootFwd", false);
			this.animator.SetBool("MotorbikeShootBack", false);
			this.animator2.SetBool("MotorbikeShootBack", false);
			this.animator3.SetBool("MotorbikeShootBack", false);
			this.animator.SetBool("MotorbikeLassoRight", false);
			this.animator2.SetBool("MotorbikeLassoRight", false);
			this.animator3.SetBool("MotorbikeLassoRight", false);
			this.animator.SetBool("MotorbikeLassoLeft", false);
			this.animator2.SetBool("MotorbikeLassoLeft", false);
			this.animator3.SetBool("MotorbikeLassoLeft", false);
			this.animator.SetBool("MotorbikeLassoBack", false);
			this.animator2.SetBool("MotorbikeLassoBack", false);
			this.animator3.SetBool("MotorbikeLassoBack", false);
			this.animator.SetBool("MotorbikeLassoFwd", false);
			this.animator2.SetBool("MotorbikeLassoFwd", false);
			this.animator3.SetBool("MotorbikeLassoFwd", false);
			this.animator.SetBool("MotorbikeBackwardSittingCheer", false);
			this.animator2.SetBool("MotorbikeBackwardSittingCheer", false);
			this.animator3.SetBool("MotorbikeBackwardSittingCheer", false);
			this.animator.SetBool("WeaponReadyFire", false);
			this.animator2.SetBool("WeaponReadyFire", false);
			this.animator3.SetBool("WeaponReadyFire", false);
			this.animator.SetBool("ShotgunReadyFire", false);
			this.animator2.SetBool("ShotgunReadyFire", false);
			this.animator3.SetBool("ShotgunReadyFire", false);
			this.animator.SetBool("1HandSwordChargeUp", false);
			this.animator2.SetBool("1HandSwordChargeUp", false);
			this.animator3.SetBool("1HandSwordChargeUp", false);
			this.animator.SetBool("1HandSwordChargeSwipe", false);
			this.animator2.SetBool("1HandSwordChargeSwipe", false);
			this.animator3.SetBool("1HandSwordChargeSwipe", false);
			this.animator.SetBool("1HandSwordChargeHeavyBash", false);
			this.animator2.SetBool("1HandSwordChargeHeavyBash", false);
			this.animator3.SetBool("1HandSwordChargeHeavyBash", false);
			this.animator.SetBool("1HandSwordShieldBash", false);
			this.animator2.SetBool("1HandSwordShieldBash", false);
			this.animator3.SetBool("1HandSwordShieldBash", false);
			this.animator.SetBool("Crouch180", false);
			this.animator2.SetBool("Crouch180", false);
			this.animator3.SetBool("Crouch180", false);
			this.animator.SetBool("WizardNeoBlock", false);
			this.animator2.SetBool("WizardNeoBlock", false);
			this.animator3.SetBool("WizardNeoBlock", false);
			this.animator.SetBool("WizardEyeBeam", false);
			this.animator2.SetBool("WizardEyeBeam", false);
			this.animator3.SetBool("WizardEyeBeam", false);
			this.animator.SetBool("ShotgunFire", false);
			this.animator2.SetBool("ShotgunFire", false);
			this.animator3.SetBool("ShotgunFire", false);
			this.animator.SetBool("IdleDodgeLeft", false);
			this.animator2.SetBool("IdleDodgeLeft", false);
			this.animator3.SetBool("IdleDodgeLeft", false);
			this.animator.SetBool("IdleDodgeRight", false);
			this.animator2.SetBool("IdleDodgeRight", false);
			this.animator3.SetBool("IdleDodgeRight", false);
			this.animator.SetBool("RunDive", false);
			this.animator2.SetBool("RunDive", false);
			this.animator3.SetBool("RunDive", false);
			this.animator.SetBool("RunJump", false);
			this.animator2.SetBool("RunJump", false);
			this.animator3.SetBool("RunJump", false);
			this.animator.SetBool("Cowboy1HandDraw", false);
			this.animator2.SetBool("Cowboy1HandDraw", false);
			this.animator3.SetBool("Cowboy1HandDraw", false);
			this.animator.SetBool("WeaponReload", false);
			this.animator2.SetBool("WeaponReload", false);
			this.animator3.SetBool("WeaponReload", false);
			this.animator.SetBool("WeaponFire", false);
			this.animator2.SetBool("WeaponFire", false);
			this.animator3.SetBool("WeaponFire", false);
			this.animator.SetBool("RHandPunch", false);
			this.animator2.SetBool("RHandPunch", false);
			this.animator3.SetBool("RHandPunch", false);
			this.animator.SetBool("LHandPunch", false);
			this.animator2.SetBool("LHandPunch", false);
			this.animator3.SetBool("LHandPunch", false);
			this.animator.SetBool("FaceHit", false);
			this.animator2.SetBool("FaceHit", false);
			this.animator3.SetBool("FaceHit", false);
			this.animator.SetBool("FrontKick", false);
			this.animator2.SetBool("FrontKick", false);
			this.animator3.SetBool("FrontKick", false);
			this.animator.SetBool("IdleCheer", false);
			this.animator2.SetBool("IdleCheer", false);
			this.animator3.SetBool("IdleCheer", false);
			this.animator.SetBool("ComeHere", false);
			this.animator2.SetBool("ComeHere", false);
			this.animator3.SetBool("ComeHere", false);
			this.animator.SetBool("IdleKeepBack", false);
			this.animator2.SetBool("IdleKeepBack", false);
			this.animator3.SetBool("IdleKeepBack", false);
			this.animator.SetBool("IdleReadyLook", false);
			this.animator2.SetBool("IdleReadyLook", false);
			this.animator3.SetBool("IdleReadyLook", false);
			this.animator.SetBool("IdleSad", false);
			this.animator2.SetBool("IdleSad", false);
			this.animator3.SetBool("IdleSad", false);
			this.animator.SetBool("Wizard1HandThrow", false);
			this.animator2.SetBool("Wizard1HandThrow", false);
			this.animator3.SetBool("Wizard1HandThrow", false);
			this.animator.SetBool("Wizard2HandThrow", false);
			this.animator2.SetBool("Wizard2HandThrow", false);
			this.animator3.SetBool("Wizard2HandThrow", false);
			this.animator.SetBool("WizardBlock", false);
			this.animator2.SetBool("WizardBlock", false);
			this.animator3.SetBool("WizardBlock", false);
			this.animator.SetBool("WizardOverhead", false);
			this.animator2.SetBool("WizardOverhead", false);
			this.animator3.SetBool("WizardOverhead", false);
			this.animator.SetBool("WizardPowerUp", false);
			this.animator2.SetBool("WizardPowerUp", false);
			this.animator3.SetBool("WizardPowerUp", false);
			this.animator.SetBool("PistolFire", false);
			this.animator2.SetBool("PistolFire", false);
			this.animator3.SetBool("PistolFire", false);
			this.animator.SetBool("PistolReload", false);
			this.animator2.SetBool("PistolReload", false);
			this.animator3.SetBool("PistolReload", false);
			this.animator.SetBool("OneHandSwordSwing", false);
			this.animator2.SetBool("OneHandSwordSwing", false);
			this.animator3.SetBool("OneHandSwordSwing", false);
			this.animator.SetBool("OneHandSwordBackSwing", false);
			this.animator2.SetBool("OneHandSwordBackSwing", false);
			this.animator3.SetBool("OneHandSwordBackSwing", false);
			this.animator.SetBool("OneHandSwordJab", false);
			this.animator2.SetBool("OneHandSwordJab", false);
			this.animator3.SetBool("OneHandSwordJab", false);
			this.animator.SetBool("OneHandSwordBlock", false);
			this.animator2.SetBool("OneHandSwordBlock", false);
			this.animator3.SetBool("OneHandSwordBlock", false);
			this.animator.SetBool("IdleDie", false);
			this.animator2.SetBool("IdleDie", false);
			this.animator3.SetBool("IdleDie", false);
			this.animator.SetBool("IdleTurns", false);
			this.animator2.SetBool("IdleTurns", false);
			this.animator3.SetBool("IdleTurns", false);
			this.animator.SetBool("ShotgunReloadChamber", false);
			this.animator2.SetBool("ShotgunReloadChamber", false);
			this.animator3.SetBool("ShotgunReloadChamber", false);
			this.animator.SetBool("NadeThrow", false);
			this.animator2.SetBool("NadeThrow", false);
			this.animator3.SetBool("NadeThrow", false);
			this.animator.SetBool("Idle180", false);
			this.animator2.SetBool("Idle180", false);
			this.animator3.SetBool("Idle180", false);
			this.animator.SetBool("IdleButtonPress", false);
			this.animator2.SetBool("IdleButtonPress", false);
			this.animator3.SetBool("IdleButtonPress", false);
			this.animator.SetBool("IdleTyping", false);
			this.animator2.SetBool("IdleTyping", false);
			this.animator3.SetBool("IdleTyping", false);
		}
	}

	public Animator animator;

	public Animator animator2;

	public Animator animator3;

	public Vector2 scrollPosition = Vector2.zero;

	public Vector2 scrollPos2 = Vector2.zero;

	public bool idleStandbool = true;

	public bool idleReadybool;

	public bool idleMonsterbool;

	public bool idleFightbool;

	public bool weaponStandbool;

	public bool pistolReadybool;

	public bool weaponRun;

	public bool oneHandSwordIdle;

	public bool bowIdle;

	public bool motorbikeIdle;

	public bool rollerBlade;

	public bool skateboard;

	public bool climbing;

	public bool office;

	public bool swim;

	public bool wand;

	public bool cards;

	public bool breakdance;

	public bool katana;

	public bool soccer;

	public bool giant;

	public bool zombie;

	public bool iceHockey;

	public float LHandWeight;

	public Transform LHandPos1;

	public Transform LHandPos2;

	public Transform LHandPos3;
}
