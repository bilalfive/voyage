using System;
using System.Threading;
using UnityEngine;

namespace NativeGalleryNamespace
{
	public class NGMediaReceiveCallbackAndroid : AndroidJavaProxy
	{
		public NGMediaReceiveCallbackAndroid(object threadLock) : base("com.yasirkula.unity.NativeGalleryMediaReceiver")
		{
			this.Path = string.Empty;
			this.threadLock = threadLock;
		}

		public string Path { get; private set; }

		public string[] Paths { get; private set; }

		public void OnMediaReceived(string path)
		{
			this.Path = path;
			object obj = this.threadLock;
			lock (obj)
			{
				Monitor.Pulse(this.threadLock);
			}
		}

		public void OnMultipleMediaReceived(string paths)
		{
			if (string.IsNullOrEmpty(paths))
			{
				this.Paths = new string[0];
			}
			else
			{
				string[] array = paths.Split(new char[]
				{
					'>'
				});
				int num = 0;
				for (int i = 0; i < array.Length; i++)
				{
					if (!string.IsNullOrEmpty(array[i]))
					{
						num++;
					}
				}
				if (num == 0)
				{
					array = new string[0];
				}
				else if (num != array.Length)
				{
					string[] array2 = new string[num];
					int j = 0;
					int num2 = 0;
					while (j < array.Length)
					{
						if (!string.IsNullOrEmpty(array[j]))
						{
							array2[num2++] = array[j];
						}
						j++;
					}
					array = array2;
				}
				this.Paths = array;
			}
			object obj = this.threadLock;
			lock (obj)
			{
				Monitor.Pulse(this.threadLock);
			}
		}

		private object threadLock;
	}
}
