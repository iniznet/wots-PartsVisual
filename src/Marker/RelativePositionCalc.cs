using System;
using UnityEngine;

namespace PartsVisual.Marker
{
	public static class RelativePositionCalc
	{
		public static RelativePositionCalc.RelativePositionData Compute(Unit unit, Vector3 worldPos, Transform hitTransform)
		{
			RelativePositionCalc.RelativePositionData relativePositionData = default(RelativePositionCalc.RelativePositionData);
			relativePositionData.worldPos = worldPos;
			relativePositionData.hitTransformName = ((hitTransform != null) ? hitTransform.name : "?");
			relativePositionData.unitId = ((unit != null && !string.IsNullOrEmpty(unit.unitInstanceName)) ? unit.unitInstanceName : ((unit != null) ? unit.name : "?"));
			if (unit == null)
			{
				relativePositionData.rootLocal = Vector3.zero;
				relativePositionData.parentLocal = Vector3.zero;
				relativePositionData.nearestPartName = "?";
				relativePositionData.nearestPartOffset = Vector3.zero;
				return relativePositionData;
			}
			relativePositionData.rootLocal = unit.transform.InverseTransformPoint(worldPos);
			if (hitTransform != null && hitTransform.parent != null)
			{
				relativePositionData.parentLocal = hitTransform.parent.InverseTransformPoint(worldPos);
			}
			else
			{
				relativePositionData.parentLocal = relativePositionData.rootLocal;
			}
			Transform transform = RelativePositionCalc.FindNearestNamedChild(unit.transform, worldPos);
			if (transform != null)
			{
				relativePositionData.nearestPartName = transform.name;
				relativePositionData.nearestPartOffset = transform.InverseTransformPoint(worldPos);
			}
			else
			{
				relativePositionData.nearestPartName = "?";
				relativePositionData.nearestPartOffset = Vector3.zero;
			}
			return relativePositionData;
		}

		private static Transform FindNearestNamedChild(Transform root, Vector3 worldPos)
		{
			if (root == null)
			{
				return null;
			}
			Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>(true);
			Transform transform = null;
			float num = float.MaxValue;
			foreach (Transform transform2 in componentsInChildren)
			{
				if (!(transform2 == null) && !string.IsNullOrEmpty(transform2.name))
				{
					float sqrMagnitude = (transform2.position - worldPos).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						transform = transform2;
					}
				}
			}
			return transform;
		}

		public struct RelativePositionData
		{
			public Vector3 worldPos;

			public Vector3 rootLocal;

			public Vector3 parentLocal;

			public string nearestPartName;

			public Vector3 nearestPartOffset;

			public string hitTransformName;

			public string unitId;
		}
	}
}
