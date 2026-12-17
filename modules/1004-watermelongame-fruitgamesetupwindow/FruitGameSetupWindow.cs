// Unity 6 / 2021.3+ 호환. 2·3·4 파트 자동 생성 에디터 도구.
// - DeadLine 태그 보장
// - Bounds(Left/Right/Bottom) + TopLine 트리거 생성
// - FruitDefinition 체인 생성/갱신
// - Fruit.prefab 생성/갱신 (SpriteRenderer, Rigidbody2D, CircleCollider2D, AudioSource, Fruit.cs)

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.UIElements;          // HelpBox 등
using UnityEngine;
using UnityEngine.UIElements;
using UIE = UnityEngine.UIElements;    // UI Toolkit 별칭
using Debug = UnityEngine.Debug;       // Debug 모호성 방지
using Object = UnityEngine.Object;

public class FruitGameSetupWindow : EditorWindow
{
    [Serializable]
    public class FruitEntry
    {
        public string fruitName;
        public Sprite sprite;
        public float radius = 0.5f;
        public float mass = 1f;
        public int mergeScore = 10;
        public int spawnWeight = 10;
    }

    // 기본 샘플 9종(작은→큰)
    List<FruitEntry> _fruits = new List<FruitEntry>()
    {
        new FruitEntry{ fruitName="Cherry",     radius=0.45f, mass=0.6f,  mergeScore=10,  spawnWeight=20 },
        new FruitEntry{ fruitName="Strawberry", radius=0.55f, mass=0.8f,  mergeScore=20,  spawnWeight=18 },
        new FruitEntry{ fruitName="Grape",      radius=0.62f, mass=1.0f,  mergeScore=30,  spawnWeight=16 },
        new FruitEntry{ fruitName="Orange",     radius=0.75f, mass=1.2f,  mergeScore=40,  spawnWeight=14 },
        new FruitEntry{ fruitName="Apple",      radius=0.90f, mass=1.5f,  mergeScore=60,  spawnWeight=12 },
        new FruitEntry{ fruitName="Pear",       radius=1.05f, mass=1.8f,  mergeScore=80,  spawnWeight=10 },
        new FruitEntry{ fruitName="Peach",      radius=1.20f, mass=2.2f,  mergeScore=120, spawnWeight=8  },
        new FruitEntry{ fruitName="Pineapple",  radius=1.45f, mass=2.8f,  mergeScore=180, spawnWeight=6  },
        new FruitEntry{ fruitName="Watermelon", radius=1.80f, mass=3.5f,  mergeScore=260, spawnWeight=0  },
    };

    // 경계 생성 옵션
    float wallThickness = 0.5f;
    float margin = 0.2f;         // 카메라 경계에서 살짝 안쪽
    string deadlineTag = "DeadLine";

    // 경로
    const string DATA_DIR = "Assets/Data";
    const string PREFAB_DIR = "Assets/Art/Prefabs";
    const string AUDIO_DIR = "Assets/Audio";
    const string ART_DIR = "Assets/Art";

    [MenuItem("Tools/Suika Setup")]
    public static void Open()
    {
        var w = GetWindow<FruitGameSetupWindow>();
        w.titleContent = new GUIContent("Suika Setup");
        w.minSize = new Vector2(560, 560);
        w.Show();
    }

    void CreateGUI()
    {
        var root = rootVisualElement;
        root.style.paddingLeft = 12;
        root.style.paddingRight = 12;
        root.style.paddingTop = 10;

        var title = new UIE.Label("수박게임 자동 셋업 (경계 + FruitDefinitions + Fruit.prefab)");
        title.style.unityFontStyleAndWeight = FontStyle.Bold;
        title.style.marginBottom = 6;
        root.Add(title);

        var list = new ListView(_fruits, 72, MakeFruitItem, BindFruitItem)
        { selectionType = SelectionType.None, reorderable = true };
        list.style.height = 320;
        list.style.marginBottom = 8;
        root.Add(list);

        var rowAdd = NewRow();
        rowAdd.Add(NewButton("과일 추가", () => { _fruits.Add(new FruitEntry { fruitName = "NewFruit" }); list.RefreshItems(); }));
        rowAdd.Add(NewButton("맨 뒤 과일 제거", () => { if (_fruits.Count > 0) { _fruits.RemoveAt(_fruits.Count - 1); list.RefreshItems(); } }));
        root.Add(rowAdd);

        var rowOpts = NewRow();
        var fWall = new FloatField("벽 두께(m)") { value = wallThickness };
        fWall.RegisterValueChangedCallback(e => wallThickness = Mathf.Max(0.05f, e.newValue));
        var fMargin = new FloatField("카메라 여유(m)") { value = margin };
        fMargin.RegisterValueChangedCallback(e => margin = Mathf.Max(0f, e.newValue));
        var fTag = new TextField("DeadLine 태그명") { value = deadlineTag };
        fTag.RegisterValueChangedCallback(e => deadlineTag = string.IsNullOrWhiteSpace(e.newValue) ? "DeadLine" : e.newValue);
        rowOpts.Add(WithRightMargin(fWall));
        rowOpts.Add(WithRightMargin(fMargin));
        rowOpts.Add(fTag);
        root.Add(rowOpts);

        var buttons = NewRow();
        buttons.Add(WithRightMargin(NewButton("자동 생성 (경계 + 정의 + 프리팹)", GenerateAll)));
        buttons.Add(NewButton("FruitDefinition만 생성/갱신", GenerateFruitDefinitionsOnly));
        root.Add(buttons);

        var help = new HelpBox("스프라이트는 작은 과일부터 큰 과일까지 순서대로 지정하세요. 마지막 항목의 nextTier는 자동으로 null.", HelpBoxMessageType.Info);
        help.style.marginTop = 6;
        root.Add(help);
    }

