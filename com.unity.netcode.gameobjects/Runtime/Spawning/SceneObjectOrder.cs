using System;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Unity.Netcode
{
    /// <summary>
    /// The NetworkObjects in the loaded scenes, in the order the server spawns in-scene placed objects (and so assigns
    /// their NetworkObjectIds). Up to Unity 6000.3 that is FindObjectsSortMode.InstanceID, which follows the scene's
    /// load order and is the same on every run. From 6000.4 that sort mode is deprecated and its order is no longer
    /// stable (the same map got different ids on two runs), so the objects are sorted by GlobalObjectIdHash (unique per
    /// in-scene object, the same on every run and platform), then scene load order (additive copies of one scene),
    /// then hierarchy position.
    /// </summary>
    internal static class SceneObjectOrder
    {
        internal static NetworkObject[] FindAll()
        {
#if UNITY_6000_4_OR_NEWER
            NetworkObject[] found = UnityEngine.Object.FindObjectsByType<NetworkObject>(FindObjectsInactive.Exclude);
            return found.OrderBy(o => o.GlobalObjectIdHash)
                .ThenBy(o => SceneHandleId.Of(o.gameObject.scene))
                .ThenBy(o => HierarchyPosition(o.transform), StringComparer.Ordinal)
                .ToArray();
#elif UNITY_2023_1_OR_NEWER
            return UnityEngine.Object.FindObjectsByType<NetworkObject>(FindObjectsSortMode.InstanceID);
#else
            return UnityEngine.Object.FindObjectsOfType<NetworkObject>();
#endif
        }

        // sibling indices from the scene root down, e.g. "0003/0012/0001"
        private static string HierarchyPosition(Transform transform)
        {
            var path = new StringBuilder();
            for (Transform t = transform; t != null; t = t.parent)
            {
                path.Insert(0, t.GetSiblingIndex().ToString("D6") + "/");
            }
            return path.ToString();
        }
    }
}
