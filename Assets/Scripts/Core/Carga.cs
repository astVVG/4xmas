using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

// Pantalla de carga con barra de progreso
public class Carga : MonoBehaviour
{
    static bool ocupada;

    public static void Ir(string escena)
    {
        if (ocupada) return;
        ocupada = true;
        var c = UI.Lienzo();
        c.sortingOrder = 100;
        DontDestroyOnLoad(c.gameObject);
        c.gameObject.AddComponent<Carga>().StartCoroutine(c.gameObject.GetComponent<Carga>().Cargar(escena));
    }

    IEnumerator Cargar(string escena)
    {
        var fondo = UI.Capa(transform, Arte.Noche).transform;
        UI.Texto(fondo, "Envolviendo regalos...", 60, new Vector2(0, 80), new Vector2(1200, 100));
        var barra = UI.Barra(fondo, new Vector2(0, -40), new Vector2(800, 44), Arte.Verde);
        var pct = UI.Texto(fondo, "0%", 32, new Vector2(0, -110), new Vector2(300, 50));
        Time.timeScale = 1;
        var op = SceneManager.LoadSceneAsync(escena);
        op.allowSceneActivation = false;
        float v = 0;
        while (v < 1)
        {
            v = Mathf.MoveTowards(v, Mathf.Clamp01(op.progress / .9f), Time.unscaledDeltaTime * 1.4f);
            UI.Llenar(barra, v);
            pct.text = Mathf.RoundToInt(v * 100) + "%";
            yield return null;
        }
        op.allowSceneActivation = true;
        while (!op.isDone) yield return null;
        ocupada = false;
        Destroy(gameObject);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() => ocupada = false;
}
