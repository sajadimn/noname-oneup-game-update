#if ONEUP_FIREBASE && UNITY_WEBGL && !UNITY_EDITOR
#undef ONEUP_FIREBASE
#endif
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
#if ONEUP_FIREBASE
using Firebase;
using Firebase.RemoteConfig;
#endif

public class UpdateManager : Singleton<UpdateManager>
{
    public static Action<Action<bool>> StoreCheck;

    private UpdateConfigs configs;
    private Task<bool> initialization;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        StoreCheck = null;
        Instance.configs = null;
        Instance.initialization = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void LoadConfigs()
    {
        Instance.GetConfigs();
    }

    public UpdateConfigs GetConfigs()
    {
        if (configs == null)
        {
            configs = Resources.Load<UpdateConfigs>(UpdateConfigs.ResourceName);
            if (configs == null)
                configs = ScriptableObject.CreateInstance<UpdateConfigs>();
        }

        return configs;
    }

    public static bool IsSupported
    {
        get
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return false;
#else
            return true;
#endif
        }
    }

    public async Task<UpdateKind> CheckAsync()
    {
        if (!IsSupported)
            return UpdateKind.None;

        bool available = await IsStoreUpdateAvailableAsync();
        if (!available)
            return UpdateKind.None;

        return UpdatePresentation.ShouldForce(available, await InitializeAsync()) ? UpdateKind.Forced : UpdateKind.Optional;
    }

    public Task<bool> InitializeAsync()
    {
        if (!IsSupported)
            return Task.FromResult(false);

        if (initialization == null)
        {
            UpdateConfigs updateConfigs = GetConfigs();
            Task timeout = Task.Delay(TimeSpan.FromSeconds(updateConfigs.FetchTimeoutSeconds));
            initialization = UpdatePresentation.ResolveAsync(
                () => FetchForceUpdateAsync(updateConfigs, timeout),
                timeout);
        }

        return initialization;
    }

    public void UseDecision(bool? forced)
    {
        initialization = forced.HasValue ? Task.FromResult(forced.Value) : null;
    }

    private static Task<bool> IsStoreUpdateAvailableAsync()
    {
        TaskCompletionSource<bool> result = new TaskCompletionSource<bool>();
        if (StoreCheck != null)
        {
            StoreCheck(available => result.TrySetResult(available));
            return result.Task;
        }

        Marketplace marketplace = MarketplaceManager.Instance.GetCurrentMarketplace();
        if (marketplace == null)
        {
            result.TrySetResult(false);
            return result.Task;
        }

        marketplace.CheckForUpdate(update => result.TrySetResult(update != null && update.updateAvailable));
        return result.Task;
    }

    private async Task<bool> FetchForceUpdateAsync(UpdateConfigs updateConfigs, Task timeout)
    {
#if ONEUP_FIREBASE
        if (AnalyticsManager.Instance?.GetAnalytic(AnalyticType.FirebaseAnalytics) != null)
        {
            if (!await UpdatePresentation.WaitForInitializationAsync(IsFirebaseReady, timeout))
                return false;
        }
        else
        {
            DependencyStatus status = await FirebaseApp.CheckAndFixDependenciesAsync();
            if (status != DependencyStatus.Available)
                return false;
        }

        FirebaseRemoteConfig remoteConfig = FirebaseRemoteConfig.DefaultInstance;
        await remoteConfig.SetDefaultsAsync(new Dictionary<string, object>
        {
            { updateConfigs.MinimumVersionKey, string.Empty }
        });
        if (timeout.IsCompleted)
            return false;

        await remoteConfig.FetchAsync(TimeSpan.Zero);
        if (remoteConfig.Info.LastFetchStatus != LastFetchStatus.Success)
            return false;

        await remoteConfig.ActivateAsync();
        return UpdatePresentation.IsVersionForced(
            Application.version, remoteConfig.GetValue(updateConfigs.MinimumVersionKey).StringValue);
#else
        await Task.CompletedTask;
        return false;
#endif
    }

#if ONEUP_FIREBASE
    private static bool IsFirebaseReady()
    {
        try
        {
            return FirebaseApp.GetInstance(FirebaseApp.DefaultName) != null;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }
#endif
}