    // --- UI Helpers (rowGap/columnGap 미사용, margin으로 대체) ---

    VisualElement NewRow()
    {
        var row = new VisualElement();
        row.style.flexDirection = FlexDirection.Row;
        row.style.alignItems = Align.Center;
        row.style.marginBottom = 6;
        return row;
    }

    T WithRightMargin<T>(T ve) where T : UIE.VisualElement
    {
        ve.style.marginRight = 8;
        return ve;
    }

    Button NewButton(string text, Action onClick)
    {
        var btn = new Button(onClick) { text = text };
        return btn;
    }

    // --- ListView 요소 ---

    VisualElement MakeFruitItem()
    {
        var row = NewRow();

        var sprite = new ObjectField { objectType = typeof(Sprite) };
        sprite.style.width = 92;
        sprite.style.marginRight = 8;

        var name = new TextField { label = "Name" };
        name.style.width = 160;
        name.style.marginRight = 8;

        var radius = new FloatField { label = "Radius" };
        radius.style.width = 120;
        radius.style.marginRight = 8;

        var mass = new FloatField { label = "Mass" };
        mass.style.width = 110;
        mass.style.marginRight = 8;

        var score = new IntegerField { label = "Score" };
        score.style.width = 120;
        score.style.marginRight = 8;

        var weight = new IntegerField { label = "SpawnW" };
        weight.style.width = 120;

        row.Add(sprite); row.Add(name); row.Add(radius); row.Add(mass); row.Add(score); row.Add(weight);
        row.userData = new UIE.VisualElement[] { sprite, name, radius, mass, score, weight };
        return row;
    }

    void BindFruitItem(VisualElement e, int i)
    {
        var entry = _fruits[i];
        var arr = (UIE.VisualElement[])e.userData;

        var sprite = (ObjectField)arr[0];
        var name = (TextField)arr[1];
        var radius = (FloatField)arr[2];
        var mass = (FloatField)arr[3];
        var score = (IntegerField)arr[4];
        var weight = (IntegerField)arr[5];

        sprite.value = entry.sprite;
        name.value = entry.fruitName;
        radius.value = entry.radius;
        mass.value = entry.mass;
        score.value = entry.mergeScore;
        weight.value = entry.spawnWeight;

        sprite.RegisterValueChangedCallback(v => entry.sprite = v.newValue as Sprite);
        name.RegisterValueChangedCallback(v => entry.fruitName = v.newValue);
        radius.RegisterValueChangedCallback(v => entry.radius = Mathf.Max(0.05f, v.newValue));
        mass.RegisterValueChangedCallback(v => entry.mass = Mathf.Max(0.01f, v.newValue));
        score.RegisterValueChangedCallback(v => entry.mergeScore = Mathf.Max(0, v.newValue));
        weight.RegisterValueChangedCallback(v => entry.spawnWeight = Mathf.Max(0, v.newValue));
    }

    // --- 실행 버튼 로직 ---

    void GenerateAll()
    {
        EnsureFolders();
        EnsureTag(deadlineTag);

        var defs = GenerateFruitDefinitionsChain();
        CreateOrUpdateFruitPrefab();
        CreateOrUpdateBounds();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("완료", $"생성/갱신 완료\n- FruitDefinitions: {defs.Count}개\n- Fruit.prefab\n- Bounds & DeadLine", "OK");
    }

    void GenerateFruitDefinitionsOnly()
    {
        EnsureFolders();
        var defs = GenerateFruitDefinitionsChain();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("완료", $"FruitDefinitions {defs.Count}개 생성/갱신", "OK");
    }

    // ---------- Helpers ----------

