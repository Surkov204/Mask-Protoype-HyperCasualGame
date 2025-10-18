using UnityEngine;

namespace DatltExtend
{
    public static class DLogger
    {
        public static void LogInfo(string message)
        {
            Debug.Log($"<color=#00C853>[INFO]</color> {message}");
        }

        public static void LogWarn(string message)
        {
            Debug.LogWarning($"<color=#FFD600>[WARN]</color> {message}");
        }

        public static void LogError(string message)
        {
            Debug.LogError($"<color=#D50000>[ERROR]</color> {message}");
        }
    }
}
