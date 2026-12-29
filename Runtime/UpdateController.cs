using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpdateController : Page
{
    public const string PageName = "Update";
    public const string ShowEvent = "UpdateShowEvent";
    public const string NowEvent = "UpdateNowEvent";
    public const string LaterEvent = "UpdateLaterEvent";

    private const string AnalyticsEvent = "Update";
    private const string ActionValue = "1";

    private static readonly List<AnalyticType> GameAnalyticsOnly = new List<AnalyticType> { AnalyticType.GameAnalytics };
    private static readonly List<AnalyticType> FirebaseAndAppMetrica = new List<AnalyticType>
    {
        AnalyticType.FirebaseAnalytics, AnalyticType.AppMetrica
    };

    public static Action StoreAppPage;

    [SerializeField] private Button continueButton;
    private bool forceUpdate;

    public bool IsContinueShown => continueButton != null && continueButton.gameObject.activeSelf;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        StoreAppPage = null;
    }

    public static UpdateController GetActive()
    {
        return PageManager.Instance != null ? PageManager.Instance.GetPageByName(PageName) as UpdateController : null;
    }

    protected override void SetPageEvents()
    {
    }

    protected override void SetPageProperty()
    {
    }

    protected override void ShowPage(object data = null)
    {
        EventManager.Instance.SendGlobalEvent(ShowEvent, null);
        SendAnalytics("Show");
        ApplyForceUpdate(data is bool forced && forced);
    }

    public void ApplyForceUpdate(bool forced)
    {
        forceUpdate = forced;
        continueButton.gameObject.SetActive(!forced);
        continueButton.interactable = !forced;
        backState = !forced;
    }

    public override void Back()
    {
        if (forceUpdate)
            return;

        EventManager.Instance.SendGlobalEvent(LaterEvent, null);
        SendAnalytics("Later");
        base.Back();
    }

    public void UpdateNow()
    {
        EventManager.Instance.SendGlobalEvent(NowEvent, null);
        SendAnalytics("Now");
        OpenStorePage();
    }

    private static void OpenStorePage()
    {
        if (StoreAppPage != null)
        {
            StoreAppPage();
            return;
        }

        MarketplaceManager.Instance.GetCurrentMarketplace()?.AppPage();
    }

    private static void SendAnalytics(string action)
    {
        if (AnalyticsManager.Instance == null)
            return;

        AnalyticsManager.Instance.SendAnalyticEvent(new[] { AnalyticsEvent, action }, GameAnalyticsOnly);
        AnalyticsManager.Instance.SendAnalyticEvent(AnalyticsEvent, action, ActionValue, FirebaseAndAppMetrica);
    }

    protected override void HidePage(object data = null)
    {
    }
}
