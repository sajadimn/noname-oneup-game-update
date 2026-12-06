using System;
using System.Globalization;
using System.Threading.Tasks;

public static class UpdatePresentation
{
    public static bool IsVersionForced(string installedVersion, string minimumVersion)
    {
        if (!TryGetVersionParts(installedVersion, out int[] installed) ||
            !TryGetVersionParts(minimumVersion, out int[] minimum))
            return false;

        for (int index = 0; index < Math.Max(installed.Length, minimum.Length); index++)
        {
            int current = index < installed.Length ? installed[index] : 0;
            int cutoff = index < minimum.Length ? minimum[index] : 0;
            if (current != cutoff)
                return current < cutoff;
        }

        return false;
    }

    private static bool TryGetVersionParts(string version, out int[] parts)
    {
        parts = null;
        if (string.IsNullOrWhiteSpace(version))
            return false;

        string[] components = version.Trim().Split('.');
        parts = new int[components.Length];
        for (int index = 0; index < components.Length; index++)
        {
            if (!int.TryParse(components[index], NumberStyles.None, CultureInfo.InvariantCulture, out parts[index]))
                return false;
        }

        return true;
    }

    public static bool ShouldForce(bool updateAvailable, bool forceUpdate)
    {
        return updateAvailable && forceUpdate;
    }

    public static async Task<bool> WaitForInitializationAsync(Func<bool> ready, Task timeout)
    {
        while (!timeout.IsCompleted)
        {
            if (ready())
                return true;

            await Task.Yield();
        }

        return false;
    }

    public static async Task<bool> ResolveAsync(Func<Task<bool>> fetch, Task timeout)
    {
        Task<bool> request = FetchOrFallbackAsync(fetch);
        if (await Task.WhenAny(request, timeout) == request)
            return await request;

        return false;
    }

    private static async Task<bool> FetchOrFallbackAsync(Func<Task<bool>> fetch)
    {
        try
        {
            return await fetch();
        }
        catch (Exception)
        {
        }

        return false;
    }
}
