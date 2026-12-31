using UnityEngine;
using GoogleMobileAds.Api;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance { get; private set; }

#if UNITY_ANDROID
    public string bannerId = "ca-app-pub-XXXXXXXXXXXXXXXX/YYYYYYYYYY";
    public string interstitialId = "ca-app-pub-XXXXXXXXXXXXXXXX/YYYYYYYYYY";
    public string rewardedId = "ca-app-pub-XXXXXXXXXXXXXXXX/YYYYYYYYYY";
#elif UNITY_IOS
    public string bannerId = "ca-app-pub-XXXXXXXXXXXXXXXX/YYYYYYYYYY";
    public string interstitialId = "ca-app-pub-XXXXXXXXXXXXXXXX/YYYYYYYYYY";
    public string rewardedId = "ca-app-pub-XXXXXXXXXXXXXXXX/YYYYYYYYYY";
#else
    public string bannerId = "";
    public string interstitialId = "";
    public string rewardedId = "";
#endif

    BannerView banner;
    InterstitialAd interstitial;
    RewardedAd rewarded;

    int gamesSinceInterstitial = 0;
    public int interstitialEveryNGames = 2;

    void Awake()
    {
        if (Instance!=null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        MobileAds.Initialize(_ => {
            RequestBanner();
            LoadInterstitial();
            LoadRewarded();
        });
    }

    void RequestBanner()
    {
        banner?.Destroy(); banner = null;
        banner = new BannerView(bannerId, AdSize.Banner, AdPosition.Bottom);
        var req = new AdRequest();
        banner.LoadAd(req);
    }

    void LoadInterstitial()
    {
        interstitial?.Destroy();
        interstitial = null;
        var req = new AdRequest();
        InterstitialAd.Load(interstitialId, req, (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogWarning($"[AdMob] Interstitial load fail: {error}");
                return;
            }
            interstitial = ad;
            interstitial.OnAdFullScreenContentClosed += () => LoadInterstitial();
            interstitial.OnAdFullScreenContentFailed += _ => LoadInterstitial();
        });
    }

    public void TryShowInterstitial()
    {
        gamesSinceInterstitial++;
        if (gamesSinceInterstitial < interstitialEveryNGames) return;

        if (interstitial != null && interstitial.CanShowAd())
        {
            interstitial.Show();
            gamesSinceInterstitial = 0;
        }
        else
        {
            LoadInterstitial();
        }
    }

    void LoadRewarded()
    {
        rewarded = null;
        var req = new AdRequest();
        RewardedAd.Load(rewardedId, req, (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogWarning($"[AdMob] Rewarded load fail: {error}");
                return;
            }
            rewarded = ad;
            rewarded.OnAdFullScreenContentClosed += () => LoadRewarded();
            rewarded.OnAdFullScreenContentFailed += _ => LoadRewarded();
        });
    }

    public void ShowRewarded(System.Action onReward)
    {
        if (rewarded != null && rewarded.CanShowAd())
        {
            rewarded.Show(reward => onReward?.Invoke());
        }
        else
        {
            LoadRewarded();
        }
    }

    void OnDestroy()
    {
        banner?.Destroy();
        interstitial?.Destroy();
        rewarded?.Destroy();
    }
}
