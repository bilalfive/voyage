using System;
using System.Collections;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class garage : MonoBehaviour
{
	private void Awake()
	{
		this.ShaderParameter = "_Color";
	}

	private void Start()
	{
		if (UnityEngine.Random.Range(0, 10) > 3 && GameObject.Find("ExiAppodeal"))
		{
			ExiAppoDeal exiAppoDeal = (ExiAppoDeal)GameObject.Find("ExiAppodeal").GetComponent(typeof(ExiAppoDeal));
			if (UnityEngine.Random.Range(0, 10) > 2)
			{
				exiAppoDeal.ShowSkippable();
			}
			else
			{
				exiAppoDeal.ShowNonSkippable();
			}
		}
		this.gameCompleted = (PlayerPrefs.GetInt("GameCompleted", 0) == 1);
		this.lang = PlayerPrefs.GetString("Lang", "EN");
		this.lev = PlayerPrefs.GetInt("Level", 1);
		this.cam = GameObject.Find("Cam").transform;
		this.CarStartPos = GameObject.Find("CarPos").transform;
		this.AccelForce = PlayerPrefs.GetFloat("AccelForce", 0.5f);
		this.SelCar = ObscuredPrefs.GetInt("SelCar", 3);
		this.M5Opened = ObscuredPrefs.GetBool("M5Opened", false);
		this.KamazOpened = true;
		this.WtccOpened = ObscuredPrefs.GetBool("WtccOpened", false);
		this.LoadPlayerCar();
		VoyageSettings voyageSettings = (VoyageSettings)GameObject.Find("VoyageSettings").GetComponent(typeof(VoyageSettings));
		voyageSettings.UpdateSettings();
	}

	private void UpdateCamera()
	{
		this.camPos = GameObject.Find("CamRotator").transform;
		this.CamPivot = GameObject.Find("CamPivot").transform;
	}

	private void Update()
	{
		if (UnityEngine.Input.GetKey(KeyCode.W))
		{
			this.dy += 1f;
		}
		if (UnityEngine.Input.GetKey(KeyCode.S))
		{
			this.dy -= 1f;
		}
		if (UnityEngine.Input.GetKey(KeyCode.A))
		{
			this.dx -= 1f;
		}
		if (UnityEngine.Input.GetKey(KeyCode.D))
		{
			this.dx += 1f;
		}
		foreach (Touch touch in Input.touches)
		{
			if (Mathf.Abs(this.dx) < Mathf.Abs(touch.deltaPosition.x))
			{
				this.dx = touch.deltaPosition.x;
			}
			if (Mathf.Abs(this.dy) < Mathf.Abs(touch.deltaPosition.y))
			{
				this.dy = touch.deltaPosition.y;
			}
		}
		if (Mathf.Abs(this.dx) < 0.001f)
		{
			this.CamPivot.Rotate(0f, 3f * Time.deltaTime, 0f, Space.World);
		}
		else
		{
			this.CamPivot.Rotate(0f, 7f * this.dx * Time.deltaTime, 0f, Space.World);
		}
		this.y = this.camPos.position.y;
		if (this.dy < 0f && this.y < 4f)
		{
			this.CamPivot.Rotate(-7f * this.dy * Time.deltaTime, 0f, 0f, Space.Self);
		}
		if (this.dy > 0f && this.y > 1.2f)
		{
			this.CamPivot.Rotate(-7f * this.dy * Time.deltaTime, 0f, 0f, Space.Self);
		}
		this.SetCamPos();
		this.dx *= 1f - Time.deltaTime * 2f;
		this.dy *= 1f - Time.deltaTime * 2f;
		if (this.CarName == "M5" && !this.M5Opened)
		{
			if (this.needShowCarParams)
			{
				this.ShowPlayerCarParams();
			}
		}
		else if (this.CarName == "Xray")
		{
			if (this.needShowCarParams)
			{
				this.ShowPlayerCarParams();
			}
		}
		else if (this.needShowCarParams && this.u.loaded)
		{
			this.ShowPlayerCarParams();
		}
	}

	private void ShowPlayerCarParams()
	{
		bool flag = this.CarName == "M5" && !this.M5Opened;
		if (this.CarName == "Xray")
		{
			flag = true;
		}
		Drivetrain drivetrain = (Drivetrain)this.car.GetComponent(typeof(Drivetrain));
		if (!flag)
		{
			if (this.lang == "EN")
			{
				this.engine_power.text = string.Concat(new object[]
				{
					this.u.powa,
					" hp at ",
					this.u.powa_rpm,
					" rpm"
				});
				this.engine_torque.text = string.Concat(new object[]
				{
					this.u.moment,
					" NM at",
					this.u.moment_rpm,
					" rpm"
				});
				if (this.u.DynoMaxPower < 2)
				{
					this.engine_power_dyno.text = "Not measured";
					this.engine_torque_dyno.text = "Not measured";
				}
				else
				{
					this.engine_power_dyno.text = string.Concat(new object[]
					{
						this.u.DynoMaxPower,
						"hp at ",
						this.u.DynoMaxPowerRPM,
						" rpm"
					});
					this.engine_torque_dyno.text = string.Concat(new object[]
					{
						this.u.DynoMaxTorque,
						"NM at",
						this.u.DynoMaxTorqueRPM,
						" rpm"
					});
				}
				if (this.car.GetComponent(typeof(ExiCarDecription)) != null)
				{
					ExiCarDecription exiCarDecription = (ExiCarDecription)this.car.GetComponent(typeof(ExiCarDecription));
					this.weight_label.text = "WEIGHT: " + exiCarDecription.mass.ToString() + " kg";
				}
				else
				{
					this.weight_label.text = "WEIGHT: " + this.car.GetComponent<Rigidbody>().mass.ToString() + " kg";
				}
				if (drivetrain.transmission == Drivetrain.Transmissions.FWD)
				{
					this.drive_label.text = "DRIVE: Front-wheel";
				}
				if (drivetrain.transmission == Drivetrain.Transmissions.RWD)
				{
					this.drive_label.text = "DRIVE: Rear-wheele";
				}
				if (drivetrain.transmission == Drivetrain.Transmissions.AWD)
				{
					this.drive_label.text = "DRIVE: All-wheel";
				}
			}
			else
			{
				this.engine_power.text = string.Concat(new object[]
				{
					this.u.powa,
					" л.с. при ",
					this.u.powa_rpm,
					" об/мин"
				});
				this.engine_torque.text = string.Concat(new object[]
				{
					this.u.moment,
					" НМ при ",
					this.u.moment_rpm,
					" об/мин"
				});
				if (this.u.DynoMaxPower < 2)
				{
					this.engine_power_dyno.text = "Не измерялось";
					this.engine_torque_dyno.text = "Не измерялось";
				}
				else
				{
					this.engine_power_dyno.text = string.Concat(new object[]
					{
						this.u.DynoMaxPower,
						"л.с. при ",
						this.u.DynoMaxPowerRPM,
						" об/мин"
					});
					this.engine_torque_dyno.text = string.Concat(new object[]
					{
						this.u.DynoMaxTorque,
						"НМ при ",
						this.u.DynoMaxTorqueRPM,
						" об/мин"
					});
				}
				if (this.car.GetComponent(typeof(ExiCarDecription)) != null)
				{
					ExiCarDecription exiCarDecription2 = (ExiCarDecription)this.car.GetComponent(typeof(ExiCarDecription));
					this.weight_label.text = "ВЕС: " + exiCarDecription2.mass.ToString() + " кг";
				}
				else
				{
					this.weight_label.text = "ВЕС: " + this.car.GetComponent<Rigidbody>().mass.ToString() + " кг";
				}
				if (drivetrain.transmission == Drivetrain.Transmissions.FWD)
				{
					this.drive_label.text = "ПРИВОД: передний";
				}
				if (drivetrain.transmission == Drivetrain.Transmissions.RWD)
				{
					this.drive_label.text = "ПРИВОД: задний";
				}
				if (drivetrain.transmission == Drivetrain.Transmissions.AWD)
				{
					this.drive_label.text = "ПРИВОД: полный";
				}
			}
			this.specs_label.text = this.u.list;
		}
		if (flag)
		{
			if (this.lang == "EN")
			{
				this.engine_power.text = "unknown";
				this.engine_torque.text = "unknown";
				this.engine_power_dyno.text = "unknown";
				this.engine_torque_dyno.text = "unknown";
				this.weight_label.text = "WEIGHT: unknown";
				this.drive_label.text = "DRIVE: unknown";
				this.specs_label.text = "Unknown";
			}
			else
			{
				this.engine_power.text = "неизвестно";
				this.engine_torque.text = "неизвестно";
				this.engine_power_dyno.text = "неизвестно";
				this.engine_torque_dyno.text = "неизвестно";
				this.weight_label.text = "ВЕС: неизвестно";
				this.drive_label.text = "ПРИВОД: неизвестно";
				this.specs_label.text = "Неизвестно";
			}
		}
		this.needShowCarParams = false;
	}

	private void LoadPlayerCar()
	{
		this.CarName = ObscuredPrefs.GetString("CarName", "Gelik");
		if (this.car)
		{
			UnityEngine.Object.DestroyImmediate(this.car);
		}
		if (this.CarName == "M5" && !this.M5Opened)
		{
			this.car = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("M5Closed", typeof(GameObject)));
			this.car.transform.position = GameObject.Find("CarPos").transform.position - Vector3.up;
			this.car.transform.rotation = GameObject.Find("CarPos").transform.rotation;
			this.needShowCarParams = true;
		}
		else if (this.CarName == "Xray")
		{
			this.car = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Xray", typeof(GameObject)));
			this.car.transform.position = GameObject.Find("CarPos").transform.position - Vector3.up;
			this.car.transform.rotation = GameObject.Find("CarPos").transform.rotation;
			this.needShowCarParams = true;
		}
		else
		{
			this.car = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(this.CarName, typeof(GameObject)));
			this.car.transform.position = GameObject.Find("CarPos").transform.position;
			this.car.transform.rotation = GameObject.Find("CarPos").transform.rotation;
			AxisCarController axisCarController = (AxisCarController)this.car.GetComponent(typeof(AxisCarController));
			axisCarController.Init();
			axisCarController.NeedSwitchView = true;
			this.Accel_controller.value = this.AccelForce;
			this.u = (Upgradable)GameObject.Find("Upgradable").GetComponent(typeof(Upgradable));
			this.needShowCarParams = true;
			this.UpdateCarLightFromTime();
			this.picker.GetColor();
		}
		this.UpdateCamera();
	}

	private void SetCamPos()
	{
		this.y = this.camPos.position.y;
		if (this.y < -1.3f)
		{
			this.y = -1.3f;
		}
		if (this.y > 2f)
		{
			this.y = 2f;
		}
		this.cam.position = new Vector3(this.camPos.position.x, this.y, this.camPos.position.z);
		this.cam.transform.forward = this.CamPivot.position - this.cam.position;
	}

	public void ButonClick(string command)
	{
		if (command.Contains("screenshot"))
		{
			base.StartCoroutine(this.TakeAndUploadScreenshot());
		}
		if (command.Contains("Decals:"))
		{
			if (command.Substring(7) == "custom")
			{
				this.LoadAndSaveDecalsFromGallery();
			}
			else
			{
				CarDecals carDecals = (CarDecals)this.car.GetComponent(typeof(CarDecals));
				if (carDecals)
				{
					carDecals.SetDecal(command.Substring(7));
				}
			}
		}
		if (command == "Switch color panel")
		{
			this.Color_panel_opened = !this.Color_panel_opened;
			foreach (UISprite uisprite in this.SwitchArrows)
			{
				if (this.Color_panel_opened)
				{
					uisprite.flip = UISprite.Flip.Nothing;
				}
				else
				{
					uisprite.flip = UISprite.Flip.Horizontally;
				}
			}
			this.color_panel.gameObject.SetActive(this.Color_panel_opened);
			this.switchDecalPanel.gameObject.SetActive(!this.Color_panel_opened);
		}
		if (command == "Switch decal panel")
		{
			this.Decal_panel_opened = !this.Decal_panel_opened;
			foreach (UISprite uisprite2 in this.SwitchArrows2)
			{
				if (this.Decal_panel_opened)
				{
					uisprite2.flip = UISprite.Flip.Nothing;
				}
				else
				{
					uisprite2.flip = UISprite.Flip.Horizontally;
				}
			}
			this.decal_panel.gameObject.SetActive(this.Decal_panel_opened);
			this.switchColorPanel.gameObject.SetActive(!this.Decal_panel_opened);
		}
		if (command == "ColorOption1")
		{
			this.SetColorOption(true, false, false, false, false, false);
			this.ShaderParameter = "_Color";
			this.picker.GetColor();
		}
		if (command == "ColorOption2")
		{
			this.SetColorOption(false, true, false, false, false, false);
			this.ShaderParameter = "_SpecColor";
			this.picker.GetColor();
		}
		if (command == "ColorOption3")
		{
			this.SetColorOption(false, false, true, false, false, false);
			this.ShaderParameter = "_ReflectColor";
			this.picker.GetColor();
		}
		if (command == "ColorOption4")
		{
			this.SetColorOption(false, false, false, true, false, false);
			this.ShaderParameter = "_HighlightColor";
			this.picker.GetColor();
		}
		if (command == "ColorOption5")
		{
			this.SetColorOption(false, false, false, false, true, false);
			this.ShaderParameter = "_HighlightColor2";
			this.picker.GetColor();
		}
		if (command == "ColorOption6")
		{
			this.SetColorOption(false, false, false, false, false, true);
			this.ShaderParameter = "_HighlightColor3";
			this.picker.GetColor();
		}
		if (command == "SideDecal")
		{
			this.SetDecalOption(true, false, false, false);
			CarDecals carDecals2 = (CarDecals)this.car.GetComponent(typeof(CarDecals));
			this.decalColor1.color = carDecals2.GetColor1A1("sides");
			this.decalColor2.color = carDecals2.GetColor2A1("sides");
			this.decal_place = "sides";
		}
		if (command == "TopDecal")
		{
			this.SetDecalOption(false, true, false, false);
			CarDecals carDecals3 = (CarDecals)this.car.GetComponent(typeof(CarDecals));
			this.decalColor1.color = carDecals3.GetColor1A1("top");
			this.decalColor2.color = carDecals3.GetColor2A1("top");
			this.decal_place = "top";
		}
		if (command == "FrontDecal")
		{
			this.SetDecalOption(false, false, false, true);
			CarDecals carDecals4 = (CarDecals)this.car.GetComponent(typeof(CarDecals));
			this.decalColor1.color = carDecals4.GetColor1A1("front");
			this.decalColor2.color = carDecals4.GetColor2A1("front");
			this.decal_place = "front";
		}
		if (command == "BackDecal")
		{
			this.SetDecalOption(false, false, true, false);
			CarDecals carDecals5 = (CarDecals)this.car.GetComponent(typeof(CarDecals));
			this.decalColor1.color = carDecals5.GetColor1A1("back");
			this.decalColor2.color = carDecals5.GetColor2A1("back");
			this.decal_place = "back";
		}
		if (command == "decalColor1")
		{
			this.decalColor1Sq.color = Color.red;
			this.decalColor2Sq.color = Color.black;
			this.decal_color = "decalColor1";
			this.picker.GetDecalColor1();
		}
		if (command == "decalColor2")
		{
			this.decalColor1Sq.color = Color.black;
			this.decalColor2Sq.color = Color.red;
			this.decal_color = "decalColor2";
			this.picker.GetDecalColor2();
		}
		if (command == "ShareDecalColors")
		{
			string text = this.decal_place;
			CarDecals carDecals6 = (CarDecals)this.car.GetComponent(typeof(CarDecals));
			carDecals6.SaveColorProperty("top", "HighlightColor1", this.decalColor1.color);
			carDecals6.SaveColorProperty("top", "HighlightColor2", this.decalColor2.color);
			carDecals6.SaveColorProperty("sides", "HighlightColor1", this.decalColor1.color);
			carDecals6.SaveColorProperty("sides", "HighlightColor2", this.decalColor2.color);
			carDecals6.SaveColorProperty("front", "HighlightColor1", this.decalColor1.color);
			carDecals6.SaveColorProperty("front", "HighlightColor2", this.decalColor2.color);
			carDecals6.SaveColorProperty("back", "HighlightColor1", this.decalColor1.color);
			carDecals6.SaveColorProperty("back", "HighlightColor2", this.decalColor2.color);
			this.decal_place = text;
		}
		if (command == "XPos+")
		{
			CarDecals carDecals7 = (CarDecals)this.car.GetComponent(typeof(CarDecals));
			carDecals7.ChangeFloatProperty(this.decal_place, "XPos", 0.05f);
		}
		if (command == "XPos-")
		{
			CarDecals carDecals8 = (CarDecals)this.car.GetComponent(typeof(CarDecals));
			carDecals8.ChangeFloatProperty(this.decal_place, "XPos", -0.05f);
		}
		if (command == "YPos+")
		{
			CarDecals carDecals9 = (CarDecals)this.car.GetComponent(typeof(CarDecals));
			carDecals9.ChangeFloatProperty(this.decal_place, "YPos", 0.05f);
		}
		if (command == "YPos-")
		{
			CarDecals carDecals10 = (CarDecals)this.car.GetComponent(typeof(CarDecals));
			carDecals10.ChangeFloatProperty(this.decal_place, "YPos", -0.05f);
		}
		if (command == "XScale+")
		{
			CarDecals carDecals11 = (CarDecals)this.car.GetComponent(typeof(CarDecals));
			carDecals11.ChangeFloatProperty(this.decal_place, "XScale", 0.05f);
		}
		if (command == "XScale-")
		{
			CarDecals carDecals12 = (CarDecals)this.car.GetComponent(typeof(CarDecals));
			carDecals12.ChangeFloatProperty(this.decal_place, "XScale", -0.05f);
		}
		if (command == "YScale+")
		{
			CarDecals carDecals13 = (CarDecals)this.car.GetComponent(typeof(CarDecals));
			carDecals13.ChangeFloatProperty(this.decal_place, "YScale", 0.05f);
		}
		if (command == "YScale-")
		{
			CarDecals carDecals14 = (CarDecals)this.car.GetComponent(typeof(CarDecals));
			carDecals14.ChangeFloatProperty(this.decal_place, "YScale", -0.05f);
		}
		if (command.Contains("Shader:"))
		{
			this.SetMaterialToCar(command.Substring(7));
			this.picker.GetColor();
		}
		if (command == "start")
		{
			if (this.CarName == "M5" && !this.M5Opened)
			{
				this.SwitchMode(garage.GarageMode.SelectOtherCarM5);
			}
			else if (this.CarName == "Xray")
			{
				this.SwitchMode(garage.GarageMode.SelectOtherCarKamaz);
			}
			else if (this.CarName == "VestaWtcc" && !this.WtccOpened)
			{
				this.SwitchMode(garage.GarageMode.SelectOtherCarWTCC);
			}
			else if (this.CarName == "Kamaz" && !this.KamazOpened)
			{
				this.SwitchMode(garage.GarageMode.SelectOtherCarKamaz);
			}
			else
			{
				FaderNGUI faderNGUI = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
				faderNGUI.FadeOut("map");
			}
		}
		if (command == "tester")
		{
			FaderNGUI faderNGUI2 = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
			faderNGUI2.FadeOut("factory");
		}
		if (command == "cars")
		{
			this.SwitchMode(garage.GarageMode.CarSelect);
			this.picker.GetColor();
		}
		if (command == "options")
		{
			this.SwitchMode(garage.GarageMode.Options);
		}
		if (command == "leaders")
		{
			FaderNGUI faderNGUI3 = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
			faderNGUI3.FadeOut("lb100kmh");
		}
		if (command == "console")
		{
			this.SwitchMode(garage.GarageMode.Console);
		}
		if (command == "back")
		{
			this.SwitchMode(garage.GarageMode.Menu);
		}
		if (command == "exit")
		{
			if (this.mode == garage.GarageMode.Console)
			{
				this.SwitchMode(garage.GarageMode.Menu);
			}
			else
			{
				FaderNGUI faderNGUI4 = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
				faderNGUI4.FadeOut("Quit");
			}
		}
		if (command == "polygon")
		{
			if (this.CarName == "M5" && !this.M5Opened)
			{
				this.SwitchMode(garage.GarageMode.SelectOtherCarM5);
			}
			else if (this.CarName == "Xray")
			{
				this.SwitchMode(garage.GarageMode.SelectOtherCarKamaz);
			}
			else if (this.CarName == "VestaWtcc" && !this.WtccOpened)
			{
				this.SwitchMode(garage.GarageMode.SelectOtherCarWTCC);
			}
			else if (this.CarName == "Kamaz" && !this.KamazOpened)
			{
				this.SwitchMode(garage.GarageMode.SelectOtherCarKamaz);
			}
			else
			{
				FaderNGUI faderNGUI5 = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
				faderNGUI5.FadeOut("polygon");
			}
		}
		if (command == "car-")
		{
			this.SelCar--;
			if (this.SelCar < 0)
			{
				this.SelCar = this.CarNames.GetUpperBound(0);
			}
			ObscuredPrefs.SetString("CarName", this.CarNames[this.SelCar]);
			ObscuredPrefs.SetInt("SelCar", this.SelCar);
			this.LoadPlayerCar();
		}
		if (command == "car+")
		{
			this.SelCar++;
			if (this.SelCar > this.CarNames.GetUpperBound(0))
			{
				this.SelCar = 0;
			}
			ObscuredPrefs.SetString("CarName", this.CarNames[this.SelCar]);
			ObscuredPrefs.SetInt("SelCar", this.SelCar);
			this.LoadPlayerCar();
		}
		if (command == "dynostand")
		{
			if (this.CarName == "M5" && !this.M5Opened)
			{
				this.SwitchMode(garage.GarageMode.SelectOtherCarM5);
			}
			else if (this.CarName == "Xray")
			{
				this.SwitchMode(garage.GarageMode.SelectOtherCarKamaz);
			}
			else if (this.CarName == "VestaWtcc" && !this.WtccOpened)
			{
				this.SwitchMode(garage.GarageMode.SelectOtherCarWTCC);
			}
			else if (!(this.CarName == "Zil"))
			{
				if (!(this.CarName == "Kamaz"))
				{
					FaderNGUI faderNGUI6 = (FaderNGUI)GameObject.Find("Fader").GetComponent(typeof(FaderNGUI));
					faderNGUI6.FadeOut("dynamometer");
				}
			}
		}
		if (command == "VK")
		{
			Application.OpenURL("http://vk.com/voyage4");
		}
		if (command == "Youtube")
		{
			Application.OpenURL("https://www.youtube.com/user/ExistageOfficial");
		}
		if (command == "existage")
		{
			Application.OpenURL("http://www.existage.com");
		}
		if (command == "twitter")
		{
			Application.OpenURL("https://twitter.com/existage");
		}
	}

	private void SwitchMode(garage.GarageMode newMode)
	{
		if (this.mode != newMode)
		{
			switch (newMode)
			{
			case garage.GarageMode.Menu:
				this.SetGUIConfig(true, true, false, false, false, false, false, false, false, false, false);
				break;
			case garage.GarageMode.Options:
				this.SetGUIConfig(false, false, false, false, true, false, false, false, false, false, false);
				break;
			case garage.GarageMode.CarSelect:
				this.SetGUIConfig(false, false, false, true, false, false, false, false, false, false, false);
				break;
			case garage.GarageMode.Console:
				this.SetGUIConfig(false, false, false, false, false, false, false, true, false, false, false);
				break;
			case garage.GarageMode.SelectOtherCarM5:
				this.SetGUIConfig(false, false, false, false, false, false, false, false, true, false, false);
				break;
			case garage.GarageMode.SelectOtherCarWTCC:
				this.SetGUIConfig(false, false, false, false, false, false, false, false, false, true, false);
				break;
			case garage.GarageMode.SelectOtherCarKamaz:
				this.SetGUIConfig(false, false, false, false, false, false, false, false, false, false, true);
				break;
			}
			this.mode = newMode;
			this.trLbSteer.gameObject.SetActive(this.mode == garage.GarageMode.Menu);
		}
	}

	private void SetGUIConfig(bool bCaption, bool bMenu, bool bMap, bool bCarSpecs, bool bOptionsPnl, bool bBack, bool bLeadersPanel, bool bConsole, bool bMessageM5, bool bMessageWtcc, bool bMessageKamaz)
	{
		this.trCaption.gameObject.SetActive(bCaption);
		this.trMenu.gameObject.SetActive(bMenu);
		this.trCarLabels.gameObject.SetActive(bCarSpecs);
		this.trOptionsPnl.gameObject.SetActive(bOptionsPnl);
		this.trBackButton.gameObject.SetActive(bBack);
		this.trConsole.gameObject.SetActive(bConsole);
		this.trMessage.gameObject.SetActive(bMessageM5);
		this.trMessageVesta.gameObject.SetActive(bMessageWtcc);
		this.trMessageKamaz.gameObject.SetActive(bMessageKamaz);
	}

	public void UpdateCarLightFromTime()
	{
		TOD_Sky tod_Sky = (TOD_Sky)GameObject.Find("Sky").GetComponent(typeof(TOD_Sky));
		bool flag = tod_Sky.Cycle.Hour < 7f || tod_Sky.Cycle.Hour > 17f;
		AxisCarController axisCarController = (AxisCarController)this.car.GetComponent(typeof(AxisCarController));
		axisCarController.SetCarLight(flag, flag, false);
		BodyColors bodyColors = (BodyColors)this.car.GetComponent(typeof(BodyColors));
	}

	private void SetMaterialToCar(string materialName)
	{
		UnityEngine.Debug.Log(materialName);
		BodyColors bodyColors = (BodyColors)this.car.GetComponent(typeof(BodyColors));
		if (bodyColors)
		{
			bodyColors.SetMaterialFromFile(materialName);
		}
	}

	private void SetColorOption(bool o1, bool o2, bool o3, bool o4, bool o5, bool o6)
	{
		this.color_option1.gameObject.SetActive(o1);
		this.color_option2.gameObject.SetActive(o2);
		this.color_option3.gameObject.SetActive(o3);
		this.color_option4.gameObject.SetActive(o4);
		this.color_option5.gameObject.SetActive(o5);
		this.color_option6.gameObject.SetActive(o6);
	}

	private void SetDecalOption(bool o1, bool o2, bool o3, bool o4)
	{
		this.decal_option1.gameObject.SetActive(o1);
		this.decal_option2.gameObject.SetActive(o2);
		this.decal_option3.gameObject.SetActive(o3);
		this.decal_option4.gameObject.SetActive(o4);
	}

	public void ShowDecalColors()
	{
		CarDecals carDecals = (CarDecals)this.car.GetComponent(typeof(CarDecals));
		this.decalColor1.color = carDecals.GetColor1A1(this.decal_place);
		this.decalColor2.color = carDecals.GetColor2A1(this.decal_place);
	}

	private IEnumerator TakeAndUploadScreenshot()
	{
		GameObject ui = GameObject.Find("UI Root");
		ui.SetActive(false);
		yield return new WaitForEndOfFrame();
		int width = Screen.width;
		int height = Screen.height;
		Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
		tex.ReadPixels(new Rect(0f, 0f, (float)width, (float)height), 0, 0);
		tex.Apply();
		float i = 100f / ((float)height * 1f);
		int h = 100;
		int w = Mathf.RoundToInt((float)width * i);
		Texture2D s_tex = this.ScaleTexture(tex, w, h);
		UnityEngine.Object.Destroy(tex);
		byte[] bytes = s_tex.EncodeToJPG(70);
		UnityEngine.Object.Destroy(s_tex);
		ExiServer server = GameObject.Find("HSController").GetComponent<ExiServer>();
		base.StartCoroutine(server.PostImage(bytes, garage.GetUniqueIdentifier()));
		ui.SetActive(true);
		yield break;
	}

	private Texture2D ScaleTexture(Texture2D source, int targetWidth, int targetHeight)
	{
		Texture2D texture2D = new Texture2D(targetWidth, targetHeight, source.format, false);
		float num = 1f / (float)targetWidth;
		float num2 = 1f / (float)targetHeight;
		for (int i = 0; i < texture2D.height; i++)
		{
			for (int j = 0; j < texture2D.width; j++)
			{
				Color pixelBilinear = source.GetPixelBilinear((float)j / (float)texture2D.width, (float)i / (float)texture2D.height);
				texture2D.SetPixel(j, i, pixelBilinear);
			}
		}
		texture2D.Apply();
		return texture2D;
	}

	public static string GetUniqueIdentifier()
	{
		return (SystemInfo.deviceModel + SystemInfo.deviceName + SystemInfo.graphicsDeviceName + SystemInfo.deviceUniqueIdentifier).Replace("&", string.Empty).Replace(" ", string.Empty);
	}

	public void LoadAndSaveDecalsFromGallery()
	{
		if (NativeGallery.IsMediaPickerBusy())
		{
			return;
		}
		CarDecals carDecals = (CarDecals)this.car.GetComponent(typeof(CarDecals));
		carDecals.SaveCustomDecalPath("sides", this.select_1_side_image("Выберите винил на бока", "Select vinyl to sides"));
		carDecals.SaveCustomDecalPath("top", this.select_1_side_image("Выберите винил наверх", "Select vinyl to top/hood"));
		carDecals.SaveCustomDecalPath("front", this.select_1_side_image("Выберите винил спереди", "Select vinyl ahead"));
		carDecals.SaveCustomDecalPath("back", this.select_1_side_image("Выберите винил назад", "Select vinyl to back"));
		if (carDecals)
		{
			carDecals.SetDecal("custom");
		}
	}

	private string select_1_side_image(string ru_caption, string en_caption)
	{
		string caption = en_caption;
		if (this.lang == "RU")
		{
			caption = ru_caption;
		}
		UnityEngine.Debug.Log("select_1_side_image(" + en_caption + ")");
		return this.PickImage(1024, caption);
	}

	private string PickImage(int maxSize, string caption)
	{
		string r_path = string.Empty;
		NativeGallery.Permission imageFromGallery = NativeGallery.GetImageFromGallery(delegate(string path)
		{
			r_path = path;
		}, caption, "image/png", maxSize);
		return r_path;
	}

	private void PickImage(int maxSize)
	{
		NativeGallery.Permission imageFromGallery = NativeGallery.GetImageFromGallery(delegate(string path)
		{
			UnityEngine.Debug.Log("Image path: " + path);
			if (path != null)
			{
				Texture2D texture2D = NativeGallery.LoadImageAtPath(path, maxSize, true, true, false);
				if (texture2D == null)
				{
					UnityEngine.Debug.Log("Couldn't load texture from " + path);
					return;
				}
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
				gameObject.transform.position = Camera.main.transform.position + Camera.main.transform.forward * 5f;
				gameObject.transform.forward = -Camera.main.transform.forward;
				gameObject.transform.localScale = new Vector3(1f, (float)texture2D.height / (float)texture2D.width, 1f);
				Material material = gameObject.GetComponent<Renderer>().material;
				if (!material.shader.isSupported)
				{
					material.shader = Shader.Find("Legacy Shaders/Diffuse");
				}
				material.mainTexture = texture2D;
				UnityEngine.Object.Destroy(gameObject, 5f);
				UnityEngine.Object.Destroy(texture2D, 5f);
			}
		}, "Select a PNG image", "image/png", maxSize);
		UnityEngine.Debug.Log("Permission result: " + imageFromGallery);
	}

	private int SelCar;

	private string lang;

	private bool gameCompleted;

	private int lev;

	private string CarName;

	private float LastSwitchModeTime;

	public string[] CarNames;

	public garage.GarageMode mode;

	public GameObject car;

	private Transform cam;

	private Transform camPos;

	private Transform CarStartPos;

	private Transform CamPivot;

	private float dx;

	private float dy;

	private float y;

	public Transform trCaption;

	public Transform trMenu;

	public Transform trMap;

	public Transform trCarLabels;

	public Transform trOptionsPnl;

	public Transform trBackButton;

	public Transform trConsole;

	public Transform trLbSteer;

	public Transform trMessage;

	public Transform trMessageKamaz;

	public Transform trMessageVesta;

	public UISlider Accel_controller;

	private float AccelForce;

	public UILabel engine_power;

	public UILabel engine_torque;

	public UILabel engine_power_dyno;

	public UILabel engine_torque_dyno;

	public UILabel weight_label;

	public UILabel drive_label;

	public UILabel goto_dyno_label;

	public UILabel specs_label;

	private bool needShowCarParams;

	private Upgradable u;

	private bool M5Opened;

	private bool KamazOpened;

	private bool WtccOpened;

	public ColorSaturationBrightnessPicker picker;

	public UISprite[] SwitchArrows;

	public UISprite[] SwitchArrows2;

	private bool Color_panel_opened;

	public bool Decal_panel_opened;

	public Transform color_panel;

	public Transform decal_panel;

	public Transform color_option1;

	public Transform color_option2;

	public Transform color_option3;

	public Transform color_option4;

	public Transform color_option5;

	public Transform color_option6;

	public Transform decal_option1;

	public Transform decal_option2;

	public Transform decal_option3;

	public Transform decal_option4;

	public string ShaderParameter;

	public Transform switchColorPanel;

	public Transform switchDecalPanel;

	public string decal_place;

	public UISprite decalColor1;

	public UISprite decalColor2;

	public UISprite decalColor1Sq;

	public UISprite decalColor2Sq;

	public string decal_color;

	public enum GarageMode
	{
		Menu,
		Options,
		Info,
		CarSelect,
		Console,
		SelectOtherCarM5,
		SelectOtherCarWTCC,
		SelectOtherCarKamaz,
		testPilot
	}
}
