using System;                    // DateTime 사용
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject homePanel;
    public GameObject achievementsPanel;
    public GameObject settingsPanel;
    public GameObject statsPanel;

    [Header("Home UI")]
    public TMP_Text dateText;            // ← 오늘 날짜 표시용 텍스트
    public TMP_Text stepCountText;
    public Button achievementsButton;
    public Button settingsButton;
    public Button statsButton;
    public TMP_Text todayDistanceText;
    public TMP_Text todayCaloriesText;
    public TMP_Text todayDurationText;

    [Header("Achievements UI")]
    public Button achievementsBackButton;

    [Header("Settings UI")]
    public Button settingsBackButton;

    [Header("Stats UI")]
    public Button dailyTabButton;
    public Button weeklyTabButton;
    public GameObject dailyContent;
    public GameObject weeklyContent;
    public Button statsBackButton;
    public StatsManager statsManager;

    void Awake()
    {
        // 1) 오늘 날짜 표시
        //    예: "2025.07.27 (일요일)"
        dateText.text = DateTime.Now.ToString("yyyy.MM.dd (dddd)");

        // 2) Home 버튼 리스너
        achievementsButton.onClick.AddListener(() => ShowPanel(achievementsPanel));
        settingsButton.onClick.AddListener(() => ShowPanel(settingsPanel));
        statsButton.onClick.AddListener(() => ShowPanel(statsPanel));

        // 3) Stats 탭 버튼 리스너
        dailyTabButton.onClick.AddListener(() => ShowStatsTab(true));
        weeklyTabButton.onClick.AddListener(() => ShowStatsTab(false));

        // 4) 뒤로 가기 버튼 리스너
        achievementsBackButton.onClick.AddListener(() => ShowPanel(homePanel));
        settingsBackButton.onClick.AddListener(() => ShowPanel(homePanel));
        statsBackButton.onClick.AddListener(() => ShowPanel(homePanel));

        // 5) 초기 화면은 Home
        ShowPanel(homePanel);
    }

    void OnEnable()
    {
        StepCounter.OnStepCountChanged += UpdateStepCountText;
        StepCounter.OnStepMetricsChanged += UpdateTodayMetrics;
    }

    void OnDisable()
    {
        StepCounter.OnStepCountChanged -= UpdateStepCountText;
        StepCounter.OnStepMetricsChanged -= UpdateTodayMetrics;
    }

    // 패널 전환
    void ShowPanel(GameObject panel)
    {
        homePanel.SetActive(false);
        achievementsPanel.SetActive(false);
        settingsPanel.SetActive(false);
        statsPanel.SetActive(false);

        panel.SetActive(true);

        // 만약 통계 패널이라면 기본적으로 '일별' 탭 보이기
        if (panel == statsPanel)
            ShowStatsTab(true);
    }

    // 걸음 수 업데이트
    void UpdateStepCountText(int steps)
    {
        stepCountText.text = $"{steps} 걸음";
    }

    // 거리/칼로리/운동시간 업데이트
    void UpdateTodayMetrics(int steps, float distanceMeters, int calories)
    {
        float distKm = distanceMeters / 1000f;
        todayDistanceText.text = $"거리: {distKm:0.00} km";
        todayCaloriesText.text = $"칼로리: {calories} kcal";

        // 평균 시속 5km 가정, 운동 시간(초) 계산
        int totalSec = Mathf.FloorToInt((distKm / 5f) * 3600f);
        int h = totalSec / 3600;
        int m = (totalSec % 3600) / 60;
        int s = totalSec % 60;
        todayDurationText.text = $"운동 시간: {h}시간 {m}분 {s}초";
    }

    // 통계 탭 전환
    void ShowStatsTab(bool daily)
    {
        // 버튼 상호 토글
        dailyTabButton.interactable = !daily;
        weeklyTabButton.interactable = daily;

        // 해당 컨텐츠만 활성화
        dailyContent.SetActive(daily);
        weeklyContent.SetActive(!daily);

        // 내용 채우기
        if (daily)
            statsManager.PopulateDaily(7);
        else
            statsManager.PopulateWeekly(4);
    }
}
