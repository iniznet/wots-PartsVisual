using System;
using System.Collections.Generic;
using PartsVisual.Highlight;
using UnityEngine;

namespace PartsVisual.Core
{
	public sealed class PartScanController : MonoBehaviour
	{
		public static PartScanController Instance { get; private set; }

		private void Awake()
		{
			PartScanController.Instance = this;
			this._lastToolActive = PartsVisualPlugin.IsToolActive;
		}

		private void OnDestroy()
		{
			this.DisableOverlay();
			this._unitPartCache.Clear();
			if (PartScanController.Instance == this)
			{
				PartScanController.Instance = null;
			}
		}

		private void Update()
		{
			bool isToolActive = PartsVisualPlugin.IsToolActive;
			if (isToolActive == this._lastToolActive)
			{
				return;
			}
			this.SyncOverlayState(isToolActive);
		}

		public void SyncOverlayState(bool toolActive)
		{
			this._lastToolActive = toolActive;
			if (toolActive)
			{
				this.EnableOverlay();
				return;
			}
			this.DisableOverlay();
		}

		public void RefreshFromEngagement()
		{
			if (EngagementManager.instance == null)
			{
				return;
			}
			this.ScanUnitList(EngagementManager.instance.playerUnits);
			this.ScanUnitList(EngagementManager.instance.otherUnits);
			this.ScanUnitList(EngagementManager.instance.allSeaUnits);
			this.ScanUnitList(EngagementManager.instance.allAirUnits);
			this.SyncOverlayState(PartsVisualPlugin.IsToolActive);
		}

		public void RegisterUnit(Unit unit)
		{
			if (unit == null)
			{
				return;
			}
			int instanceID = unit.GetInstanceID();
			PartScanController.PartCache partCache;
			if (!this._unitPartCache.TryGetValue(instanceID, out partCache))
			{
				partCache = new PartScanController.PartCache();
				this._unitPartCache[instanceID] = partCache;
			}
			partCache.Unit = unit;
			partCache.DamageableSea = ((unit.damageableSea != null) ? unit.damageableSea : unit.GetComponent<DamageableSea>());
			PartHighlighter.ScanUnit(partCache);
			if (PartsVisualPlugin.IsToolActive)
			{
				PartHighlighter.ApplyOverlay(partCache);
			}
		}

		private void ScanUnitList(List<Unit> units)
		{
			if (units == null)
			{
				return;
			}
			for (int i = 0; i < units.Count; i++)
			{
				this.RegisterUnit(units[i]);
			}
		}

		private void EnableOverlay()
		{
			foreach (KeyValuePair<int, PartScanController.PartCache> keyValuePair in this._unitPartCache)
			{
				PartScanController.PartCache value = keyValuePair.Value;
				if (value != null)
				{
					PartHighlighter.ApplyOverlay(value);
				}
			}
		}

		private void DisableOverlay()
		{
			foreach (KeyValuePair<int, PartScanController.PartCache> keyValuePair in this._unitPartCache)
			{
				PartScanController.PartCache value = keyValuePair.Value;
				if (value != null)
				{
					PartHighlighter.RevertOverlay(value);
				}
			}
		}

		private readonly Dictionary<int, PartScanController.PartCache> _unitPartCache = new Dictionary<int, PartScanController.PartCache>();

		private bool _lastToolActive;

		public sealed class RendererCacheEntry
		{
			public Renderer Renderer;

			public Material[] OriginalMaterials;

			public Material OverlayMaterial;
		}

		public sealed class PartCache
		{
			public Unit Unit;

			public DamageableSea DamageableSea;

			public readonly Dictionary<int, PartScanController.RendererCacheEntry> RendererMaterialCache = new Dictionary<int, PartScanController.RendererCacheEntry>();

			public readonly List<Collider> SynthColliders = new List<Collider>();

			public bool OverlayApplied;
		}
	}
}
