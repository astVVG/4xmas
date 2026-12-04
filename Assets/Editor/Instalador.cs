using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;
using System.Linq;

// Crea materiales y escenas la primera vez, y guarda un registro de errores en Logs/.
[InitializeOnLoad]
public static class Instalador
{
    const string Materiales = "Assets/Resources/Materials/";
    const string Registro = "Logs/fabrica_report.txt";
    static readonly string[] Escenas = { "Menu", "Nivel1", "Nivel2", "Nivel3", "Bonus" };

    static Instalador()
    {
        Application.logMessageReceived += (msg, pila, tipo) =>
        {
            if (tipo == LogType.Error || tipo == LogType.Exception) File.AppendAllText(Registro, tipo + ": " + msg + "\n" + pila + "\n");
        };
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (Escenas.Any(n => !File.Exists(Ruta(n)))) Instalar();
            GeneradorPrefabs.Crear();
            if (!EditorBuildSettings.scenes.Select(e => e.path).SequenceEqual(Escenas.Select(Ruta))) RegistrarEscenas();
        };
    }

    static string Ruta(string n) => "Assets/Scenes/" + n + ".unity";

    [MenuItem("Fábrica Navidad/Crear escenas que falten")]
    public static void Instalar()
    {
        Directory.CreateDirectory("Assets/Scenes");
        AssetDatabase.Refresh();
        Material("Base", false);
        Material("Brillo", true);

        foreach (var n in Escenas)
        {
            if (File.Exists(Ruta(n))) continue;   // no pisa escenas ya editadas
            var s = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Additive);
            SceneManager.SetActiveScene(s);
            var g = new GameObject(n);
            if (n == "Menu") g.AddComponent<Menu>();
            else if (n == "Bonus") g.AddComponent<Bonus>();
            else g.AddComponent<Nivel>().numero = n[n.Length - 1] - '0';
            EditorSceneManager.SaveScene(s, Ruta(n));
            EditorSceneManager.CloseScene(s, true);
        }

        RegistrarEscenas();
        AssetDatabase.SaveAssets();
        if (!SceneManager.GetActiveScene().isDirty) EditorSceneManager.OpenScene(Ruta("Menu"));
        File.AppendAllText(Registro, "INSTALADO\n");
        Debug.Log("Fábrica Navidad lista: abre Assets/Scenes/Menu y presiona Play.");
    }

    [MenuItem("Fábrica Navidad/Desbloquear bonus (para probar)")]
    static void DesbloquearBonus()
    {
        Datos.Bonus = true;
        PlayerPrefs.Save();
        Debug.Log("Bonus desbloqueado.");
    }

    static void RegistrarEscenas() =>
        EditorBuildSettings.scenes = Escenas.Select(n => new EditorBuildSettingsScene(Ruta(n), true)).ToArray();

    static void Material(string nombre, bool emisivo)
    {
        Directory.CreateDirectory(Materiales);
        var ruta = Materiales + nombre + ".mat";
        if (File.Exists(ruta)) return;
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        if (emisivo)
        {
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            m.SetColor("_EmissionColor", Color.white);
        }
        AssetDatabase.CreateAsset(m, ruta);
    }
}
