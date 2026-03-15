using System;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using PartsVisual.Core;
using UnityEngine;

namespace PartsVisual
{
	[BepInProcess("WarOnTheSea.exe")]
	[BepInPlugin("iniznet.partsvisual", "Parts Visual", "0.1.0")]
	public sealed class PartsVisualPlugin : BaseUnityPlugin
	{
		internal static PartsVisualPlugin Instance { get; private set; }

		internal static ManualLogSource Log
		{
			get
			{
				if (!(PartsVisualPlugin.Instance != null))
				{
					return null;
				}
				return PartsVisualPlugin.Instance.Logger;
			}
		}

		internal static bool IsToolActive
		{
			get
			{
				return PartsVisualPlugin.Instance != null && PartsVisualPlugin.Instance._isToolActive && PartsVisualPlugin.IsEnabled;
			}
		}

		internal static bool IsEnabled
		{
			get
			{
				return PartsVisualPlugin._enabled != null && PartsVisualPlugin._enabled.Value;
			}
		}

		internal static bool IsSyntheticColliderEnabled
		{
			get
			{
				return PartsVisualPlugin._enableSyntheticColliders != null && PartsVisualPlugin._enableSyntheticColliders.Value;
			}
		}

		internal static bool IsVerboseLogging
		{
			get
			{
				return PartsVisualPlugin._verboseLogging != null && PartsVisualPlugin._verboseLogging.Value;
			}
		}

		private void Awake()
		{
			PartsVisualPlugin.Instance = this;
			PartsVisualPlugin._enabled = base.Config.Bind<bool>("General", "Enabled", true, "Master toggle for Parts Visual.");
			PartsVisualPlugin._toggleHotkey = base.Config.Bind<KeyCode>("General", "ToggleHotkey", (KeyCode)289, new ConfigDescription("Toggles Parts Visual interaction and overlays.", null, new object[0]));
			PartsVisualPlugin._verboseLogging = base.Config.Bind<bool>("Debug", "VerboseLogging", false, "Enable detailed runtime diagnostics.");
			PartsVisualPlugin._enableSyntheticColliders = base.Config.Bind<bool>("Advanced", "EnableSyntheticColliders", false, "When true, adds temporary trigger BoxColliders to renderer-only mesh children with no collider. Default: OFF.");
			this._harmony = new Harmony("iniznet.partsvisual");
			this._harmony.PatchAll(Assembly.GetExecutingAssembly());
			this._isToolActive = false;
			PartsVisualPlugin.LogInfo("Parts Visual initialized. Tool is OFF by default. Press " + PartsVisualPlugin._toggleHotkey.Value + " to toggle.");
		}

		private void Update()
		{
			if (PartsVisualPlugin._toggleHotkey == null || !PartsVisualPlugin._enabled.Value)
			{
				return;
			}
			if (Input.GetKeyDown(PartsVisualPlugin._toggleHotkey.Value))
			{
				this._isToolActive = !this._isToolActive;
				PartScanController instance = PartScanController.Instance;
				if (instance != null)
				{
					instance.SyncOverlayState(this._isToolActive);
				}
				PartsVisualPlugin.LogInfo("Parts Visual tool " + (this._isToolActive ? "enabled" : "disabled") + ".");
			}
		}

		private void OnDestroy()
		{
			try
			{
				if (this._harmony != null)
				{
					this._harmony.UnpatchSelf();
				}
			}
			catch
			{
			}
			this._harmony = null;
			PartsVisualPlugin.Instance = null;
		}

		internal static void LogDebug(string message)
		{
			if (PartsVisualPlugin.IsVerboseLogging && PartsVisualPlugin.Log != null)
			{
				PartsVisualPlugin.Log.LogInfo(message);
			}
		}

		internal static void LogInfo(string message)
		{
			if (PartsVisualPlugin.Log != null)
			{
				PartsVisualPlugin.Log.LogInfo(message);
			}
		}

		internal static void LogWarning(string message)
		{
			if (PartsVisualPlugin.Log != null)
			{
				PartsVisualPlugin.Log.LogWarning(message);
			}
		}

		internal static void LogError(string message)
		{
			if (PartsVisualPlugin.Log != null)
			{
				PartsVisualPlugin.Log.LogError(message);
			}
		}

		private static ConfigEntry<bool> _enabled;

		private static ConfigEntry<KeyCode> _toggleHotkey;

		private static ConfigEntry<bool> _verboseLogging;

		private static ConfigEntry<bool> _enableSyntheticColliders;

		private Harmony _harmony;

		private bool _isToolActive;
	}
}
