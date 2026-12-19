using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;

public class MTT_Chart : MonoBehaviour
{
    public RectTransform chartRoot; // Grid parent
    readonly string[] days = {"Sun","Mon","Tue","Wed","Thu","Fri","Sat"};

    public void RenderWeekly(List<MTT_Entry> all)
    {
        if (!chartRoot) return;

        // clear
        for (int i = chartRoot.childCount-1; i>=0; i--) Destroy(chartRoot.GetChild(i).gameObject);

        // grid
        var grid = chartRoot.GetComponent<GridLayoutGroup>();
        if (!grid) grid = chartRoot.gameObject.AddComponent<GridLayoutGroup>();
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 7;
        grid.cellSize = new Vector2(0, 220);
        grid.spacing = new Vector2(10, 0);
        grid.childAlignment = TextAnchor.MiddleCenter;

        var today = System.DateTime.Now;
        var start = today.AddDays(-(int)today.DayOfWeek);
        var weekDates = Enumerable.Range(0,7).Select(d=> start.AddDays(d).ToString("yyyy-MM-dd")).ToArray();

        for (int i=0;i<7;i++)
        {
            var col = New("Col", chartRoot, typeof(Image)).GetComponent<Image>();
            col.color = MTT_Theme.Surface;
            var colRT = col.rectTransform; colRT.sizeDelta = new Vector2(0,220);

            var barBg = New("BarBG", colRT, typeof(Image)).GetComponent<Image>();
            barBg.color = MTT_Theme.Accent;
            var bgRT = barBg.rectTransform; bgRT.anchorMin = new Vector2(0.5f,0); bgRT.anchorMax = new Vector2(0.5f,1);
            bgRT.pivot = new Vector2(0.5f,0); bgRT.sizeDelta = new Vector2(28,200); bgRT.anchoredPosition = new Vector2(0,10);

            var bar = New("Bar", bgRT, typeof(Image)).GetComponent<Image>();
            bar.color = MTT_Theme.Primary;
            var bRT = bar.rectTransform; bRT.anchorMin = new Vector2(0,0); bRT.anchorMax = new Vector2(1,0); bRT.pivot = new Vector2(0.5f,0);

            int score = all.Where(x=>x.date==weekDates[i]).Select(x=>x.moodScore).DefaultIfEmpty(0).First();
            float h = Mathf.Lerp(10,200, Mathf.InverseLerp(1,5, score==0?1:score));
            bRT.sizeDelta = new Vector2(0,h);

            var label = NewTMP($"tmp_txt_Day_{days[i]}", colRT, days[i], 20, MTT_Theme.Ink);
            var lrt = label.rectTransform; lrt.anchorMin = new Vector2(0,0); lrt.anchorMax = new Vector2(1,0);
            lrt.sizeDelta = new Vector2(0,40); lrt.anchoredPosition = new Vector2(0,-10);
            label.alignment = TextAlignmentOptions.Bottom;
        }
    }

    TextMeshProUGUI NewTMP(string name, Transform parent, string text, int size, Color color)
    {
        var go = New(name, parent, typeof(TextMeshProUGUI));
        var t = go.GetComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = size; t.color = color;
        t.enableAutoSizing = false;
        t.alignment = TextAlignmentOptions.Center;
        return t;
    }

    GameObject New(string name, Transform parent, System.Type type)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), type);
        go.transform.SetParent(parent, false);
        return go;
    }
}