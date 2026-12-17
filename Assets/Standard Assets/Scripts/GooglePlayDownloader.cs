using System;
using System.IO;
using UnityEngine;

public class GooglePlayDownloader
{
	static GooglePlayDownloader()
	{
		if (!GooglePlayDownloader.RunningOnAndroid())
		{
			return;
		}
		GooglePlayDownloader.Environment = new AndroidJavaClass("android.os.Environment");
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.plugin.downloader.UnityDownloaderService"))
		{
			androidJavaClass.SetStatic<string>("BASE64_PUBLIC_KEY", "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAq5jpmOQ7UVrsb2k4aeMTmZsEK+wlmXbpldTqMEPE1xo54yxq1GhOCl7wVaRfGHc2fFlKOm73eAnM5vyMeP+f2sWujdBxEJcG2wi4KslpNZ0EKnOgSvwbZ6NnFt4YlJffnMpyZRZlCRYxWl8rEq1Cu5/BVbrrXTaAnw+C3Uy/kR4epcoodSBsQBq1yxjz5ittxLfnkbe/SF9+T3PAOmU9is4u8nAqflAZTWRzClvnWSNowjOw7th8lUzkJFMvrlHiBpaM3GajV9MhmnGo4n0PPHxKi1y7xanTF/m2qRjV/e9OBkyT8TBTizm5BNL5+aY/4MAEYHmsDj/KxTGK5bca7wIDAQAB");
			androidJavaClass.SetStatic<byte[]>("SALT", new byte[]
			{
				1,
				43,
				244,
				byte.MaxValue,
				54,
				98,
				156,
				244,
				43,
				2,
				248,
				252,
				9,
				5,
				150,
				148,
				223,
				45,
				byte.MaxValue,
				84
			});
		}
	}

	public static bool RunningOnAndroid()
	{
		if (GooglePlayDownloader.detectAndroidJNI == null)
		{
			GooglePlayDownloader.detectAndroidJNI = new AndroidJavaClass("android.os.Build");
		}
		return GooglePlayDownloader.detectAndroidJNI.GetRawClass() != IntPtr.Zero;
	}

	public static string GetExpansionFilePath()
	{
		GooglePlayDownloader.populateOBBData();
		if (GooglePlayDownloader.Environment.CallStatic<string>("getExternalStorageState", new object[0]) != "mounted")
		{
			return null;
		}
		string result;
		using (AndroidJavaObject androidJavaObject = GooglePlayDownloader.Environment.CallStatic<AndroidJavaObject>("getExternalStorageDirectory", new object[0]))
		{
			string arg = androidJavaObject.Call<string>("getPath", new object[0]);
			result = string.Format("{0}/{1}/{2}", arg, "Android/obb", GooglePlayDownloader.obb_package);
		}
		return result;
	}

	public static string GetMainOBBPath(string expansionFilePath)
	{
		GooglePlayDownloader.populateOBBData();
		if (expansionFilePath == null)
		{
			return null;
		}
		string text = string.Format("{0}/main.{1}.{2}.obb", expansionFilePath, GooglePlayDownloader.obb_version, GooglePlayDownloader.obb_package);
		if (!File.Exists(text))
		{
			return null;
		}
		return text;
	}

	public static string GetPatchOBBPath(string expansionFilePath)
	{
		GooglePlayDownloader.populateOBBData();
		if (expansionFilePath == null)
		{
			return null;
		}
		string text = string.Format("{0}/patch.{1}.{2}.obb", expansionFilePath, GooglePlayDownloader.obb_version, GooglePlayDownloader.obb_package);
		if (!File.Exists(text))
		{
			return null;
		}
		return text;
	}

	public static void FetchOBB()
	{
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		{
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.content.Intent", new object[]
			{
				@static,
				new AndroidJavaClass("com.unity3d.plugin.downloader.UnityDownloaderActivity")
			});
			int num = 65536;
			androidJavaObject.Call<AndroidJavaObject>("addFlags", new object[]
			{
				num
			});
			androidJavaObject.Call<AndroidJavaObject>("putExtra", new object[]
			{
				"unityplayer.Activity",
				@static.Call<AndroidJavaObject>("getClass", new object[0]).Call<string>("getName", new object[0])
			});
			@static.Call("startActivity", new object[]
			{
				androidJavaObject
			});
			if (AndroidJNI.ExceptionOccurred() != IntPtr.Zero)
			{
				UnityEngine.Debug.LogError("Exception occurred while attempting to start DownloaderActivity - is the AndroidManifest.xml incorrect?");
				AndroidJNI.ExceptionDescribe();
				AndroidJNI.ExceptionClear();
			}
		}
	}

	private static void populateOBBData()
	{
		if (GooglePlayDownloader.obb_version != 0)
		{
			return;
		}
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		{
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			GooglePlayDownloader.obb_package = @static.Call<string>("getPackageName", new object[0]);
			AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getPackageManager", new object[0]).Call<AndroidJavaObject>("getPackageInfo", new object[]
			{
				GooglePlayDownloader.obb_package,
				0
			});
			GooglePlayDownloader.obb_version = androidJavaObject.Get<int>("versionCode");
		}
	}

	private const string Environment_MEDIA_MOUNTED = "mounted";

	private static AndroidJavaClass detectAndroidJNI;

	private static AndroidJavaClass Environment;

	private static string obb_package;

	private static int obb_version;
}
