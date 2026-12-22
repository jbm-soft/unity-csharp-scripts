// Assets/Scripts/Ads/AdsManager.cs
// Unity 6 + GoogleMobileAds v8/v9 호환
using System;
using UnityEngine;
using GoogleMobileAds.Api;
using Debug = UnityEngine.Debug;   // ← Debug 충돌 방지

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

    [Header("AdMob IDs (Android)")]
    [SerializeField] private string androidAppId = "ca-app-pub-XXXXXXXXXXXXXXXX~YYYYYYYYYY";
    [SerializeField] private string androidBannerId = "ca-app-pub-XXXXXXXXXXXXXXXX/YYYYYYYYYY";
    [SerializeField] private string androidInterstitialId = "ca-app-pub-XXXXXXXXXXXXXXXX/YYYYYYYYYY";
    [SerializeField] private string androidRewardedInterstitialId = "ca-app-pub-XXXXXXXXXXXXXXXX/YYYYYYYYYY";

    [Header("Frequency")]
    [SerializeField] private int interstitialEveryNGames = 3;

    BannerView banner;
    InterstitialAd interstitial;
    RewardedInterstitialAd rewardedInterstitial;

    int gamesSinceInterstitial = 0;
    Action<bool> rewardCallback;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        MobileAds.Initialize(_ => { PreloadAll(); });
    }

    void PreloadAll()
    {
        // 배너는 Show 시점 생성. 전면/보상형 전면만 미리 로드
        LoadInterstitial();
        LoadRewardedInterstitial();
    }

    // ---------------- Banner ----------------
    public void ShowBanner()
    {
        if (banner == null)
        {
            banner = new BannerView(androidBannerId, AdSize.Banner, AdPosition.Bottom);
            var req = new AdRequest();               // ★ Builder() 아님
            banner.LoadAd(req);
        }
    }

    public void HideBanner()
    {
        if (banner != null)
        {
            banner.Destroy();
            banner = null;
        }
    }

    // ---------------- Interstitial ----------------
    void LoadInterstitial()
    {
        interstitial?.Destroy();
        interstitial = null;

        var req = new AdRequest();
        InterstitialAd.Load(androidInterstitialId, req, (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogWarning($"[AdMob] Interstitial load fail: {error}");
                return;
            }

            interstitial = ad;

            // ★ 입력 쿨다운: 광고 열릴 때/닫힐 때
            interstitial.OnAdFullScreenContentOpened += () =>
            {
                InputShield.Lock(0.25f);
            };
            interstitial.OnAdFullScreenContentClosed += () =>
            {
                InputShield.Lock(0.35f);
                LoadInterstitial(); // 다음 표시를 위해 미리 로드
            };
            interstitial.OnAdFullScreenContentFailed += _ =>
            {
                LoadInterstitial();
            };
        });
    }


    public void TryShowInterstitial()
    {
        gamesSinceInterstitial++;
        if (gamesSinceInterstitial < interstitialEveryNGames) return;

        if (interstitial != null && interstitial.CanShowAd())
        {
            // 열리기 직전에도 살짝 잠금(디바이스별 터치 전파 대비)
            InputShield.Lock(0.15f);
            interstitial.Show();
            gamesSinceInterstitial = 0;
        }
        else
        {
            LoadInterstitial();
        }
    }


    // ---------------- Rewarded Interstitial ----------------
    void LoadRewardedInterstitial()
    {
        rewardedInterstitial = null;

        var req = new AdRequest();
        RewardedInterstitialAd.Load(androidRewardedInterstitialId, req, (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogWarning($"[AdMob] Rewarded-Interstitial load fail: {error}");
                return;
            }

            rewardedInterstitial = ad;

            // ★ 열림/닫힘에 입력 잠금 추가
            rewardedInterstitial.OnAdFullScreenContentOpened += () =>
            {
                InputShield.Lock(0.25f);
            };
            rewardedInterstitial.OnAdFullScreenContentClosed += () =>
            {
                InputShield.Lock(0.35f);
                LoadRewardedInterstitial();
            };
            rewardedInterstitial.OnAdFullScreenContentFailed += _ =>
            {
                LoadRewardedInterstitial();
            };
        });
    }

    /// <summary>보상형 전면 광고 표시. 완료시 onComplete(true), 실패/미완료시 false</summary>
    public void ShowRewarded(Action<bool> onComplete)
    {
        rewardCallback = onComplete;

        if (rewardedInterstitial != null && rewardedInterstitial.CanShowAd())
        {
            // 열리기 직전 살짝 잠금
            InputShield.Lock(0.15f);

            rewardedInterstitial.Show(reward =>
            {
                // 정상 보상 수령
                rewardCallback?.Invoke(true);
                rewardCallback = null;
            });
        }
        else
        {
            Debug.Log("[AdMob] Rewarded-Interstitial not ready, reloading.");
            rewardCallback?.Invoke(false);
            rewardCallback = null;
            LoadRewardedInterstitial();
        }
    }
}
