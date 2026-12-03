using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BoardManager : MonoBehaviour
{
    [Header("Board")]
    public RectTransform boardRect;
    public int width = 9;
    public int height = 9;
    public float cellSize = 100f;
    public float swapTime = 0.1f;

    [Header("Prefabs")]
    public GameObject tilePrefab;

    public Tile[,] grid;
    Vector2 origin;

    void Awake()
    {
        if (boardRect == null) return;
        origin = -new Vector2((width-1)*cellSize/2f, (height-1)*cellSize/2f);
    }

    public void Setup(int w, int h)
    {
        width = w; height = h;
        origin = -new Vector2((width-1)*cellSize/2f, (height-1)*cellSize/2f);

        if (tilePrefab == null)
        {
            tilePrefab = CreateRuntimeTilePrefab();
        }

        foreach (Transform c in boardRect) GameObject.DestroyImmediate(c.gameObject);

        grid = new Tile[width, height];

        for (int y=0; y<height; y++)
        for (int x=0; x<width; x++)
        {
            var t = SpawnRandom(x, y);
            int safety = 0;
            while (IsPartOfMatch(t) && safety++ < 20)
            {
                GameObject.DestroyImmediate(t.gameObject);
                t = SpawnRandom(x,y);
            }
        }
    }

    GameObject CreateRuntimeTilePrefab()
    {
        var go = new GameObject("TilePrefab", typeof(RectTransform), typeof(Image), typeof(Tile));
        var img = go.GetComponent<Image>();
        img.raycastTarget = true;
        img.color = new Color(1,1,1,0.9f);
        return go;
    }

    Tile SpawnRandom(int x, int y)
    {
        var go = GameObject.Instantiate(tilePrefab, boardRect);
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(cellSize, cellSize);
        rt.anchoredPosition = origin + new Vector2(x*cellSize, y*cellSize);

        var tile = go.GetComponent<Tile>();
        var t = (TileType)Random.Range(0, 5);
        tile.Init(x,y,t);
        go.GetComponent<Image>().color = TypeToColor(t);

        grid[x,y] = tile;
        return tile;
    }

    Color TypeToColor(TileType t)
    {
        switch (t)
        {
            case TileType.Red: return new Color(0.95f,0.35f,0.35f);
            case TileType.Blue: return new Color(0.35f,0.55f,0.95f);
            case TileType.Green: return new Color(0.35f,0.85f,0.55f);
            case TileType.Yellow: return new Color(0.95f,0.85f,0.35f);
            case TileType.Purple: return new Color(0.7f,0.45f,0.95f);
            default: return Color.gray;
        }
    }

    public IEnumerator TrySwap(Tile a, Tile b, System.Action<bool> onDone)
    {
        if (!AreNeighbors(a,b)) { onDone?.Invoke(false); yield break; }

        yield return SwapAnim(a,b);

        var matched = FindAllMatches();
        if (matched.Count == 0)
        {
            yield return SwapAnim(a,b);
            onDone?.Invoke(false);
            yield break;
        }

        do
        {
            yield return ClearMatches(matched);
            yield return Gravity();
            yield return Refill();
            matched = FindAllMatches();
        }
        while (matched.Count > 0);

        onDone?.Invoke(true);
    }

    bool AreNeighbors(Tile a, Tile b)
    {
        var dx = Mathf.Abs(a.x - b.x);
        var dy = Mathf.Abs(a.y - b.y);
        return (dx + dy) == 1;
    }

    IEnumerator SwapAnim(Tile a, Tile b)
    {
        var posA = GetPos(a.x, a.y);
        var posB = GetPos(b.x, b.y);

        grid[a.x,a.y] = b;
        grid[b.x,b.y] = a;
        (a.x, b.x) = (b.x, a.x);
        (a.y, b.y) = (b.y, a.y);

        var rtA = a.GetComponent<RectTransform>();
        var rtB = b.GetComponent<RectTransform>();

        float t=0;
        while (t<swapTime)
        {
            t += Time.deltaTime;
            var p = t/swapTime;
            rtA.anchoredPosition = Vector2.Lerp(posA, posB, p);
            rtB.anchoredPosition = Vector2.Lerp(posB, posA, p);
            yield return null;
        }
        rtA.anchoredPosition = posB;
        rtB.anchoredPosition = posA;
    }

    Vector2 GetPos(int x, int y) => origin + new Vector2(x*cellSize, y*cellSize);

    List<List<Tile>> FindAllMatches()
    {
        var result = new List<List<Tile>>();

        for (int y=0; y<height; y++)
        {
            int count = 1;
            for (int x=1; x<width; x++)
            {
                if (grid[x,y] != null && grid[x-1,y] != null &&
                    grid[x,y].type == grid[x-1,y].type) count++;
                else
                {
                    if (count>=3) result.Add(CollectRow(x-count, y, count));
                    count=1;
                }
            }
            if (count>=3) result.Add(CollectRow(width-count, y, count));
        }

        for (int x=0; x<width; x++)
        {
            int count = 1;
            for (int y=1; y<height; y++)
            {
                if (grid[x,y]!=null && grid[x,y-1]!=null &&
                    grid[x,y].type == grid[x,y-1].type) count++;
                else
                {
                    if (count>=3) result.Add(CollectCol(x, y-count, count));
                    count=1;
                }
            }
            if (count>=3) result.Add(CollectCol(x, height-count, count));
        }
        return result;
    }

    List<Tile> CollectRow(int startX, int y, int count)
    {
        var list = new List<Tile>();
        for (int i=0;i<count;i++) list.Add(grid[startX+i,y]);
        return list;
    }
    List<Tile> CollectCol(int x, int startY, int count)
    {
        var list = new List<Tile>();
        for (int i=0;i<count;i++) list.Add(grid[x,startY+i]);
        return list;
    }

    bool IsPartOfMatch(Tile tile)
    {
        if (tile == null) return false;
        int x=tile.x, y=tile.y;

        int horiz = 1;
        for (int i=1; x-i>=0; i++) if (grid[x-i,y]!=null && grid[x-i,y].type==tile.type) horiz++; else break;
        for (int i=1; x+i<width; i++) if (grid[x+i,y]!=null && grid[x+i,y].type==tile.type) horiz++; else break;
        if (horiz>=3) return true;

        int vert = 1;
        for (int i=1; y-i>=0; i++) if (grid[x,y-i]!=null && grid[x,y-i].type==tile.type) vert++; else break;
        for (int i=1; y+i<height; i++) if (grid[x,y+i]!=null && grid[x,y+i].type==tile.type) vert++; else break;
        return vert>=3;
    }

    IEnumerator ClearMatches(List<List<Tile>> matchedGroups)
    {
        var cleared = new HashSet<Tile>();
        foreach (var g in matchedGroups) foreach (var t in g) cleared.Add(t);

        foreach (var t in cleared)
        {
            var rt = t.GetComponent<RectTransform>();
            float dur=0.12f, tt=0f;
            var img = t.GetComponent<Image>();
            var startC = img.color;
            while (tt<dur)
            {
                tt+=Time.deltaTime;
                float p=tt/dur;
                rt.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, p);
                img.color = Color.Lerp(startC, new Color(startC.r,startC.g,startC.b,0), p);
                yield return null;
            }

            grid[t.x,t.y] = null;
            GameObject.Destroy(t.gameObject);
        }
    }

    IEnumerator Gravity()
    {
        for (int x=0; x<width; x++)
        {
            int writeY = 0;
            for (int y=0; y<height; y++)
            {
                if (grid[x,y]!=null)
                {
                    if (y!=writeY)
                    {
                        var tile = grid[x,y];
                        grid[x,y] = null;
                        grid[x,writeY] = tile;
                        tile.y = writeY;
                        yield return MoveTo(tile, GetPos(x,writeY), 0.07f);
                    }
                    writeY++;
                }
            }
        }
    }

    IEnumerator Refill()
    {
        for (int x=0; x<width; x++)
        {
            for (int y=0; y<height; y++)
            {
                if (grid[x,y]==null)
                {
                    var t = SpawnRandom(x,y);
                    var rt = t.GetComponent<RectTransform>();
                    Vector2 from = GetPos(x, height + 2);
                    Vector2 to = GetPos(x,y);
                    rt.anchoredPosition = from;
                    yield return MoveTo(t, to, 0.1f);
                }
            }
        }
    }

    IEnumerator MoveTo(Tile t, Vector2 to, float time)
    {
        var rt = t.GetComponent<RectTransform>();
        var from = rt.anchoredPosition;
        float tt=0;
        while (tt<time)
        {
            tt+=Time.deltaTime;
            float p=tt/time;
            rt.anchoredPosition = Vector2.Lerp(from, to, p);
            yield return null;
        }
        rt.anchoredPosition = to;
    }

    Tile selected;
    void Update()
    {
        if (boardRect==null) return;
        if (Input.GetMouseButtonDown(0))
        {
            var tile = RaycastTile();
            if (tile==null) return;

            if (selected==null) selected = tile;
            else
            {
                var a = selected; var b = tile;
                selected = null;
                StartCoroutine(TrySwap(a,b, success => {
                    if (success) GameManager.Instance.UseMoveAndScore();
                }));
            }
        }
    }
    Tile RaycastTile()
    {
        var cam = Camera.main;
        var pos = Input.mousePosition;
        var rts = boardRect.GetComponentsInChildren<Tile>();
        foreach (var t in rts)
        {
            var rt = t.GetComponent<RectTransform>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                boardRect, pos, cam, out Vector2 local);
            var rect = new Rect(rt.anchoredPosition - rt.sizeDelta/2f, rt.sizeDelta);
            if (rect.Contains(local)) return t;
        }
        return null;
    }
}
