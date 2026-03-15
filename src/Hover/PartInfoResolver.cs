using System;
using System.Collections.Generic;
using UnityEngine;

namespace PartsVisual.Hover
{
	public static class PartInfoResolver
	{
		public static PartInfoResolver.PartInfo? Resolve(RaycastHit hit)
		{
			Unit unit = PartInfoResolver.ResolveUnit(hit.transform);
			if (unit == null)
			{
				return null;
			}
			PartInfoResolver.PartInfo partInfo = default(PartInfoResolver.PartInfo);
			partInfo.unit = unit;
			partInfo.unitId = ((!string.IsNullOrEmpty(unit.unitInstanceName)) ? unit.unitInstanceName : unit.name);
			partInfo.displayName = ((unit.unitData != null && !string.IsNullOrEmpty(unit.unitData.unitName)) ? unit.unitData.unitName : partInfo.unitId);
			partInfo.unitType = ((unit.unitData != null) ? unit.unitData.unitType : 0);
			partInfo.faction = unit.faction.ToString();
			partInfo.partName = ((hit.transform != null) ? hit.transform.name : string.Empty);
			partInfo.hitPoint = hit.point;
			partInfo.worldPos = ((hit.transform != null) ? hit.transform.position : hit.point);
			partInfo.localPosParent = ((hit.transform != null) ? hit.transform.localPosition : Vector3.zero);
			partInfo.hitPointShipRelative = unit.transform.InverseTransformPoint(partInfo.hitPoint);
			partInfo.shipRelativePos = unit.transform.InverseTransformPoint(partInfo.worldPos);
			PartInfoResolver.ResolveCellInfo(unit.damageableSea, partInfo.partName, out partInfo.cellName, out partInfo.cellType, out partInfo.regionIndex);
			return new PartInfoResolver.PartInfo?(partInfo);
		}

		private static Unit ResolveUnit(Transform transform)
		{
			Transform transform2 = transform;
			int num = 16;
			int num2 = 0;
			while (transform2 != null && num2 < num)
			{
				Unit component = transform2.GetComponent<Unit>();
				if (component != null)
				{
					return component;
				}
				transform2 = transform2.parent;
				num2++;
			}
			return null;
		}

		private static void ResolveCellInfo(DamageableSea damageableSea, string partName, out string cellName, out string cellType, out int? regionIndex)
		{
			cellName = null;
			cellType = null;
			regionIndex = null;
			if (damageableSea == null || damageableSea.cellVariables == null || string.IsNullOrEmpty(partName))
			{
				return;
			}
			string text = partName.ToLowerInvariant();
			KeyValuePair<string, CellVariable>? keyValuePair = null;
			foreach (KeyValuePair<string, CellVariable> keyValuePair2 in damageableSea.cellVariables)
			{
				if (keyValuePair2.Value != null && keyValuePair2.Value.parentCell != null && string.Equals(keyValuePair2.Key, partName, StringComparison.OrdinalIgnoreCase))
				{
					keyValuePair = new KeyValuePair<string, CellVariable>?(keyValuePair2);
					break;
				}
			}
			if (keyValuePair == null)
			{
				foreach (KeyValuePair<string, CellVariable> keyValuePair3 in damageableSea.cellVariables)
				{
					if (keyValuePair3.Value != null && keyValuePair3.Value.parentCell != null)
					{
						string text2 = keyValuePair3.Key.ToLowerInvariant();
						if (text.StartsWith(text2) || text2.StartsWith(text))
						{
							keyValuePair = new KeyValuePair<string, CellVariable>?(keyValuePair3);
							break;
						}
					}
				}
			}
			if (keyValuePair == null)
			{
				foreach (KeyValuePair<string, CellVariable> keyValuePair4 in damageableSea.cellVariables)
				{
					if (keyValuePair4.Value != null && keyValuePair4.Value.parentCell != null)
					{
						string text3 = keyValuePair4.Key.ToLowerInvariant();
						if (text.Contains(text3) || text3.Contains(text))
						{
							keyValuePair = new KeyValuePair<string, CellVariable>?(keyValuePair4);
							break;
						}
					}
				}
			}
			if (keyValuePair == null)
			{
				return;
			}
			CellVariable value = keyValuePair.Value.Value;
			cellName = keyValuePair.Value.Key;
			cellType = value.parentCell.cellType.ToString();
			if (value.parentCell.regionIndex != null && value.parentCell.regionIndex.Length > 0)
			{
				regionIndex = new int?(value.parentCell.regionIndex[0]);
			}
		}

		public struct PartInfo
		{
			public Unit unit;

			public string unitId;

			public string displayName;

			public UnitType unitType;

			public string faction;

			public string partName;

			public Vector3 hitPoint;

			public Vector3 worldPos;

			public Vector3 localPosParent;

			public Vector3 hitPointShipRelative;

			public Vector3 shipRelativePos;

			public string cellName;

			public string cellType;

			public int? regionIndex;
		}
	}
}
