using System;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

namespace PartsVisual.Marker
{
	public sealed class MarkerController : MonoBehaviour
	{
		public static event Action<RelativePositionCalc.RelativePositionData> OnMarkerPlaced;

		public static event Action OnMarkerCleared;

		private void Update()
		{
			if (!PartsVisualPlugin.IsToolActive)
			{
				return;
			}
			if (Input.GetMouseButtonDown(1))
			{
				this.ClearMarker();
				return;
			}
			if (!Input.GetMouseButtonDown(0))
			{
				return;
			}
			if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
			{
				return;
			}
			Camera main = Camera.main;
			if (main == null)
			{
				return;
			}
			Ray ray = main.ScreenPointToRay(Input.mousePosition);
			RaycastHit raycastHit;
			if (Physics.Raycast(ray, out raycastHit, 2000f, MarkerController.UnitLayerMask))
			{
				this.PlaceMarker(raycastHit);
				return;
			}
			this.ClearMarker();
		}

		public void ClearMarker()
		{
			if (this._currentMarker != null)
			{
				Object.Destroy(this._currentMarker);
				this._currentMarker = null;
			}
			Action onMarkerCleared = MarkerController.OnMarkerCleared;
			if (onMarkerCleared != null)
			{
				onMarkerCleared();
			}
		}

		private void PlaceMarker(RaycastHit hit)
		{
			this.ClearMarker();
			Unit unit = MarkerController.ResolveUnit(hit.transform);
			if (unit == null)
			{
				return;
			}
			this._currentMarker = GameObject.CreatePrimitive(0);
			this._currentMarker.name = "PartsVisualMarker";
			this._currentMarker.transform.position = hit.point;
			this._currentMarker.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
			Collider component = this._currentMarker.GetComponent<Collider>();
			if (component != null)
			{
				component.enabled = false;
			}
			Renderer component2 = this._currentMarker.GetComponent<Renderer>();
			if (component2 != null)
			{
				component2.material = new Material(Shader.Find("Standard"))
				{
					color = new Color(1f, 1f, 0f, 0.8f)
				};
			}
			this._lastMarkerData = RelativePositionCalc.Compute(unit, hit.point, hit.transform);
			MarkerController.LogMarkerPlacement(this._lastMarkerData);
			Action<RelativePositionCalc.RelativePositionData> onMarkerPlaced = MarkerController.OnMarkerPlaced;
			if (onMarkerPlaced != null)
			{
				onMarkerPlaced(this._lastMarkerData);
			}
		}

		private static Unit ResolveUnit(Transform hitTransform)
		{
			Transform transform = hitTransform;
			int num = 0;
			while (transform != null && num < 16)
			{
				Unit component = transform.GetComponent<Unit>();
				if (component != null)
				{
					return component;
				}
				transform = transform.parent;
				num++;
			}
			return null;
		}

		private static void LogMarkerPlacement(RelativePositionCalc.RelativePositionData data)
		{
			PartsVisualPlugin.LogInfo(string.Format("[PartsVisual] Marker placed on '{0}' (unit: {1})\n  hit_point   = x={2:F3} y={3:F3} z={4:F3}\n  root_local  = x={5:F3} y={6:F3} z={7:F3}\n  parent_local= x={8:F3} y={9:F3} z={10:F3}\n  nearest_part= '{11}'  offset= x={12:F3} y={13:F3} z={14:F3}", new object[]
			{
				data.hitTransformName,
				data.unitId,
				data.worldPos.x,
				data.worldPos.y,
				data.worldPos.z,
				data.rootLocal.x,
				data.rootLocal.y,
				data.rootLocal.z,
				data.parentLocal.x,
				data.parentLocal.y,
				data.parentLocal.z,
				data.nearestPartName,
				data.nearestPartOffset.x,
				data.nearestPartOffset.y,
				data.nearestPartOffset.z
			}));
		}

		private static int BuildUnitLayerMask()
		{
			int num = 0;
			for (int i = 10; i <= 17; i++)
			{
				num |= 1 << i;
			}
			return num;
		}

		private static readonly int UnitLayerMask = MarkerController.BuildUnitLayerMask();

		private GameObject _currentMarker;

		private RelativePositionCalc.RelativePositionData _lastMarkerData;
	}
}
