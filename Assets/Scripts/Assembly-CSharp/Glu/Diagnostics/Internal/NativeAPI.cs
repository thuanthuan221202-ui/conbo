using UnityEngine;

namespace Glu.Diagnostics.Internal
{
	public static class NativeAPI
	{
		public static void Glu_Diagnostics_Abort()
		{
		}

		public static void Glu_Console_WriteLine(string line)
		{
			Debug.Log(line);
		}
	}
}
