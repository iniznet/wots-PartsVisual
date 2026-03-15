using System;
using HarmonyLib;
using PartsVisual.Core;
using PartsVisual.Hover;
using PartsVisual.Marker;
using PartsVisual.UI;
using UnityEngine;

namespace PartsVisual.Patches
{
	[HarmonyPatch(typeof(EngagementManager), "InitialiseEngagement")]
	internal static class EngagementScenePatch
	{
		private static void Postfix()
		{
			try
			{
				if (!(EngagementManager.instance == null))
				{
					GameObject gameObject = EngagementManager.instance.gameObject;
					if (!(gameObject == null))
					{
						PartScanController partScanController = gameObject.GetComponent<PartScanController>();
						if (partScanController == null)
						{
							partScanController = gameObject.AddComponent<PartScanController>();
						}
						if (gameObject.GetComponent<HoverDetector>() == null)
						{
							gameObject.AddComponent<HoverDetector>();
						}
						if (gameObject.GetComponent<MarkerController>() == null)
						{
							gameObject.AddComponent<MarkerController>();
						}
						if (gameObject.GetComponent<PartsVisualHud>() == null)
						{
							gameObject.AddComponent<PartsVisualHud>();
						}
						partScanController.RefreshFromEngagement();
						PartsVisualPlugin.LogInfo("PartsVisual engagement systems attached.");
					}
				}
			}
			catch (Exception ex)
			{
				PartsVisualPlugin.LogError("PartsVisual EngagementScenePatch error: " + ex);
			}
		}
	}
}
