using UnityEngine;

/// <summary>
/// Junior Programmer — Unit 8: "Profile code to identify issues".
///
/// A tiny always-on frame monitor: rolling average FPS + worst frame in the
/// last second, logged when it drops below threshold. Use it alongside the
/// Profiler window (Window ▸ Analysis ▸ Profiler) and Stats window to find
/// CPU/physics/rendering bottlenecks — then fix with patterns like ObjectPool.
/// </summary>
public class ProfilerGuard : MonoBehaviour
{
    [Header("Thresholds")]
    public float warnFpsBelow = 50f;
    public float logEverySeconds = 2f;
    public bool showOnScreenOverlay = true;

    private float accumulatedTime;
    private int frames;
    private float worstFrameMs;
    private float timer;
    private string overlayText = "";

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        accumulatedTime += dt;
        frames++;
        worstFrameMs = Mathf.Max(worstFrameMs, dt * 1000f);

        timer += dt;
        if (timer >= logEverySeconds)
        {
            float avgFps = frames / Mathf.Max(accumulatedTime, 0.0001f);
            overlayText = $"FPS {avgFps:F0} · worst frame {worstFrameMs:F1} ms · GC {System.GC.GetTotalMemory(false) / 1024} KB";
            if (avgFps < warnFpsBelow)
                Debug.LogWarning($"[ProfilerGuard] {overlayText} — open the Profiler to find the spike.");
            accumulatedTime = 0f; frames = 0; worstFrameMs = 0f; timer = 0f;
        }
    }

    private void OnGUI()
    {
        if (!showOnScreenOverlay || string.IsNullOrEmpty(overlayText)) return;
        GUI.Label(new Rect(10, 10, 520, 22), overlayText);
    }
}
