using UnityEngine;
using UnityEngine.AdaptivePerformance;

namespace UnityEngine.AdaptivePerformance.Samples
{
    public class AutoPerfControl : MonoBehaviour
    {
        void Start()
        {
            // Ensure only one Start method exists.
            var instance = Object.FindFirstObjectByType<AutoPerfControl>(); // Assuming AutoPerfControl is the intended type.
            // ...existing code...
        }

        void Update()
        {
            // ...existing code...
        }
    }
}