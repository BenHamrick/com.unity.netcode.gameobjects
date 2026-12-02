using System.Collections.Generic;
using UnityEngine.SceneManagement;

namespace Unity.Netcode
{
    /// <summary>
    /// The int this package uses for a scene's handle (dictionary keys, and the scene handles it sends).
    /// Before Unity 6000.3 that is <see cref="Scene.handle"/> itself. From 6000.3 <see cref="Scene.handle"/> is a
    /// <see cref="SceneHandle"/> whose raw value is 64-bit and no longer converts to int (an error from 6000.4), so each
    /// scene handle gets a small int of its own, unique for this process (the DontDestroyOnLoad scene: the same reserved id on every peer). The handles stay ints on the wire: a server's
    /// handles are opaque to its clients, which map them to their own (ServerSceneHandleToClientSceneHandle).
    /// </summary>
    internal static class SceneHandleId
    {
#if UNITY_6000_3_OR_NEWER
        internal const int DontDestroyOnLoadId = -1;
        private const string DontDestroyOnLoadName = "DontDestroyOnLoad";
        private static readonly Dictionary<SceneHandle, int> s_Ids = new Dictionary<SceneHandle, int>();
        private static int s_Next;

        internal static int Of(Scene scene)
        {
            SceneHandle handle = scene.handle;
            if (handle == SceneHandle.None || handle.Equals(default(SceneHandle)))
            {
                return 0; // an invalid scene, as handle 0 was before
            }
            // The DontDestroyOnLoad scene must have the same id on every peer: NetworkSceneManager maps it to itself
            // (UpdateServerClientSceneHandle(DDOL, DDOL)) and compares server handles against it, as Scene.handle allowed.
            // The ids below count from 1, so a reserved negative id can't collide with a real scene's.
            if (scene.buildIndex == -1 && scene.name == DontDestroyOnLoadName)
            {
                return DontDestroyOnLoadId;
            }
            if (!s_Ids.TryGetValue(handle, out int id))
            {
                id = ++s_Next;
                s_Ids.Add(handle, id);
            }
            return id;
        }
#else
        internal static int Of(Scene scene) => scene.handle;
#endif
    }
}
