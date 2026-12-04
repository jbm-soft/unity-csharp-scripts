using UnityEngine;
using System.Collections.Generic;
using KDH;

public enum Lang { EN, KR }

public class GameManager : MonoBehaviour
{
    public static GameManager I;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Bootstrap()
    {
        var go = new GameObject("GameManager");
        I = go.AddComponent<GameManager>();
        DontDestroyOnLoad(go);

        if (FindObjectOfType<AdManager>() == null)
        {
            var ad = new GameObject("AdManager");
            ad.AddComponent<AdManager>();
            DontDestroyOnLoad(ad);
        }
    }

    public string PlayerName { get; private set; } = "Player";
    public string PlayerGender { get; private set; } = "male"; // male|female|other
    public Lang CurrentLang { get; private set; } = Lang.EN;

    // Metrics
    public int teto, egen;
    // mbti: 0=E(+)/I(-), 1=S(+)/N(-), 2=T(+)/F(-), 3=J(+)/P(-)
    public int[] mbti = new int[4];

    public void InitPlayer(string name, string gender)
    {
        PlayerName = string.IsNullOrWhiteSpace(name) ? "Player" : name.Trim();
        PlayerGender = string.IsNullOrEmpty(gender) ? "male" : gender;
    }

    public void SetLang(Lang lang) => CurrentLang = lang;

    public string Localize(string en, string kr) => CurrentLang == Lang.EN ? en : kr;

    public void ApplyEffects(IEnumerable<ChoiceEffect> effects)
    {
        if (effects == null) return;
        foreach (var e in effects)
        {
            switch (e.axis)
            {
                case "TETO": teto += e.delta; break;
                case "EGEN": egen += e.delta; break;
                case "MBTI_E": mbti[0] += e.delta; break;
                case "MBTI_I": mbti[0] -= e.delta; break;
                case "MBTI_S": mbti[1] += e.delta; break;
                case "MBTI_N": mbti[1] -= e.delta; break;
                case "MBTI_T": mbti[2] += e.delta; break;
                case "MBTI_F": mbti[2] -= e.delta; break;
                case "MBTI_J": mbti[3] += e.delta; break;
                case "MBTI_P": mbti[3] -= e.delta; break;
                default: StatBook.Apply(e); break;
            }
        }
    }

    public EndingResult CalcEnding()
    {
        float total = Mathf.Max(1, teto + egen);
        int tetoPct = Mathf.RoundToInt(100f * teto / total);
        bool isTeto = tetoPct >= 55;
        string labelEn = isTeto ? "Masculine Energy" : "Feminine Energy";
        string genderedKr = PlayerGender == "female" ? (isTeto ? "테토녀" : "에겐녀") : (isTeto ? "테토남" : "에겐남");

        string mbtiStr = string.Format("{0}{1}{2}{3}",
            (mbti[0] >= 0 ? "E" : "I"),
            (mbti[1] >= 0 ? "S" : "N"),
            (mbti[2] >= 0 ? "T" : "F"),
            (mbti[3] >= 0 ? "J" : "P"));

        return new EndingResult
        {
            labelEn = $"{labelEn} ({tetoPct}%)",
            labelKr = $"{genderedKr} {tetoPct}%",
            mbti = mbtiStr
        };
    }
}

public class EndingResult
{
    public string labelEn, labelKr, mbti;
}
