using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class MTT_Manager : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField memoField;
    public Button saveButton;
    public Button[] moodButtons; // Happy, Calm, Tired, Stressed, Sad
    public TextMeshProUGUI dateText;

    [Header("Chart")]
    public MTT_Chart chart;

    List<MTT_Entry> all = new();
    int selectedScore = 0;
    int[] order = new int[]{5,4,3,2,1};

    void Start()
    {
        if (memoField == null || saveButton == null || moodButtons == null || moodButtons.Length < 5) {
            Debug.LogError("[MTT] UI references not set."); return;
        }

        all = MTT_Store.Load();
        if (dateText != null) dateText.text = System.DateTime.Now.ToString("yyyy.MM.dd");

        for (int i = 0; i < moodButtons.Length; i++)
        {
            int score = order[Mathf.Clamp(i,0,order.Length-1)];
            var btn = moodButtons[i];
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(()=>SelectMood(score));
        }

        saveButton.onClick.RemoveAllListeners();
        saveButton.onClick.AddListener(SaveToday);

        var today = MTT_Store.GetToday(all);
        if (today != null){
            selectedScore = today.moodScore;
            if (memoField) memoField.text = today.note;
            Highlight(selectedScore);
        }

        if (chart) chart.RenderWeekly(all);
    }

    void SelectMood(int score)
    {
        selectedScore = score;
        Highlight(score);
    }

    void Highlight(int score)
    {
        for (int i = 0; i < moodButtons.Length; i++)
        {
            var img = moodButtons[i].GetComponent<Image>();
            if (!img) continue;
            img.color = (i == IndexOfScore(score)) ? MTT_Theme.Primary : MTT_Theme.Accent;
        }
    }

    int IndexOfScore(int score) => System.Array.IndexOf(order, score);

    void SaveToday()
    {
        if (selectedScore <= 0){ Debug.LogWarning("[MTT] Select a mood first."); return; }

        var todayKey = System.DateTime.Now.ToString("yyyy-MM-dd");
        var existing = all.FirstOrDefault(x => x.date == todayKey);
        if (existing == null){
            all.Add(new MTT_Entry{
                id = System.Guid.NewGuid().ToString("N"),
                date = todayKey,
                moodScore = selectedScore,
                note = memoField ? memoField.text.Trim() : "",
                createdAt = System.DateTime.UtcNow.Ticks
            });
        }else{
            existing.moodScore = selectedScore;
            existing.note = memoField ? memoField.text.Trim() : "";
        }
        MTT_Store.Save(all);
        if (chart) chart.RenderWeekly(all);
        Debug.Log("[MTT] Saved today");
    }
}