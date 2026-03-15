using System;
using PartsVisual.Hover;
using UnityEngine;
using UnityEngine.UI;

namespace PartsVisual.UI
{
	public class TooltipView
	{
		public bool IsVisible { get; private set; }

		public TooltipView(Transform parent)
		{
			this._container = new GameObject("HoverTooltip");
			this._rectTransform = this._container.AddComponent<RectTransform>();
			this._rectTransform.SetParent(parent, false);
			this._rectTransform.pivot = new Vector2(0f, 1f);
			this._rectTransform.sizeDelta = new Vector2(450f, 0f);
			Image image = this._container.AddComponent<Image>();
			image.color = new Color(0.1f, 0.1f, 0.1f, 0.9f);
			image.raycastTarget = false;
			VerticalLayoutGroup verticalLayoutGroup = this._container.AddComponent<VerticalLayoutGroup>();
			verticalLayoutGroup.padding = new RectOffset(15, 15, 10, 10);
			verticalLayoutGroup.spacing = 5f;
			verticalLayoutGroup.childControlWidth = true;
			verticalLayoutGroup.childControlHeight = true;
			verticalLayoutGroup.childForceExpandWidth = true;
			verticalLayoutGroup.childForceExpandHeight = false;
			ContentSizeFitter contentSizeFitter = this._container.AddComponent<ContentSizeFitter>();
			contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
			this._font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			this._titleText = this.CreateText("Title", 16, FontStyle.Bold, Color.white);
			this._partNameText = this.CreateText("PartName", 14, FontStyle.Italic, new Color(0.9f, 0.9f, 0.9f));
			GameObject gameObject = new GameObject("Spacer");
			gameObject.transform.SetParent(this._container.transform, false);
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			rectTransform.sizeDelta = new Vector2(0f, 5f);
			this._hitPointText = this.CreateText("HitPoint", 14, FontStyle.Normal, Color.white);
			this._hitShipRelText = this.CreateText("HitShipRel", 14, FontStyle.Normal, Color.white);
			this._worldPosText = this.CreateText("WorldPos", 14, FontStyle.Normal, Color.white);
			this._pivotShipRelText = this.CreateText("PivotShipRel", 14, FontStyle.Normal, Color.white);
			this._localPosText = this.CreateText("LocalPos", 14, FontStyle.Normal, Color.white);
			GameObject gameObject2 = new GameObject("Spacer");
			gameObject2.transform.SetParent(this._container.transform, false);
			RectTransform rectTransform2 = gameObject2.AddComponent<RectTransform>();
			rectTransform2.sizeDelta = new Vector2(0f, 5f);
			this._cellInfoText = this.CreateText("CellInfo", 14, FontStyle.Normal, new Color(0.8f, 0.8f, 0.8f));
			this.Hide();
		}

		private Text CreateText(string name, int fontSize, FontStyle style, Color color)
		{
			GameObject gameObject = new GameObject(name);
			gameObject.transform.SetParent(this._container.transform, false);
			Text text = gameObject.AddComponent<Text>();
			text.font = this._font;
			text.fontSize = fontSize;
			text.fontStyle = style;
			text.color = color;
			text.raycastTarget = false;
			text.horizontalOverflow = HorizontalWrapMode.Wrap;
			text.verticalOverflow = VerticalWrapMode.Overflow;
			return text;
		}

		public void Show(PartInfoResolver.PartInfo info)
		{
			this._titleText.text = string.Format("{0} ({1})", info.displayName, info.unitId);
			this._partNameText.text = string.Format("Part: {0}", info.partName);
			this._hitPointText.text = string.Format("Hit (World): {0}", this.VecToStr(info.hitPoint));
			this._hitShipRelText.text = string.Format("Hit (Root Local): {0}", this.VecToStr(info.hitPointShipRelative));
			this._worldPosText.text = string.Format("Pivot (World): {0}", this.VecToStr(info.worldPos));
			this._pivotShipRelText.text = string.Format("Pivot (Root Local): {0}", this.VecToStr(info.shipRelativePos));
			this._localPosText.text = string.Format("Pivot (Parent Local): {0}", this.VecToStr(info.localPosParent));
			if (!string.IsNullOrEmpty(info.cellName) || !string.IsNullOrEmpty(info.cellType))
			{
				this._cellInfoText.text = string.Format("Cell: {0} [{1}] (Idx: {2})", info.cellName, info.cellType, info.regionIndex);
			}
			else
			{
				this._cellInfoText.text = "Cell: None";
			}
			this._container.SetActive(true);
			this.IsVisible = true;
		}

		public void Hide()
		{
			this._container.SetActive(false);
			this.IsVisible = false;
		}

		public void UpdatePosition(Vector2 mousePos)
		{
			this._rectTransform.position = (Vector3)(mousePos + new Vector2(15f, -15f));
		}

		private string VecToStr(Vector3 v)
		{
			return string.Format("({0:F3}, {1:F3}, {2:F3})", v.x, v.y, v.z);
		}

		private readonly GameObject _container;

		private readonly RectTransform _rectTransform;

		private readonly Text _titleText;

		private readonly Text _partNameText;

		private readonly Text _hitPointText;

		private readonly Text _hitShipRelText;

		private readonly Text _worldPosText;

		private readonly Text _pivotShipRelText;

		private readonly Text _localPosText;

		private readonly Text _cellInfoText;

		private readonly Font _font;
	}
}
