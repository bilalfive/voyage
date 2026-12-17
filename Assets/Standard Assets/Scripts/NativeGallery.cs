using System;
using System.IO;
using System.Threading;
using NativeGalleryNamespace;
using UnityEngine;

public static class NativeGallery
{
	private static AndroidJavaClass AJC
	{
		get
		{
			if (NativeGallery.m_ajc == null)
			{
				NativeGallery.m_ajc = new AndroidJavaClass("com.yasirkula.unity.NativeGallery");
			}
			return NativeGallery.m_ajc;
		}
	}

	private static AndroidJavaObject Context
	{
		get
		{
			if (NativeGallery.m_context == null)
			{
				using (AndroidJavaObject androidJavaObject = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				{
					NativeGallery.m_context = androidJavaObject.GetStatic<AndroidJavaObject>("currentActivity");
				}
			}
			return NativeGallery.m_context;
		}
	}

	private static string TemporaryImagePath
	{
		get
		{
			if (NativeGallery.m_temporaryImagePath == null)
			{
				NativeGallery.m_temporaryImagePath = Path.Combine(Application.temporaryCachePath, "__tmpImG");
				Directory.CreateDirectory(Application.temporaryCachePath);
			}
			return NativeGallery.m_temporaryImagePath;
		}
	}

	public static NativeGallery.Permission CheckPermission()
	{
		NativeGallery.Permission permission = (NativeGallery.Permission)NativeGallery.AJC.CallStatic<int>("CheckPermission", new object[]
		{
			NativeGallery.Context
		});
		if (permission == NativeGallery.Permission.Denied && PlayerPrefs.GetInt("NativeGalleryPermission", 2) == 2)
		{
			permission = NativeGallery.Permission.ShouldAsk;
		}
		return permission;
	}

	public static NativeGallery.Permission RequestPermission()
	{
		object obj = new object();
		object obj2 = obj;
		NativeGallery.Permission result;
		lock (obj2)
		{
			NGPermissionCallbackAndroid ngpermissionCallbackAndroid = new NGPermissionCallbackAndroid(obj);
			NativeGallery.AJC.CallStatic("RequestPermission", new object[]
			{
				NativeGallery.Context,
				ngpermissionCallbackAndroid,
				PlayerPrefs.GetInt("NativeGalleryPermission", 2)
			});
			if (ngpermissionCallbackAndroid.Result == -1)
			{
				Monitor.Wait(obj);
			}
			if (ngpermissionCallbackAndroid.Result != 2 && PlayerPrefs.GetInt("NativeGalleryPermission", -1) != ngpermissionCallbackAndroid.Result)
			{
				PlayerPrefs.SetInt("NativeGalleryPermission", ngpermissionCallbackAndroid.Result);
				PlayerPrefs.Save();
			}
			result = (NativeGallery.Permission)ngpermissionCallbackAndroid.Result;
		}
		return result;
	}

	public static bool CanOpenSettings()
	{
		return true;
	}

	public static void OpenSettings()
	{
		NativeGallery.AJC.CallStatic("OpenSettings", new object[]
		{
			NativeGallery.Context
		});
	}

	public static NativeGallery.Permission SaveImageToGallery(byte[] mediaBytes, string album, string filenameFormatted, NativeGallery.MediaSaveCallback callback = null)
	{
		return NativeGallery.SaveToGallery(mediaBytes, album, filenameFormatted, true, callback);
	}

	public static NativeGallery.Permission SaveImageToGallery(string existingMediaPath, string album, string filenameFormatted, NativeGallery.MediaSaveCallback callback = null)
	{
		return NativeGallery.SaveToGallery(existingMediaPath, album, filenameFormatted, true, callback);
	}

	public static NativeGallery.Permission SaveImageToGallery(Texture2D image, string album, string filenameFormatted, NativeGallery.MediaSaveCallback callback = null)
	{
		if (image == null)
		{
			throw new ArgumentException("Parameter 'image' is null!");
		}
		if (filenameFormatted.EndsWith(".jpeg") || filenameFormatted.EndsWith(".jpg"))
		{
			return NativeGallery.SaveToGallery(image.EncodeToJPG(100), album, filenameFormatted, true, callback);
		}
		if (filenameFormatted.EndsWith(".png"))
		{
			return NativeGallery.SaveToGallery(image.EncodeToPNG(), album, filenameFormatted, true, callback);
		}
		return NativeGallery.SaveToGallery(image.EncodeToPNG(), album, filenameFormatted + ".png", true, callback);
	}

	public static NativeGallery.Permission SaveVideoToGallery(byte[] mediaBytes, string album, string filenameFormatted, NativeGallery.MediaSaveCallback callback = null)
	{
		return NativeGallery.SaveToGallery(mediaBytes, album, filenameFormatted, false, callback);
	}

	public static NativeGallery.Permission SaveVideoToGallery(string existingMediaPath, string album, string filenameFormatted, NativeGallery.MediaSaveCallback callback = null)
	{
		return NativeGallery.SaveToGallery(existingMediaPath, album, filenameFormatted, false, callback);
	}

	public static bool CanSelectMultipleFilesFromGallery()
	{
		return NativeGallery.AJC.CallStatic<bool>("CanSelectMultipleMedia", new object[0]);
	}

	public static NativeGallery.Permission GetImageFromGallery(NativeGallery.MediaPickCallback callback, string title = "", string mime = "image/*", int maxSize = -1)
	{
		return NativeGallery.GetMediaFromGallery(callback, true, mime, title, maxSize);
	}

	public static NativeGallery.Permission GetVideoFromGallery(NativeGallery.MediaPickCallback callback, string title = "", string mime = "video/*")
	{
		return NativeGallery.GetMediaFromGallery(callback, false, mime, title, -1);
	}

	public static NativeGallery.Permission GetImagesFromGallery(NativeGallery.MediaPickMultipleCallback callback, string title = "", string mime = "image/*", int maxSize = -1)
	{
		return NativeGallery.GetMultipleMediaFromGallery(callback, true, mime, title, maxSize);
	}

	public static NativeGallery.Permission GetVideosFromGallery(NativeGallery.MediaPickMultipleCallback callback, string title = "", string mime = "video/*")
	{
		return NativeGallery.GetMultipleMediaFromGallery(callback, false, mime, title, -1);
	}

	public static bool IsMediaPickerBusy()
	{
		return false;
	}

	private static NativeGallery.Permission SaveToGallery(byte[] mediaBytes, string album, string filenameFormatted, bool isImage, NativeGallery.MediaSaveCallback callback)
	{
		NativeGallery.Permission permission = NativeGallery.RequestPermission();
		if (permission == NativeGallery.Permission.Granted)
		{
			if (mediaBytes == null || mediaBytes.Length == 0)
			{
				throw new ArgumentException("Parameter 'mediaBytes' is null or empty!");
			}
			if (album == null || album.Length == 0)
			{
				throw new ArgumentException("Parameter 'album' is null or empty!");
			}
			if (filenameFormatted == null || filenameFormatted.Length == 0)
			{
				throw new ArgumentException("Parameter 'filenameFormatted' is null or empty!");
			}
			string savePath = NativeGallery.GetSavePath(album, filenameFormatted);
			File.WriteAllBytes(savePath, mediaBytes);
			NativeGallery.SaveToGalleryInternal(savePath, album, isImage, callback);
		}
		return permission;
	}

	private static NativeGallery.Permission SaveToGallery(string existingMediaPath, string album, string filenameFormatted, bool isImage, NativeGallery.MediaSaveCallback callback)
	{
		NativeGallery.Permission permission = NativeGallery.RequestPermission();
		if (permission == NativeGallery.Permission.Granted)
		{
			if (!File.Exists(existingMediaPath))
			{
				throw new FileNotFoundException("File not found at " + existingMediaPath);
			}
			if (album == null || album.Length == 0)
			{
				throw new ArgumentException("Parameter 'album' is null or empty!");
			}
			if (filenameFormatted == null || filenameFormatted.Length == 0)
			{
				throw new ArgumentException("Parameter 'filenameFormatted' is null or empty!");
			}
			string savePath = NativeGallery.GetSavePath(album, filenameFormatted);
			File.Copy(existingMediaPath, savePath, true);
			NativeGallery.SaveToGalleryInternal(savePath, album, isImage, callback);
		}
		return permission;
	}

	private static void SaveToGalleryInternal(string path, string album, bool isImage, NativeGallery.MediaSaveCallback callback)
	{
		NativeGallery.AJC.CallStatic("MediaScanFile", new object[]
		{
			NativeGallery.Context,
			path
		});
		if (callback != null)
		{
			callback(null);
		}
		UnityEngine.Debug.Log("Saving to gallery: " + path);
	}

	private static string GetSavePath(string album, string filenameFormatted)
	{
		string path = NativeGallery.AJC.CallStatic<string>("GetMediaPath", new object[]
		{
			album
		});
		if (filenameFormatted.Contains("{0}"))
		{
			int num = 0;
			string text;
			do
			{
				text = Path.Combine(path, string.Format(filenameFormatted, ++num));
			}
			while (File.Exists(text));
			return text;
		}
		return Path.Combine(path, filenameFormatted);
	}

	private static NativeGallery.Permission GetMediaFromGallery(NativeGallery.MediaPickCallback callback, bool imageMode, string mime, string title, int maxSize)
	{
		NativeGallery.Permission permission = NativeGallery.RequestPermission();
		if (permission == NativeGallery.Permission.Granted && !NativeGallery.IsMediaPickerBusy())
		{
			object obj = new object();
			object obj2 = obj;
			lock (obj2)
			{
				NGMediaReceiveCallbackAndroid ngmediaReceiveCallbackAndroid = new NGMediaReceiveCallbackAndroid(obj);
				NativeGallery.AJC.CallStatic("PickMedia", new object[]
				{
					NativeGallery.Context,
					ngmediaReceiveCallbackAndroid,
					imageMode,
					false,
					mime,
					title
				});
				if (string.IsNullOrEmpty(ngmediaReceiveCallbackAndroid.Path))
				{
					Monitor.Wait(obj);
				}
				string text = ngmediaReceiveCallbackAndroid.Path;
				if (string.IsNullOrEmpty(text))
				{
					text = null;
				}
				if (callback != null)
				{
					callback(text);
				}
			}
		}
		return permission;
	}

	private static NativeGallery.Permission GetMultipleMediaFromGallery(NativeGallery.MediaPickMultipleCallback callback, bool imageMode, string mime, string title, int maxSize)
	{
		NativeGallery.Permission permission = NativeGallery.RequestPermission();
		if (permission == NativeGallery.Permission.Granted && !NativeGallery.IsMediaPickerBusy())
		{
			if (NativeGallery.CanSelectMultipleFilesFromGallery())
			{
				object obj = new object();
				object obj2 = obj;
				lock (obj2)
				{
					NGMediaReceiveCallbackAndroid ngmediaReceiveCallbackAndroid = new NGMediaReceiveCallbackAndroid(obj);
					NativeGallery.AJC.CallStatic("PickMedia", new object[]
					{
						NativeGallery.Context,
						ngmediaReceiveCallbackAndroid,
						imageMode,
						true,
						mime,
						title
					});
					if (ngmediaReceiveCallbackAndroid.Paths == null)
					{
						Monitor.Wait(obj);
					}
					string[] array = ngmediaReceiveCallbackAndroid.Paths;
					if (array != null && array.Length == 0)
					{
						array = null;
					}
					if (callback != null)
					{
						callback(array);
					}
				}
			}
			else if (callback != null)
			{
				callback(null);
			}
		}
		return permission;
	}

	public static Texture2D LoadImageAtPath(string imagePath, int maxSize = -1, bool markTextureNonReadable = true, bool generateMipmaps = true, bool linearColorSpace = false)
	{
		if (string.IsNullOrEmpty(imagePath))
		{
			throw new ArgumentException("Parameter 'imagePath' is null or empty!");
		}
		if (!File.Exists(imagePath))
		{
			throw new FileNotFoundException("File not found at " + imagePath);
		}
		if (maxSize <= 0)
		{
			maxSize = SystemInfo.maxTextureSize;
		}
		string text = NativeGallery.AJC.CallStatic<string>("LoadImageAtPath", new object[]
		{
			NativeGallery.Context,
			imagePath,
			NativeGallery.TemporaryImagePath,
			maxSize
		});
		string a = Path.GetExtension(imagePath).ToLowerInvariant();
		TextureFormat format = (!(a == ".jpg") && !(a == ".jpeg")) ? TextureFormat.RGBA32 : TextureFormat.RGB24;
		Texture2D texture2D = new Texture2D(2, 2, format, generateMipmaps, linearColorSpace);
		try
		{
			if (!texture2D.LoadImage(File.ReadAllBytes(text)))
			{
				UnityEngine.Object.DestroyImmediate(texture2D);
				return null;
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
			UnityEngine.Object.DestroyImmediate(texture2D);
			return null;
		}
		finally
		{
			if (text != imagePath)
			{
				try
				{
					File.Delete(text);
				}
				catch
				{
				}
			}
		}
		return texture2D;
	}

	public static NativeGallery.ImageProperties GetImageProperties(string imagePath)
	{
		if (!File.Exists(imagePath))
		{
			throw new FileNotFoundException("File not found at " + imagePath);
		}
		string text = NativeGallery.AJC.CallStatic<string>("GetImageProperties", new object[]
		{
			NativeGallery.Context,
			imagePath
		});
		int width = 0;
		int height = 0;
		string text2 = null;
		NativeGallery.ImageOrientation orientation = NativeGallery.ImageOrientation.Unknown;
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(new char[]
			{
				'>'
			});
			if (array != null && array.Length >= 4)
			{
				if (!int.TryParse(array[0].Trim(), out width))
				{
					width = 0;
				}
				if (!int.TryParse(array[1].Trim(), out height))
				{
					height = 0;
				}
				text2 = array[2].Trim();
				if (text2.Length == 0)
				{
					string a = Path.GetExtension(imagePath).ToLowerInvariant();
					if (a == ".png")
					{
						text2 = "image/png";
					}
					else if (a == ".jpg" || a == ".jpeg")
					{
						text2 = "image/jpeg";
					}
					else if (a == ".gif")
					{
						text2 = "image/gif";
					}
					else if (a == ".bmp")
					{
						text2 = "image/bmp";
					}
					else
					{
						text2 = null;
					}
				}
				int num;
				if (int.TryParse(array[3].Trim(), out num))
				{
					orientation = (NativeGallery.ImageOrientation)num;
				}
			}
		}
		return new NativeGallery.ImageProperties(width, height, text2, orientation);
	}

	private static AndroidJavaClass m_ajc;

	private static AndroidJavaObject m_context;

	private static string m_temporaryImagePath;

	public struct ImageProperties
	{
		public ImageProperties(int width, int height, string mimeType, NativeGallery.ImageOrientation orientation)
		{
			this.width = width;
			this.height = height;
			this.mimeType = mimeType;
			this.orientation = orientation;
		}

		public readonly int width;

		public readonly int height;

		public readonly string mimeType;

		public readonly NativeGallery.ImageOrientation orientation;
	}

	public enum Permission
	{
		Denied,
		Granted,
		ShouldAsk
	}

	public enum ImageOrientation
	{
		Unknown = -1,
		Normal,
		Rotate90,
		Rotate180,
		Rotate270,
		FlipHorizontal,
		Transpose,
		FlipVertical,
		Transverse
	}

	public delegate void MediaSaveCallback(string error);

	public delegate void MediaPickCallback(string path);

	public delegate void MediaPickMultipleCallback(string[] paths);
}
