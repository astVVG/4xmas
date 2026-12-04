using UnityEngine;
using UnityEditor;
using System;
using System.IO;

// Convierte los modelos hechos por código en prefabs. No pisa los que ya existan.
public static class GeneradorPrefabs
{
    const string Carpeta = "Assets/Prefabs/", Materiales = "Assets/Materials/", RutaCatalogo = "Assets/Resources/Catalogo.asset";
    static readonly string[] Colores = { "Rojo", "Verde", "Azul", "Amarillo" };

    [MenuItem("Fábrica Navidad/Crear prefabs que falten")]
    public static void Crear()
    {
        Directory.CreateDirectory(Carpeta);
        Directory.CreateDirectory(Materiales);
        Directory.CreateDirectory("Assets/Resources");
        AssetDatabase.Refresh();
        Arte.LimpiarCache();
        Arte.Generando = true;
        Arte.GuardarMaterial = (m, k) =>
        {
            var ruta = Materiales + "M_" + k.Replace('.', '_').Replace(',', '_') + ".mat";
            var ya = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if (ya) return ya;
            AssetDatabase.CreateAsset(m, ruta);
            return m;
        };
        Arte.GuardarMalla = m =>
        {
            var ruta = Carpeta + "MallaCono.asset";
            var ya = AssetDatabase.LoadAssetAtPath<Mesh>(ruta);
            if (ya) return ya;
            AssetDatabase.CreateAsset(m, ruta);
            return m;
        };
        try
        {
            var c = AssetDatabase.LoadAssetAtPath<Catalogo>(RutaCatalogo);
            if (!c)
            {
                c = ScriptableObject.CreateInstance<Catalogo>();
                AssetDatabase.CreateAsset(c, RutaCatalogo);
            }
            var cols = new[] { Arte.Rojo, Arte.Verde, Arte.Azul, Arte.Amarillo };
            c.regalos = new GameObject[4];
            c.cajas = new GameObject[4];
            for (int i = 0; i < 4; i++)
            {
                int n = i;
                c.regalos[i] = Prefab("Regalo" + Colores[i], () => Arte.Regalo(null, cols[n], Arte.Crema));
                c.cajas[i] = Prefab("Caja" + Colores[i], () => Arte.CajaColor(n, null, Vector3.zero));
            }
            var nombres = new[] { "Santa", "ElfaChispa", "MunecoCopo" };
            var basuras = new[] { "BasuraLata", "BasuraPapel", "BasuraPlatano" };
            c.personajes = new GameObject[3];
            c.basura = new GameObject[3];
            for (int i = 0; i < 3; i++)
            {
                int n = i;
                c.personajes[i] = Prefab(nombres[i], () => Arte.Personaje(n, null, Vector3.zero));
                c.basura[i] = Prefab(basuras[i], () => Arte.Basura(n, null, Vector3.zero));
            }
            var colorCasa = new[] { "CasaRoja", "CasaAzul", "CasaAmarilla" };
            c.casas = new GameObject[3];
            for (int i = 0; i < 3; i++)
            {
                int n = i;
                c.casas[i] = Prefab(colorCasa[i], () => Arte.Casa(n, null, Vector3.zero));
            }
            c.trineo = Prefab("Trineo", () => Arte.Trineo(null, Vector3.zero));
            c.reno = Prefab("Reno", () => Arte.Reno(null, Vector3.zero));
            c.pino = Prefab("Pino", () => Arte.Pino(null, Vector3.zero, 1));
            c.boteBasura = Prefab("BoteBasura", () => Arte.Bote(null, Vector3.zero));
            c.tunel = Prefab("ObstaculoTunel", () => Arte.Tunel(null, Vector3.zero));
            c.hielo = Prefab("ObstaculoHielo", () => Arte.Hielo(null, Vector3.zero));
            EditorUtility.SetDirty(c);
            AssetDatabase.SaveAssets();
        }
        finally
        {
            Arte.Generando = false;
            Arte.GuardarMaterial = null;
            Arte.GuardarMalla = null;
            Arte.LimpiarCache();
        }
        File.AppendAllText("Logs/fabrica_report.txt", "PREFABS\n");
    }

    static GameObject Prefab(string nombre, Func<GameObject> crear)
    {
        var ruta = Carpeta + nombre + ".prefab";
        var ya = AssetDatabase.LoadAssetAtPath<GameObject>(ruta);
        if (ya) return ya;
        var g = crear();
        g.name = nombre;
        var p = PrefabUtility.SaveAsPrefabAsset(g, ruta);
        UnityEngine.Object.DestroyImmediate(g);
        return p;
    }
}
