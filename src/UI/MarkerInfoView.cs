using System;
using PartsVisual.Marker;
using UnityEngine;
using UnityEngine.UI;

namespace PartsVisual.UI
{
	public class MarkerInfoView
	{
		public MarkerInfoView(Transform parent)
		{
			this._container = new GameObject("MarkerInfo");
			RectTransform rectTransform = this._container.AddComponent<RectTransform>();
			rectTransform.SetParent(parent, false);
			rectTransform.anchorMin = new Vector2(1f, 1f);
			rectTransform.anchorMax = new Vector2(1f, 1f);
			rectTransform.pivot = new Vector2(1f, 1f);
			rectTransform.anchoredPosition = new Vector2(-20f, -20f);
			rectTransform.sizeDelta = new Vector2(450f, 0f);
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
			this._worldText = this.CreateText("WorldPos", 14, FontStyle.Normal, Color.white);
			this._rootLocalText = this.CreateText("RootLocalPos", 14, FontStyle.Normal, Color.white);
			this._parentLocalText = this.CreateText("ParentLocalPos", 14, FontStyle.Normal, Color.white);
			this._nearestPartText = this.CreateText("NearestPart", 14, FontStyle.Normal, Color.white);
			this._nearestPartOffsetText = this.CreateText("NearestPartOffset", 14, FontStyle.Normal, Color.white);
			GameObject gameObject = new GameObject("Spacer");
			gameObject.transform.SetParent(this._container.transform, false);
			RectTransform rectTransform2 = gameObject.AddComponent<RectTransform>();
			rectTransform2.sizeDelta = new Vector2(0f, 10f);
			this._hintText = this.CreateText("Hint", 14, FontStyle.Italic, new Color(0.8f, 0.8f, 0.8f));
			this._hintText.text = "Hint: Right-Click (RMB) to clear.";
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

		public void Show(RelativePositionCalc.RelativePositionData data)
		{
			this._titleText.text = string.Format("Marker: {0} ({1})", data.hitTransformName, data.unitId);
			this._worldText.text = string.Format("World: {0}", this.VecToStr(data.worldPos));
			this._rootLocalText.text = string.Format("Root Local: {0}", this.VecToStr(data.rootLocal));
			this._parentLocalText.text = string.Format("Parent Local: {0}", this.VecToStr(data.parentLocal));
			this._nearestPartText.text = string.Format("Nearest Part: {0}", data.nearestPartName);
			this._nearestPartOffsetText.text = string.Format("Offset: {0}", this.VecToStr(data.nearestPartOffset));
			this._container.SetActive(true);
		}

		public void Hide()
		{
			this._container.SetActive(false);
		}

		private string VecToStr(Vector3 v)
		{
			return string.Format("({0:F3}, {1:F3}, {2:F3})", v.x, v.y, v.z);
		}

		private readonly GameObject _container;

		private readonly Text _titleText;

		private readonly Text _worldText;

		private readonly Text _rootLocalText;

		private readonly Text _parentLocalText;

		private readonly Text _nearestPartText;

		private readonly Text _nearestPartOffsetText;

		private readonly Text _hintText;

		private readonly Font _font;
	}
}
