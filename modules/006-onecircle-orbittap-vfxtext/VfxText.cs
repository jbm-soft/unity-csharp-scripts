using UnityEngine;
using TMPro;

public class VfxText : MonoBehaviour
{
    public TMP_Text label;
    public float lifetime = 0.8f;
    public Vector3 rise = new Vector3(0, 80, 0);
    float t;
    Vector3 startPos;
    Color startColor;

    void OnEnable()
    {
        if (label == null) label = GetComponent<TMP_Text>();
        t = 0; startPos = transform.localPosition;
        startColor = label.color;
    }
    void Update()
    {
        t += Time.deltaTime;
        float k = Mathf.Clamp01(t / lifetime);
        transform.localPosition = Vector3.Lerp(startPos, startPos + rise, k);
        var c = startColor; c.a = 1f - k; label.color = c;
        if (k >= 1f) gameObject.SetActive(false);
    }
    public void Play(string text)
    {
        label.text = text;
        gameObject.SetActive(true);
        OnEnable();
    }
}