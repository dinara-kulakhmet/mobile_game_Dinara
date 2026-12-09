using System;
using GoogleMobileAds.Api;
using UnityEngine;

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

    const string BannerId       = "ca-app-pub-3940256099942544/6300978111";
    const string InterstitialId = "ca-app-pub-3940256099942544/1033173712";
    const string RewardedId     = "ca-app-pub-3940256099942544/5224354917";

    const float InterstitialCooldown = 180f; 
    const float RetryDelay = 30f;            

    BannerView banner;
    InterstitialAd interstitial;
    RewardedAd rewarded;

    bool initialized;
    bool bannerWanted; 

    float lastInterstitialTime = -999f;

    bool rewardEarnedFlag;
    Action rewardCallback;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        MobileAds.RaiseAdEventsOnUnityMainThread = true;

        MobileAds.Initialize(_ =>
        {
            initialized = true;
            LoadInterstitial();
            LoadRewarded();
            if (bannerWanted) ShowBanner();
        });
    }

    void Update()
    {
        if (rewardEarnedFlag)
        {
            rewardEarnedFlag = false;
            rewardCallback?.Invoke();
            rewardCallback = null;
        }
    }

    public void ShowBanner()
    {
        bannerWanted = true;
        if (!initialized || banner != null) return;
        banner = new BannerView(BannerId, AdSize.Banner, AdPosition.Bottom);
        banner.LoadAd(new AdRequest());
    }

    public void HideBanner()
    {
        bannerWanted = false;
        banner?.Destroy();
        banner = null;
    }

    void LoadInterstitial()
    {
        interstitial?.Destroy();
        interstitial = null;
        InterstitialAd.Load(InterstitialId, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Invoke(nameof(LoadInterstitial), RetryDelay);
                return;
            }
            interstitial = ad;
            interstitial.OnAdFullScreenContentClosed += LoadInterstitial; 
        });
    }

    public void TryShowInterstitialBetweenLevels()
    {
        if (Time.realtimeSinceStartup - lastInterstitialTime < InterstitialCooldown) return;
        if (interstitial == null || !interstitial.CanShowAd()) return;

        lastInterstitialTime = Time.realtimeSinceStartup;
        interstitial.Show();
    }

    void LoadRewarded()
    {
        rewarded?.Destroy();
        rewarded = null;
        RewardedAd.Load(RewardedId, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Invoke(nameof(LoadRewarded), RetryDelay);
                return;
            }
            rewarded = ad;
            rewarded.OnAdFullScreenContentClosed += LoadRewarded; 
        });
    }

    public bool IsRewardedReady => rewarded != null && rewarded.CanShowAd();

    public void ShowRewarded(Action onReward)
    {
        if (!IsRewardedReady) return;
        rewardCallback = onReward;
        rewarded.Show(_ => rewardEarnedFlag = true);
    }

    void OnDestroy()
    {
        if (Instance != this) return; 
        banner?.Destroy();
        interstitial?.Destroy();
        rewarded?.Destroy();
    }
}