using UnityEngine;

namespace CatGateBreakers.Gameplay
{
    /// <summary>
    /// Lightweight visual effects spawner for hit sparks, cartoon explosion shockwave rings,
    /// and gate activation bursts so combat feels crisp and satisfying.
    /// </summary>
    public class VfxManager : MonoBehaviour
    {
        private static Sprite _ringSprite;
        private static Sprite _sparkSprite;

        public static void SpawnHitSpark(Vector3 worldPos, Color color, float scale = 0.55f)
        {
            EnsureSprites();
            if (_sparkSprite == null) return;

            var go = new GameObject("VfxSpark");
            go.transform.position = worldPos + new Vector3(Random.Range(-0.2f, 0.2f), 0.7f, -0.15f);
            go.transform.rotation = Quaternion.Euler(35f, 0f, Random.Range(0f, 360f));
            go.transform.localScale = Vector3.one * (scale * 0.4f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = _sparkSprite;
            sr.color = color;
            sr.sortingOrder = 45;

            var anim = go.AddComponent<VfxPulseDestroy>();
            anim.Setup(scale * 1.15f, 0.16f);
        }

        public static void SpawnExplosionRing(Vector3 worldPos, Color color, float targetScale = 1.6f)
        {
            EnsureSprites();
            if (_ringSprite == null) return;

            var go = new GameObject("VfxRing");
            go.transform.position = new Vector3(worldPos.x, 0.12f, worldPos.z);
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            go.transform.localScale = Vector3.one * 0.2f;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = _ringSprite;
            sr.color = color;
            sr.sortingOrder = 8;

            var anim = go.AddComponent<VfxPulseDestroy>();
            anim.Setup(targetScale, 0.28f);

            // Also pop 3 sparks upward!
            for (int i = 0; i < 3; i++)
            {
                SpawnHitSpark(worldPos + new Vector3((i - 1) * 0.45f, 0.2f, 0f), color, targetScale * 0.45f);
            }
        }

        private static void EnsureSprites()
        {
            if (_ringSprite == null) _ringSprite = Resources.Load<Sprite>("Art/Props/vfx_ring");
            if (_sparkSprite == null) _sparkSprite = Resources.Load<Sprite>("Art/Props/vfx_spark");
        }
    }

    public class VfxPulseDestroy : MonoBehaviour
    {
        private SpriteRenderer _sr;
        private Vector3 _startScale;
        private Vector3 _endScale;
        private float _duration;
        private float _elapsed;
        private Color _baseCol;

        public void Setup(float endScale, float duration)
        {
            _sr = GetComponent<SpriteRenderer>();
            _startScale = transform.localScale;
            _endScale = Vector3.one * endScale;
            _duration = Mathf.Max(0.05f, duration);
            if (_sr != null) _baseCol = _sr.color;
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_elapsed / _duration);
            float ease = 1f - (1f - t) * (1f - t);
            transform.localScale = Vector3.Lerp(_startScale, _endScale, ease);
            if (_sr != null)
            {
                Color c = _baseCol;
                c.a = 1f - t;
                _sr.color = c;
            }
            if (t >= 1f) Destroy(gameObject);
        }
    }
}
