using System;
using System.Threading.Tasks;
using UnityEngine;

internal static class PageDelay
{
    public static Task Wait(float seconds)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        return WaitFrames(seconds);
#else
        return Task.Delay(TimeSpan.FromSeconds(seconds));
#endif
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    private static async Task WaitFrames(float seconds)
    {
        float end = Time.realtimeSinceStartup + seconds;
        while (Time.realtimeSinceStartup < end)
            await Task.Yield();
    }
#endif
}
