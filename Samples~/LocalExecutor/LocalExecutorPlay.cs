#if UNITY_EDITOR
using UnityEngine;

namespace VoyageForge.Rpc.Executor.Samples
{
    internal static class LocalExecutorPlay
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Run() => Debug.Log("LocalExecutor → " + LocalExecutorSample.Run());
    }
}
#endif
