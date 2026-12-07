using System;
using Godot;

/// <summary>
/// The juice
/// </summary>
public static class Juice
{
    public static event Action<float> CameraShakeRequested;

    private static ulong _hitStopToken;

    public static void ShakeCamera(float trauma) => CameraShakeRequested?.Invoke(trauma);

    public static void HitStop(float seconds, float timeScale = 0.05f)
    {
        if (Engine.GetMainLoop() is not SceneTree tree) return;

        ulong token = ++_hitStopToken;
        Engine.TimeScale = timeScale;

        // The timer ignores time scale, otherwise it would take forever to end the freeze.
        tree.CreateTimer(seconds, true, false, true).Timeout += () =>
        {
            if (token == _hitStopToken) Engine.TimeScale = 1.0;   // a newer hit-stop takes over
        };
    }
}