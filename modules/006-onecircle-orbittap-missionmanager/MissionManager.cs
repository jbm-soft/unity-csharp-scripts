using UnityEngine;
using System;

public class MissionManager : MonoBehaviour
{
    const string KEY_DATE = "DAILY_DATE";
    const string KEY_P1 = "M_P1";
    const string KEY_P2 = "M_P2";
    const string KEY_P3 = "M_P3";
    const string KEY_C1 = "M_C1"; const string KEY_C2 = "M_C2"; const string KEY_C3 = "M_C3";

    public int reward1 = 100, reward2 = 80, reward3 = 60;

    void Awake() { EnsureToday(); }

    string TodayKey() => DateTime.UtcNow.AddHours(9).ToString("yyyyMMdd"); // KST

    void EnsureToday()
    {
        string today = TodayKey();
        if (PlayerPrefs.GetString(KEY_DATE, "") != today)
        {
            PlayerPrefs.SetString(KEY_DATE, today);
            PlayerPrefs.SetInt(KEY_P1, 0);
            PlayerPrefs.SetInt(KEY_P2, 0);
            PlayerPrefs.SetInt(KEY_P3, 0);
            PlayerPrefs.SetInt(KEY_C1, 0);
            PlayerPrefs.SetInt(KEY_C2, 0);
            PlayerPrefs.SetInt(KEY_C3, 0);
        }
    }

    public void OnPerfect()  => PlayerPrefs.SetInt(KEY_P1, Mathf.Min(999, PlayerPrefs.GetInt(KEY_P1,0)+1));
    public void OnGamePlayed()=> PlayerPrefs.SetInt(KEY_P3, Mathf.Min(999, PlayerPrefs.GetInt(KEY_P3,0)+1));
    public void OnReach20()  => PlayerPrefs.SetInt(KEY_P2, 1);

    public (int cur, int goal, bool claimed, int reward) GetM1() => (PlayerPrefs.GetInt(KEY_P1,0), 5, PlayerPrefs.GetInt(KEY_C1,0)==1, reward1);
    public (int cur, int goal, bool claimed, int reward) GetM2() => (PlayerPrefs.GetInt(KEY_P2,0), 1, PlayerPrefs.GetInt(KEY_C2,0)==1, reward2);
    public (int cur, int goal, bool claimed, int reward) GetM3() => (PlayerPrefs.GetInt(KEY_P3,0), 3, PlayerPrefs.GetInt(KEY_C3,0)==1, reward3);

    public bool Claim(int idx)
    {
        EnsureToday();
        switch(idx)
        {
            case 1:
                var m1 = GetM1(); if (m1.claimed || m1.cur < m1.goal) return false;
                PlayerPrefs.SetInt(KEY_C1,1); Economy.AddCoins(m1.reward); return true;
            case 2:
                var m2 = GetM2(); if (m2.claimed || m2.cur < m2.goal) return false;
                PlayerPrefs.SetInt(KEY_C2,1); Economy.AddCoins(m2.reward); return true;
            case 3:
                var m3 = GetM3(); if (m3.claimed || m3.cur < m3.goal) return false;
                PlayerPrefs.SetInt(KEY_C3,1); Economy.AddCoins(m3.reward); return true;
        }
        return false;
    }
}