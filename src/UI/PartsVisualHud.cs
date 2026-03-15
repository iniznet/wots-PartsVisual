using System;
using PartsVisual.Hover;
using PartsVisual.Marker;
using UnityEngine;
using UnityEngine.UI;

namespace PartsVisual.UI
{
	public class PartsVisualHud : MonoBehaviour
	{
		private void Start()
		{
			GameObject gameObject = new GameObject("PartsVisualCanvas");
			gameObject.transform.SetParent(base.transform);
			this._canvas = gameObject.AddComponent<Canvas>();
			this._canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			this._canvas.sortingOrder = 200;
			CanvasScaler canvasScaler = gameObject.AddComponent<CanvasScaler>();
			canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			canvasScaler.referenceResolution = new Vector2(1920f, 1080f);
			this._tooltipView = new TooltipView(gameObject.transform);
			this._markerView = new MarkerInfoView(gameObject.transform);
			HoverDetector.OnPartHovered += this.HandlePartHovered;
			HoverDetector.OnPartUnhovered += this.HandlePartUnhovered;
			MarkerController.OnMarkerPlaced += this.HandleMarkerPlaced;
			MarkerController.OnMarkerCleared += this.HandleMarkerCleared;
		}

		private void Update()
		{
			bool isToolActive = PartsVisualPlugin.IsToolActive;
			if (this._canvas.enabled != isToolActive)
			{
				this._canvas.enabled = isToolActive;
			}
			if (isToolActive && this._tooltipView.IsVisible)
			{
				this._tooltipView.UpdatePosition(Input.mousePosition);
			}
		}

		private void OnDestroy()
		{
			HoverDetector.OnPartHovered -= this.HandlePartHovered;
			HoverDetector.OnPartUnhovered -= this.HandlePartUnhovered;
			MarkerController.OnMarkerPlaced -= this.HandleMarkerPlaced;
			MarkerController.OnMarkerCleared -= this.HandleMarkerCleared;
		}

		private void HandlePartHovered(RaycastHit hit)
		{
			PartInfoResolver.PartInfo? partInfo = PartInfoResolver.Resolve(hit);
			if (partInfo != null)
			{
				this._tooltipView.Show(partInfo.Value);
				return;
			}
			this._tooltipView.Hide();
		}

		private void HandlePartUnhovered()
		{
			this._tooltipView.Hide();
		}

		private void HandleMarkerPlaced(RelativePositionCalc.RelativePositionData data)
		{
			this._markerView.Show(data);
		}

		private void HandleMarkerCleared()
		{
			this._markerView.Hide();
		}

		private TooltipView _tooltipView;

		private MarkerInfoView _markerView;

		private Canvas _canvas;
	}
}
