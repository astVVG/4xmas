using UnityEngine;
using System.Collections.Generic;

// Modelos low poly creados por código: todo comparte paleta y estilo.
public static class Arte
{
    public static readonly Color Rojo = Hex("E5484D"), Verde = Hex("30A46C"), Azul = Hex("3E8EF7"), Amarillo = Hex("FFC53D");
    public static readonly Color Crema = Hex("FFF4E0"), Madera = Hex("9C6644"), Noche = Hex("1B2447"), Oscuro = Hex("2B2D42"), Piel = Hex("F2C6A0"), Blanco = Hex("F8FBFF");
    static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();
    static Mesh cono;
    static Catalogo catalogo;

    // Usados por el generador de prefabs del editor
    public static bool Generando;
    public static System.Func<Material, string, Material> GuardarMaterial;
    public static System.Func<Mesh, Mesh> GuardarMalla;
    public static void LimpiarCache() { cache.Clear(); cono = null; catalogo = null; }

    static Catalogo Cat => Generando ? null : catalogo ? catalogo : catalogo = Resources.Load<Catalogo>("Catalogo");

    static GameObject Copia(GameObject prefab, Transform padre, Vector3 pos)
    {
        var g = Object.Instantiate(prefab, padre, false);
        g.transform.localPosition = pos;
        return g;
    }

    static int Indice(Color c)
    {
        var cols = new[] { Rojo, Verde, Azul, Amarillo };
        for (int i = 0; i < cols.Length; i++) if (cols[i] == c) return i;
        return -1;
    }

