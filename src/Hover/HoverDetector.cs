using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PartsVisual.Hover
{
	public sealed class HoverDetector : MonoBehaviour
	{
		public static event Action<RaycastHit> OnPartHovered;

		public static event Action OnPartUnhovered;

		private void Awake()
		{
			PartsVisualPlugin.LogDebug("HoverDetector unitLayerMask=" + HoverDetector.UnitLayerMask);
		}

		private void Update()
		{
			this._tick += Time.deltaTime;
			if (this._tick < 0.033f)
			{
				return;
			}
			this._tick = 0f;
			if (!PartsVisualPlugin.IsToolActive)
			{
				this.ClearHover();
				return;
			}
			if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
			{
				return;
			}
			Camera main = Camera.main;
			if (main == null)
			{
				this.ClearHover();
				return;
			}
			Ray ray = main.ScreenPointToRay(Input.mousePosition);
			RaycastHit raycastHit;
			if (Physics.Raycast(ray, out raycastHit, 2000f, HoverDetector.UnitLayerMask))
			{
				int num = ((raycastHit.collider != null) ? raycastHit.collider.GetInstanceID() : ((raycastHit.transform != null) ? raycastHit.transform.GetInstanceID() : 0));
				bool flag = !this._isHovering || num != this._lastHoverColliderId;
				this._isHovering = true;
				this._lastHoverColliderId = num;
				if (flag)
				{
					Action<RaycastHit> onPartHovered = HoverDetector.OnPartHovered;
					if (onPartHovered != null)
					{
						onPartHovered(raycastHit);
						return;
					}
				}
			}
			else
			{
				this.ClearHover();
			}
		}

		private void ClearHover()
		{
			if (!this._isHovering)
			{
				return;
			}
			this._isHovering = false;
			this._lastHoverColliderId = -1;
			Action onPartUnhovered = HoverDetector.OnPartUnhovered;
			if (onPartUnhovered != null)
			{
				onPartUnhovered();
			}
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

		private static readonly int UnitLayerMask = HoverDetector.BuildUnitLayerMask();

		private bool _isHovering;

		private int _lastHoverColliderId = -1;

		private float _tick;
	}
}