    void EnsureFolders()
    {
        void Ensure(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                var parent = Path.GetDirectoryName(path).Replace("\\", "/");
                var name = Path.GetFileName(path);
                AssetDatabase.CreateFolder(parent, name);
            }
        }
        Ensure(DATA_DIR);
        Ensure(ART_DIR);
        Ensure(PREFAB_DIR);
        Ensure(AUDIO_DIR);
    }

    void EnsureTag(string tag)
    {
        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tagsProp = tagManager.FindProperty("tags");

        bool exists = false;
        for (int i = 0; i < tagsProp.arraySize; i++)
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag) { exists = true; break; }

        if (!exists)
        {
            tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
            tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
            tagManager.ApplyModifiedProperties();
        }
    }

    List<global::FruitDefinition> GenerateFruitDefinitionsChain()
    {
        var results = new List<global::FruitDefinition>();
        global::FruitDefinition next = null;

        // 큰 과일부터 역순으로 연결 → nextTier 설정이 쉬움
        for (int i = _fruits.Count - 1; i >= 0; --i)
        {
            var e = _fruits[i];
            var assetPath = $"{DATA_DIR}/Fruit_{Safe(e.fruitName)}.asset";
            var def = AssetDatabase.LoadAssetAtPath<global::FruitDefinition>(assetPath);
            if (def == null)
            {
                def = ScriptableObject.CreateInstance<global::FruitDefinition>();
                AssetDatabase.CreateAsset(def, assetPath);
            }

            def.fruitName = e.fruitName;
            def.sprite = e.sprite;
            def.radius = e.radius;
            def.mass = e.mass;
            def.mergeScore = e.mergeScore;
            def.spawnWeight = e.spawnWeight;
            def.nextTier = next;

            EditorUtility.SetDirty(def);
            results.Add(def);

            next = def; // 다음 루프에서 상위 티어로 연결됨
        }

        results.Reverse(); // 작은→큰 순서로 반환
        return results;
    }

    GameObject CreateOrUpdateFruitPrefab()
    {
        var prefabPath = $"{PREFAB_DIR}/Fruit.prefab";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

        GameObject temp = prefab == null
            ? new GameObject("Fruit")
            : (GameObject)PrefabUtility.InstantiatePrefab(prefab);

        try
        {
            var sr = GetOrAdd<UnityEngine.SpriteRenderer>(temp);
            sr.sortingLayerName = "Fruit";

            var rb = GetOrAdd<UnityEngine.Rigidbody2D>(temp);
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.angularDamping = 0.05f;

            var col = GetOrAdd<UnityEngine.CircleCollider2D>(temp);
            col.isTrigger = false;

            // 사용자 구현 Fruit.cs 추가(없으면 경고만)
            GetOrAddComponent(temp, "Fruit");

            var au = GetOrAdd<UnityEngine.AudioSource>(temp);
            au.playOnAwake = false;

            PrefabUtility.SaveAsPrefabAsset(temp, prefabPath);
            return AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        }
        finally
        {
            DestroyImmediate(temp);
        }
    }

    void CreateOrUpdateBounds()
    {
        var cam = Camera.main;
        if (!cam) { Debug.LogWarning("Main Camera를 찾지 못했습니다. Bounds 배치를 건너뜁니다."); return; }

        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        var parent = GameObject.Find("Bounds") ?? new GameObject("Bounds");

        MakeWall("Left", parent.transform, new Vector2(-halfW + margin - wallThickness * 0.5f, 0), new Vector2(wallThickness, halfH * 2f));
        MakeWall("Right", parent.transform, new Vector2(halfW - margin + wallThickness * 0.5f, 0), new Vector2(wallThickness, halfH * 2f));
        MakeWall("Bottom", parent.transform, new Vector2(0, -halfH + margin - wallThickness * 0.5f), new Vector2(halfW * 2f, wallThickness));

        var top = GameObject.Find("TopLine") ?? new GameObject("TopLine");
        top.transform.position = new Vector2(0, halfH - Mathf.Max(0.8f, margin));
        var bc = top.GetComponent<BoxCollider2D>() ?? top.AddComponent<BoxCollider2D>();
        bc.size = new Vector2(halfW * 2f, 0.35f);
        bc.isTrigger = true;
        top.tag = deadlineTag;

        static void MakeWall(string name, Transform parent, Vector2 center, Vector2 size)
        {
            var go = GameObject.Find(name) ?? new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = center;
            var bc = go.GetComponent<BoxCollider2D>() ?? go.AddComponent<BoxCollider2D>();
            bc.size = size;
            bc.isTrigger = false;
        }
    }

    // ★ 제네릭 제약을 UnityEngine.Component로 고정 (모호성 방지)
    static T GetOrAdd<T>(GameObject go) where T : UnityEngine.Component
    {
        var c = go.GetComponent<T>();
        return c ? c : go.AddComponent<T>();
    }

    // ★ 반환/변수 타입도 UnityEngine.Component로 고정 (모호성 방지)
    static UnityEngine.Component GetOrAddComponent(GameObject go, string typeName)
    {
        UnityEngine.Component c = go.GetComponent(typeName);
        if (c == null)
        {
            var t = System.Type.GetType(typeName) ?? System.Type.GetType(typeName + ", Assembly-CSharp");
            if (t == null)
            {
                Debug.LogWarning($"스크립트 {typeName} 를 찾을 수 없습니다. (Assembly-CSharp에 컴파일되어 있어야 함)");
                return null;
            }
            c = go.AddComponent(t);
        }
        return c;
    }

    static string Safe(string s)
    {
        foreach (var ch in Path.GetInvalidFileNameChars())
            s = s.Replace(ch, '_');
        return s;
    }
}
