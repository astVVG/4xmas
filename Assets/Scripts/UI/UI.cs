using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public static class UI
{
    static Font fuente;
    static Sprite redondo, corazon;
    public static Font Fuente => fuente ? fuente : fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    static Sprite Crear(int n, System.Func<float, float, bool> dentro, Vector4 borde)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                int hits = 0;
                for (int i = 0; i < 4; i++) if (dentro((x + .25f + .5f * (i % 2)) / n, (y + .25f + .5f * (i / 2)) / n)) hits++;
                t.SetPixel(x, y, new Color(1, 1, 1, hits / 4f));
            }
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, n, n), Vector2.one * .5f, 100, 0, SpriteMeshType.FullRect, borde);
    }
    public static Sprite Redondo => redondo ? redondo : redondo = Crear(64, (u, v) =>
    {
        float dx = Mathf.Max(Mathf.Abs(u - .5f) - .2f, 0), dy = Mathf.Max(Mathf.Abs(v - .5f) - .2f, 0);
        return dx * dx + dy * dy <= .09f;
    }, Vector4.one * 22);
    public static Sprite Corazon => corazon ? corazon : corazon = Crear(64, (u, v) =>
    {
        float x = (u - .5f) * 2.5f, y = (v - .45f) * 2.5f, a = x * x + y * y - 1;
        return a * a * a - x * x * y * y * y <= 0;
    }, Vector4.zero);

    public static Canvas Lienzo()
    {
        var g = new GameObject("Lienzo", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var c = g.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        var s = g.GetComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1920, 1080);
        s.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        if (!EventSystem.current)
        {
            var e = new GameObject("Eventos", typeof(EventSystem));
            e.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }
        return c;
    }

    static RectTransform Nuevo(string n, Transform padre, Vector2 ancla, Vector2 pos, Vector2 tam)
    {
        var g = new GameObject(n, typeof(RectTransform));
        var r = (RectTransform)g.transform;
        r.SetParent(padre, false);
        r.anchorMin = r.anchorMax = ancla;
        r.anchoredPosition = pos;
        r.sizeDelta = tam;
        return r;
    }
    static readonly Vector2 Centro = new Vector2(.5f, .5f);

    public static Image Panel(Transform p, Vector2 pos, Vector2 tam, Color c, Vector2? ancla = null)
    {
        var i = Nuevo("Panel", p, ancla ?? Centro, pos, tam).gameObject.AddComponent<Image>();
        i.sprite = Redondo; i.type = Image.Type.Sliced; i.color = c;
        return i;
    }

    // Capa que cubre toda la pantalla
    public static GameObject Capa(Transform p, Color c)
    {
        var r = Nuevo("Capa", p, Centro, Vector2.zero, Vector2.zero);
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.gameObject.AddComponent<Image>().color = c;
        return r.gameObject;
    }

    public static Text Texto(Transform p, string s, int tam, Vector2 pos, Vector2 caja, Color? c = null, Vector2? ancla = null)
    {
        var t = Nuevo("Texto", p, ancla ?? Centro, pos, caja).gameObject.AddComponent<Text>();
        t.font = Fuente; t.text = s; t.fontSize = tam; t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleCenter; t.color = c ?? Arte.Crema; t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
        var o = t.gameObject.AddComponent<Shadow>();
        o.effectColor = new Color(0, 0, 0, .5f); o.effectDistance = new Vector2(2, -3);
        return t;
    }

    public static Button Boton(Transform p, string s, Vector2 pos, Vector2 tam, Color c, System.Action accion, Vector2? ancla = null)
    {
        var i = Panel(p, pos, tam, c, ancla);
        var b = i.gameObject.AddComponent<Button>();
        var n = b.navigation; n.mode = Navigation.Mode.None; b.navigation = n;
        var col = b.colors; col.highlightedColor = new Color(1.15f, 1.15f, 1.15f); col.pressedColor = new Color(.75f, .75f, .75f); b.colors = col;
        b.onClick.AddListener(() =>
        {
            // Suelta el foco para que el teclado no vuelva a pulsar el botón
            EventSystem.current?.SetSelectedGameObject(null);
            Audio.Sfx("click");
            accion();
        });
        Texto(i.transform, s, 36, Vector2.zero, tam);
        return b;
    }

    // Barra de progreso; devuelve el relleno para cambiar su ancho con Llenar()
    public static Image Barra(Transform p, Vector2 pos, Vector2 tam, Color c, Vector2? ancla = null)
    {
        var fondo = Panel(p, pos, tam, new Color(0, 0, 0, .5f), ancla);
        var f = Panel(fondo.transform, Vector2.zero, Vector2.zero, c);
        var r = f.rectTransform;
        r.anchorMin = Vector2.zero; r.anchorMax = new Vector2(0, 1);
        r.offsetMin = r.offsetMax = Vector2.zero;
        return f;
    }
    public static void Llenar(Image barra, float v)
    {
        barra.enabled = v > .001f;
        barra.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(v), 1);
    }
}
