using System;
using System.Threading;
using UnityEngine;

namespace NativeGalleryNamespace
{
	public class NGPermissionCallbackAndroid : AndroidJavaProxy
	{
		public NGPermissionCallbackAndroid(object threadLock) : base("com.yasirkula.unity.NativeGalleryPermissionReceiver")
		{
			this.Result = -1;
			this.threadLock = threadLock;
		}

		public int Result { get; private set; }

		public void OnPermissionResult(int result)
		{
			this.Result = result;
			object obj = this.threadLock;
			lock (obj)
			{
				Monitor.Pulse(this.threadLock);
			}
		}

		private object threadLock;
	}
}
