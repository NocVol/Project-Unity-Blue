using UnityEngine;
using UnityEngine.AdaptivePerformance;

public class AdaptivePerformanceManager : MonoBehaviour
{
    private void OnEnable()
    {
        Holder.Instance.PerformanceStatus.PerformanceBottleneckChangeEvent += OnPerformanceBottleneckChanged;
    }

    private void OnDisable()
    {
        Holder.Instance.PerformanceStatus.PerformanceBottleneckChangeEvent -= OnPerformanceBottleneckChanged;
    }

    private void OnPerformanceBottleneckChanged(PerformanceBottleneckChangeEventArgs args)
    {
        // เข้าถึงค่าของ PerformanceBottleneck
        PerformanceBottleneck bottleneck = args.PerformanceBottleneck;

        // แสดงข้อมูลเกี่ยวกับ bottleneck
        Debug.Log($"Performance bottleneck changed: {bottleneck}");
    }
}
