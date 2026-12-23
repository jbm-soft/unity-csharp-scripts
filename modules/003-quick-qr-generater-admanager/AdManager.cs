using System.Collections.Generic;
using UnityEngine;
using GoogleMobileAds.Api;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance;

    [Header("AdMob Unit IDs")]
    public string bannerAdUnitId = "ca-app-pub-XXXXXXXXXXXXXXXX/YYYYYYYYYY";
    public string interstitialAdUnitId = "ca-app-pub-XXXXXXXXXXXXXXXX/YYYYYYYYYY";

    private BannerView bannerView;
    private InterstitialAd interstitialAd;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAds();
        }
        else Destroy(gameObject);
    }

    private void InitializeAds()
    {
        MobileAds.Initialize(initStatus =>
        {
            UnityEngine.Debug.Log("AdMob initialized");
            LoadBanner();
            LoadInterstitial();
        });
    }

    #region Banner
    public void LoadBanner()
    {
        bannerView = new BannerView(bannerAdUnitId, AdSize.Banner, AdPosition.Bottom);
        var req = new AdRequest();
        bannerView.LoadAd(req);
        UnityEngine.Debug.Log("Banner requested");
    }

    public void ShowBanner()
    {
        bannerView?.Show();
        UnityEngine.Debug.Log("Banner shown");
    }

    public void HideBanner()
    {
        bannerView?.Hide();
        UnityEngine.Debug.Log("Banner hidden");
    }
    #endregion

    #region Interstitial
    public void LoadInterstitial()
    {
        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        InterstitialAd.Load(interstitialAdUnitId, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null)
            {
                UnityEngine.Debug.LogWarning("Interstitial load failed: " + error);
                return;
            }
            interstitialAd = ad;
            UnityEngine.Debug.Log("Interstitial loaded");

            interstitialAd.OnAdFullScreenContentClosed += () =>
            {
                UnityEngine.Debug.Log("Interstitial closed, reloading");
                LoadInterstitial();
            };
        });
    }

    public void ShowInterstitial()
    {
        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.Show();
            UnityEngine.Debug.Log("Interstitial shown");
        }
        else
        {
            UnityEngine.Debug.LogWarning("Interstitial not ready, reloading");
            LoadInterstitial();
        }
    }
    #endregion
}
