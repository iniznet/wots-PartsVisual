using System;
using HarmonyLib;
using PartsVisual.Core;

namespace PartsVisual.Patches
{
	[HarmonyPatch(typeof(Unit), "InitialiseUnit")]
	internal static class UnitInitPatch
	{
		private static void Postfix(Unit __instance)
		{
			try
			{
				if (!(__instance == null))
				{
					PartScanController instance = PartScanController.Instance;
					if (!(instance == null))
					{
						instance.RegisterUnit(__instance);
					}
				}
			}
			catch (Exception ex)
			{
				PartsVisualPlugin.LogError("PartsVisual UnitInitPatch error: " + ex);
			}
		}
	}
}
