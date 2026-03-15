using System;
using System.Collections.Generic;
using PartsVisual.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PartsVisual.Highlight
{
	public static class PartHighlighter
	{
		public static void ScanUnit(PartScanController.PartCache cache)
		{
			if (cache == null || cache.Unit == null)
			{
				return;
			}
			foreach (Renderer renderer in cache.Unit.GetComponentsInChildren<Renderer>(true))
			{
				if (!(renderer == null))
				{
					int instanceID = renderer.GetInstanceID();
					if (!cache.RendererMaterialCache.ContainsKey(instanceID))
					{
						PartScanController.RendererCacheEntry rendererCacheEntry = new PartScanController.RendererCacheEntry();
						rendererCacheEntry.Renderer = renderer;
						rendererCacheEntry.OriginalMaterials = renderer.materials;
						cache.RendererMaterialCache[instanceID] = rendererCacheEntry;
						if (PartsVisualPlugin.IsSyntheticColliderEnabled)
						{
							PartHighlighter.TryAddSyntheticCollider(renderer, cache);
						}
					}
				}
			}
		}

		public static void ApplyOverlay(PartScanController.PartCache cache)
		{
			if (cache == null || cache.OverlayApplied)
			{
				return;
			}
			foreach (KeyValuePair<int, PartScanController.RendererCacheEntry> keyValuePair in cache.RendererMaterialCache)
			{
				PartScanController.RendererCacheEntry value = keyValuePair.Value;
				if (value != null && !(value.Renderer == null))
				{
					CellType? cellType = PartHighlighter.ResolveCellType(cache.DamageableSea, value.Renderer.transform.name);
					Color color = HighlightColorMap.GetColor(cellType, value.Renderer.transform.name);
					Material material = PartHighlighter.CreateOverlayMaterial(color);
					value.OverlayMaterial = material;
					Material[] array = new Material[value.OriginalMaterials.Length + 1];
					for (int i = 0; i < value.OriginalMaterials.Length; i++)
					{
						array[i] = value.OriginalMaterials[i];
					}
					array[array.Length - 1] = material;
					value.Renderer.materials = array;
				}
			}
			cache.OverlayApplied = true;
		}

		public static void RevertOverlay(PartScanController.PartCache cache)
		{
			if (cache == null)
			{
				return;
			}
			foreach (KeyValuePair<int, PartScanController.RendererCacheEntry> keyValuePair in cache.RendererMaterialCache)
			{
				PartScanController.RendererCacheEntry value = keyValuePair.Value;
				if (value != null && !(value.Renderer == null))
				{
					value.Renderer.materials = value.OriginalMaterials;
					if (value.OverlayMaterial != null)
					{
						Object.Destroy(value.OverlayMaterial);
						value.OverlayMaterial = null;
					}
				}
			}
			PartHighlighter.RemoveSyntheticColliders(cache);
			cache.OverlayApplied = false;
		}

		private static Material CreateOverlayMaterial(Color overlayColor)
		{
			Shader shader = Shader.Find("Standard");
			if (shader == null)
			{
				shader = Shader.Find("Sprites/Default");
			}
			Material material = new Material(shader);
			material.color = overlayColor;
			material.SetFloat("_Mode", 3f);
			material.SetInt("_SrcBlend", 5);
			material.SetInt("_DstBlend", 10);
			material.SetInt("_ZWrite", 0);
			material.DisableKeyword("_ALPHATEST_ON");
			material.EnableKeyword("_ALPHABLEND_ON");
			material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
			material.renderQueue = 3000;
			return material;
		}

		private static CellType? ResolveCellType(DamageableSea damageableSea, string transformName)
		{
			if (damageableSea == null || damageableSea.cellVariables == null || string.IsNullOrEmpty(transformName))
			{
				return null;
			}
			string text = transformName.ToLowerInvariant();
			CellVariable cellVariable = null;
			foreach (KeyValuePair<string, CellVariable> keyValuePair in damageableSea.cellVariables)
			{
				string key = keyValuePair.Key;
				CellVariable value = keyValuePair.Value;
				if (value != null && value.parentCell != null)
				{
					if (string.Equals(key, transformName, StringComparison.OrdinalIgnoreCase))
					{
						return new CellType?(value.parentCell.cellType);
					}
					string text2 = key.ToLowerInvariant();
					if (text.StartsWith(text2) || text2.StartsWith(text))
					{
						cellVariable = value;
					}
				}
			}
			if (cellVariable != null)
			{
				return new CellType?(cellVariable.parentCell.cellType);
			}
			return null;
		}

		private static void TryAddSyntheticCollider(Renderer renderer, PartScanController.PartCache cache)
		{
			if (renderer == null || cache == null)
			{
				return;
			}
			if (PartHighlighter.HasColliderWithinDepth(renderer.transform, 2))
			{
				return;
			}
			BoxCollider boxCollider = renderer.gameObject.AddComponent<BoxCollider>();
			boxCollider.isTrigger = true;
			Vector3 vector = renderer.transform.InverseTransformPoint(renderer.bounds.center);
			boxCollider.center = vector;
			boxCollider.size = renderer.bounds.size;
			cache.SynthColliders.Add(boxCollider);
		}

		private static bool HasColliderWithinDepth(Transform root, int maxDepth)
		{
			if (root == null)
			{
				return false;
			}
			Collider component = root.GetComponent<Collider>();
			if (component != null)
			{
				return true;
			}
			Transform transform = root.parent;
			int num = 0;
			while (transform != null && num < maxDepth)
			{
				Collider component2 = transform.GetComponent<Collider>();
				if (component2 != null)
				{
					return true;
				}
				transform = transform.parent;
				num++;
			}
			return false;
		}

		private static void RemoveSyntheticColliders(PartScanController.PartCache cache)
		{
			if (cache == null)
			{
				return;
			}
			for (int i = 0; i < cache.SynthColliders.Count; i++)
			{
				Collider collider = cache.SynthColliders[i];
				if (collider != null)
				{
					Object.Destroy(collider);
				}
			}
			cache.SynthColliders.Clear();
		}
	}
}