    public static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }

    public static Material Mat(Color c, float brillo = 0)
    {
        string k = ColorUtility.ToHtmlStringRGB(c) + brillo;
        if (cache.TryGetValue(k, out var m) && m) return m;
        var b = Resources.Load<Material>(brillo > 0 ? "Materials/Brillo" : "Materials/Base");
        m = b ? new Material(b) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.SetColor("_BaseColor", c);
        m.SetFloat("_Smoothness", .25f);
        if (brillo > 0) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * brillo); }
        if (Generando && GuardarMaterial != null) m = GuardarMaterial(m, k);
        cache[k] = m;
        return m;
    }

    public static GameObject Grupo(string nombre, Transform padre, Vector3 pos)
    {
        var g = new GameObject(nombre);
        g.transform.SetParent(padre, false);
        g.transform.localPosition = pos;
        return g;
    }

    public static GameObject P(PrimitiveType t, Transform padre, Vector3 pos, Vector3 escala, Color c, float brillo = 0)
    {
        var g = GameObject.CreatePrimitive(t);
        if (Application.isPlaying) Object.Destroy(g.GetComponent<Collider>());
        else Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(padre, false);
        g.transform.localPosition = pos;
        g.transform.localScale = escala;
        g.GetComponent<Renderer>().sharedMaterial = Mat(c, brillo);
        return g;
    }
    public static GameObject Caja(Transform p, Vector3 pos, Vector3 s, Color c, float b = 0) => P(PrimitiveType.Cube, p, pos, s, c, b);
    public static GameObject Bola(Transform p, Vector3 pos, float d, Color c, float b = 0) => P(PrimitiveType.Sphere, p, pos, Vector3.one * d, c, b);

    public static GameObject Cono(Transform padre, Vector3 pos, float diametro, float alto, Color c)
    {
        if (!cono)
        {
            const int n = 10;
            var v = new List<Vector3>(); var tri = new List<int>();
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2 / n, b = (i + 1) * Mathf.PI * 2 / n;
                var p0 = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * .5f;
                var p1 = new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b)) * .5f;
                foreach (var x in new[] { p0, Vector3.up, p1, p0, p1, Vector3.zero }) { tri.Add(v.Count); v.Add(x); }
            }
            cono = new Mesh();
            cono.SetVertices(v); cono.SetTriangles(tri, 0); cono.RecalculateNormals();
            if (Generando && GuardarMalla != null) cono = GuardarMalla(cono);
        }
        var g = new GameObject("Cono", typeof(MeshFilter), typeof(MeshRenderer));
        g.transform.SetParent(padre, false);
        g.transform.localPosition = pos;
        g.transform.localScale = new Vector3(diametro, alto, diametro);
        g.GetComponent<MeshFilter>().sharedMesh = cono;
        g.GetComponent<MeshRenderer>().sharedMaterial = Mat(c);
        return g;
    }

    public static GameObject Regalo(Transform p, Color c, Color liston)
    {
        int n = Indice(c);
        if (Cat && n >= 0 && n < Cat.regalos.Length && Cat.regalos[n]) return Copia(Cat.regalos[n], p, Vector3.zero);
        var g = Grupo("Regalo", p, Vector3.zero);
        var t = g.transform;
        Caja(t, Vector3.zero, Vector3.one * .8f, c);
        Caja(t, Vector3.zero, new Vector3(.16f, .82f, .82f), liston);
        Caja(t, Vector3.zero, new Vector3(.82f, .82f, .16f), liston);
        Bola(t, new Vector3(-.13f, .48f, 0), .22f, liston);
        Bola(t, new Vector3(.13f, .48f, 0), .22f, liston);
        return g;
    }

    public static GameObject Pino(Transform p, Vector3 pos, float s)
    {
        if (Cat && Cat.pino)
        {
            var copia = Copia(Cat.pino, p, pos);
            copia.transform.localScale = Cat.pino.transform.localScale * s;
            return copia;
        }
        var g = Grupo("Pino", p, pos);
        var t = g.transform;
        t.localScale = Vector3.one * s;
        P(PrimitiveType.Cylinder, t, new Vector3(0, .25f, 0), new Vector3(.35f, .25f, .35f), Madera);
        for (int i = 0; i < 3; i++) Cono(t, new Vector3(0, .4f + i * .6f, 0), 2f - i * .45f, 1.1f, Hex("1F7A55"));
        var cols = new[] { Rojo, Amarillo, Azul };
        for (int i = 0; i < 12; i++)
        {
            float h = .55f + i * .12f, a = i * 2.4f, r = .78f - i * .047f;
            Bola(t, new Vector3(Mathf.Cos(a) * r, h, Mathf.Sin(a) * r), .16f, cols[i % 3], 2f);
        }
        Bola(t, new Vector3(0, 2.75f, 0), .3f, Amarillo, 3f);
        return g;
    }

    // 0 = Santa, 1 = Elfa, 2 = Muñeco de nieve
    public static GameObject Personaje(int id, Transform p, Vector3 pos)
    {
        if (Cat && id < Cat.personajes.Length && Cat.personajes[id]) return Copia(Cat.personajes[id], p, pos);
        var g = Grupo("Personaje", p, pos);
        var t = g.transform;
        bool nieve = id == 2;
        Color ropa = id == 0 ? Rojo : id == 1 ? Verde : Blanco;
        Bola(t, new Vector3(0, .6f, 0), 1.2f, ropa);
        Bola(t, new Vector3(0, 1.35f, 0), nieve ? .9f : .6f, ropa);
        Bola(t, new Vector3(0, 1.95f, 0), .75f, nieve ? Blanco : Piel);
        foreach (int s in new[] { -1, 1 })
        {
            Bola(t, new Vector3(.15f * s, 2.03f, -.34f), .1f, Oscuro);
            Bola(t, new Vector3(.55f * s, 1.35f, 0), .28f, nieve ? Madera : ropa);
            if (!nieve) Caja(t, new Vector3(.25f * s, .08f, -.2f), new Vector3(.32f, .2f, .55f), Oscuro);
        }
        if (nieve)
        {
            Cono(t, new Vector3(0, 1.93f, -.34f), .14f, .38f, Hex("FF8A3D")).transform.localRotation = Quaternion.Euler(-90, 0, 0);
            P(PrimitiveType.Cylinder, t, new Vector3(0, 2.3f, 0), new Vector3(.8f, .04f, .8f), Oscuro);
            P(PrimitiveType.Cylinder, t, new Vector3(0, 2.55f, 0), new Vector3(.52f, .25f, .52f), Oscuro);
            P(PrimitiveType.Cylinder, t, new Vector3(0, 1.65f, 0), new Vector3(.72f, .08f, .72f), Rojo);
            for (int i = 0; i < 3; i++) Bola(t, new Vector3(0, 1.5f - i * .18f, -.45f), .1f, Oscuro);
        }
        else
        {
            Bola(t, new Vector3(0, 1.9f, -.38f), .12f, Hex("E8998D"));
            Cono(t, new Vector3(0, 2.22f, 0), .72f, .75f, ropa);
            Bola(t, new Vector3(0, 2.97f, 0), .22f, id == 0 ? Blanco : Amarillo);
            P(PrimitiveType.Cylinder, t, new Vector3(0, 2.25f, 0), new Vector3(.76f, .07f, .76f), id == 0 ? Blanco : Rojo);
            P(PrimitiveType.Cylinder, t, new Vector3(0, .8f, 0), new Vector3(1.19f, .06f, 1.19f), Oscuro);
            if (id == 0) Bola(t, new Vector3(0, 1.68f, -.25f), .55f, Blanco);
            else foreach (int s in new[] { -1, 1 }) Cono(t, new Vector3(.33f * s, 1.95f, 0), .18f, .4f, Piel).transform.localRotation = Quaternion.Euler(0, 0, -65 * s);
        }
        return g;
    }

    // Caja clasificadora de un color
    public static GameObject CajaColor(int i, Transform p, Vector3 pos)
    {
        if (Cat && i < Cat.cajas.Length && Cat.cajas[i]) return Copia(Cat.cajas[i], p, pos);
        var col = new[] { Rojo, Verde, Azul, Amarillo }[i];
        var t = Grupo("Caja", p, pos).transform;
        Caja(t, new Vector3(0, .1f, 0), new Vector3(1.6f, .2f, 1.4f), col);
        foreach (int s in new[] { -1, 1 })
        {
            Caja(t, new Vector3(.75f * s, .55f, 0), new Vector3(.15f, 1.1f, 1.4f), col);
            Caja(t, new Vector3(0, .55f, .65f * s), new Vector3(1.6f, 1.1f, .15f), col);
        }
        Caja(t, new Vector3(0, .6f, -.74f), new Vector3(.25f, 1.1f, .04f), Crema);
        return t.gameObject;
    }

    public static GameObject Bote(Transform p, Vector3 pos)
    {
        if (Cat && Cat.boteBasura) return Copia(Cat.boteBasura, p, pos);
        var t = Grupo("BoteBasura", p, pos).transform;
        Color gris = Hex("8D99AE");
        P(PrimitiveType.Cylinder, t, new Vector3(0, .6f, 0), new Vector3(1.3f, .6f, 1.3f), gris);
        P(PrimitiveType.Cylinder, t, new Vector3(0, 1.2f, 0), new Vector3(1.45f, .07f, 1.45f), Oscuro);
        P(PrimitiveType.Cylinder, t, new Vector3(0, .85f, 0), new Vector3(1.34f, .08f, 1.34f), Rojo);
        // Moño y hojas navideñas al frente
        foreach (int s in new[] { -1, 1 }) Bola(t, new Vector3(.14f * s, .55f, -.66f), .22f, Verde);
        Bola(t, new Vector3(0, .55f, -.72f), .17f, Rojo);
        return t.gameObject;
    }

    // 0 = lata, 1 = bola de papel, 2 = cáscara de plátano
    public static GameObject Basura(int tipo, Transform p, Vector3 pos)
    {
        if (Cat && tipo < Cat.basura.Length && Cat.basura[tipo]) return Copia(Cat.basura[tipo], p, pos);
        var t = Grupo("Basura", p, pos).transform;
        if (tipo == 0)
        {
            var lata = Grupo("Lata", t, new Vector3(0, -.15f, 0)).transform;
            lata.localRotation = Quaternion.Euler(0, 25, 90);
            P(PrimitiveType.Cylinder, lata, Vector3.zero, new Vector3(.5f, .4f, .5f), Hex("B8C0CC"));
            P(PrimitiveType.Cylinder, lata, Vector3.zero, new Vector3(.52f, .18f, .52f), Hex("7A4E2D"));
        }
        else if (tipo == 1)
        {
            Color papel = Hex("D9D2C3");
            Bola(t, new Vector3(0, -.1f, 0), .6f, papel);
            for (int i = 0; i < 6; i++)
                Caja(t, new Vector3(Mathf.Cos(i) * .22f, -.1f + Mathf.Sin(i * 2) * .18f, Mathf.Sin(i) * .22f), Vector3.one * .28f, papel).transform.localRotation = Quaternion.Euler(i * 31, i * 57, i * 13);
        }
        else
        {
            Color piel = Hex("D9B310");
            Bola(t, new Vector3(0, -.2f, 0), .35f, piel);
            for (int i = 0; i < 4; i++)
            {
                var tira = Grupo("Tira", t, new Vector3(0, -.28f, 0)).transform;
                tira.localRotation = Quaternion.Euler(0, i * 90 + 20, 0);
                P(PrimitiveType.Sphere, tira, new Vector3(0, 0, .3f), new Vector3(.22f, .1f, .55f), piel);
                Bola(tira, new Vector3(0, 0, .57f), .1f, Madera);
            }
        }
        return t.gameObject;
    }

    // Obstáculo: túnel de jengibre que esconde lo que pasa por dentro
    public static GameObject Tunel(Transform p, Vector3 pos)
    {
        if (Cat && Cat.tunel) return Copia(Cat.tunel, p, pos);
        var t = Grupo("Tunel", p, pos).transform;
        Color jengibre = Hex("B5703C");
        foreach (int s in new[] { -1, 1 }) Caja(t, new Vector3(1.15f * s, 1f, 0), new Vector3(.2f, 2f, 2.2f), jengibre);
        Caja(t, new Vector3(0, 2.05f, 0), new Vector3(2.6f, .2f, 2.3f), jengibre);
        Caja(t, new Vector3(0, 2.2f, 0), new Vector3(2.7f, .14f, 2.4f), Blanco);
        for (int i = 0; i < 7; i++) Bola(t, new Vector3(-1.2f + i * .4f, 2.05f, -1.18f), .22f, i % 2 == 0 ? Rojo : Verde);
        foreach (int s in new[] { -1, 1 })
            for (int i = 0; i < 6; i++) Bola(t, new Vector3(1.15f * s, .2f + i * .33f, -1.12f), .3f, i % 2 == 0 ? Rojo : Blanco);
        return t.gameObject;
    }

    // Obstáculo: hielo que atrapa un regalo
    public static GameObject Hielo(Transform p, Vector3 pos)
    {
        if (Cat && Cat.hielo) return Copia(Cat.hielo, p, pos);
        var t = Grupo("Hielo", p, pos).transform;
        Color hielo = Hex("BDEBFF");
        foreach (int x in new[] { -1, 1 })
            foreach (int z in new[] { -1, 1 })
            {
                Caja(t, new Vector3(.4f * x, 0, .4f * z), new Vector3(.2f, .95f, .2f), hielo, .5f);
                Cono(t, new Vector3(.4f * x, .45f, .4f * z), .28f, .45f, hielo);
            }
        foreach (int s in new[] { -1, 1 })
        {
            Caja(t, new Vector3(0, -.3f, .43f * s), new Vector3(.95f, .2f, .1f), hielo, .5f);
            Caja(t, new Vector3(.43f * s, -.3f, 0), new Vector3(.1f, .2f, .95f), hielo, .5f);
        }
        return t.gameObject;
    }

    public const float AlturaChimenea = 3.4f;

    public static GameObject Casa(int tipo, Transform p, Vector3 pos)
    {
        if (Cat && Cat.casas != null && tipo < Cat.casas.Length && Cat.casas[tipo]) return Copia(Cat.casas[tipo], p, pos);
        var t = Grupo("Casa", p, pos).transform;
        Color muro = Hex(new[] { "C8553D", "4F86A6", "D9A441" }[tipo]);
        Caja(t, new Vector3(0, 1, 0), new Vector3(3, 2, 2.8f), muro);
        Caja(t, new Vector3(0, 2.15f, 0), new Vector3(2, .5f, 2.7f), muro);
        foreach (int s in new[] { -1, 1 })
            Caja(t, new Vector3(.82f * s, 2.45f, 0), new Vector3(2.1f, .22f, 3.2f), Blanco).transform.localRotation = Quaternion.Euler(0, 0, -34 * s);
        // Chimenea
        Caja(t, new Vector3(.9f, 2.75f, 0), new Vector3(.8f, 1.2f, .8f), Hex("8C3B3B"));
        Caja(t, new Vector3(.9f, AlturaChimenea - .05f, 0), new Vector3(1f, .14f, 1f), Blanco);
        Caja(t, new Vector3(.9f, AlturaChimenea + .025f, 0), new Vector3(.6f, .02f, .6f), Oscuro);
        Caja(t, new Vector3(0, .6f, -1.43f), new Vector3(.7f, 1.2f, .08f), Madera);
        Bola(t, new Vector3(0, 1.45f, -1.45f), .38f, Verde);
        foreach (int s in new[] { -1, 1 }) Caja(t, new Vector3(.95f * s, 1.15f, -1.43f), new Vector3(.6f, .6f, .08f), Amarillo, 1.6f);
        var cols = new[] { Rojo, Verde, Azul, Amarillo };
        for (int i = 0; i < 9; i++) Bola(t, new Vector3(-1.4f + i * .35f, 1.9f, -1.48f), .15f, cols[i % 4], 2.5f);
        return t.gameObject;
    }

    public static GameObject Trineo(Transform p, Vector3 pos)
    {
        if (Cat && Cat.trineo) return Copia(Cat.trineo, p, pos);
        var t = Grupo("Trineo", p, pos).transform;
        Caja(t, new Vector3(0, .3f, 0), new Vector3(1.7f, .25f, 2.1f), Rojo);
        foreach (int s in new[] { -1, 1 })
        {
            Caja(t, new Vector3(.82f * s, .68f, -.1f), new Vector3(.15f, .6f, 1.9f), Rojo);
            Caja(t, new Vector3(.82f * s, 1f, -.1f), new Vector3(.2f, .08f, 1.95f), Amarillo, .8f);
            Caja(t, new Vector3(.7f * s, -.15f, .05f), new Vector3(.1f, .1f, 2.5f), Amarillo, .8f);
            Bola(t, new Vector3(.7f * s, 0, 1.35f), .25f, Amarillo, .8f);
            foreach (float z in new[] { -.6f, .7f }) Caja(t, new Vector3(.7f * s, .05f, z), new Vector3(.08f, .4f, .08f), Oscuro);
        }
        Caja(t, new Vector3(0, .75f, .95f), new Vector3(1.7f, .75f, .15f), Rojo);
        // Costal de regalos
        Bola(t, new Vector3(0, .8f, -.85f), .95f, Madera);
        Caja(t, new Vector3(.3f, 1.25f, -.85f), Vector3.one * .35f, Verde);
        Caja(t, new Vector3(-.25f, 1.28f, -.8f), Vector3.one * .3f, Azul);
        return t.gameObject;
    }

    public static GameObject Reno(Transform p, Vector3 pos)
    {
        if (Cat && Cat.reno) return Copia(Cat.reno, p, pos);
        var t = Grupo("Reno", p, pos).transform;
        Color piel = Hex("A9714B");
        P(PrimitiveType.Sphere, t, new Vector3(0, .5f, 0), new Vector3(.6f, .6f, 1.1f), piel);
        Bola(t, new Vector3(0, 1.05f, .55f), .48f, piel);
        Caja(t, new Vector3(0, .78f, .42f), new Vector3(.22f, .5f, .22f), piel);
        Bola(t, new Vector3(0, 1f, .82f), .18f, Rojo, 3);
        foreach (int s in new[] { -1, 1 })
        {
            Bola(t, new Vector3(.13f * s, 1.15f, .74f), .08f, Oscuro);
            Caja(t, new Vector3(.2f * s, 1.42f, .5f), new Vector3(.07f, .5f, .07f), Crema).transform.localRotation = Quaternion.Euler(0, 0, -25 * s);
            Caja(t, new Vector3(.38f * s, 1.52f, .5f), new Vector3(.25f, .06f, .06f), Crema);
            foreach (float z in new[] { -.35f, .35f })
            {
                var pata = Grupo("Pata", t, new Vector3(.2f * s, .4f, z)).transform;
                Caja(pata, new Vector3(0, -.3f, 0), new Vector3(.13f, .6f, .13f), piel);
                Caja(pata, new Vector3(0, -.62f, 0), new Vector3(.16f, .1f, .16f), Oscuro);
            }
        }
        P(PrimitiveType.Cylinder, t, new Vector3(0, .8f, .45f), new Vector3(.34f, .05f, .34f), Verde);
        return t.gameObject;
    }
}
