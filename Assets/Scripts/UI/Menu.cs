using UnityEngine;
using UnityEngine.InputSystem;

public class Menu : MonoBehaviour
{
    Canvas lienzo;
    GameObject pantalla, modelos;
    bool enInicio;

    void Start()
    {
        Time.timeScale = 1;
        Escenario.Crear(0);
        lienzo = UI.Lienzo();
        Audio.Musica("menu");
        Inicio();
    }

    void Update()
    {
        if (modelos)
            foreach (Transform m in modelos.transform) m.localRotation = Quaternion.Euler(0, Mathf.Sin(Time.time * 1.5f + m.localPosition.x) * 20, 0);
        if (!enInicio && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Inicio();
    }

    Transform Nueva(string titulo, float oscuro = .55f)
    {
        if (pantalla) Destroy(pantalla);
        if (modelos) Destroy(modelos);
        enInicio = false;
        pantalla = UI.Capa(lienzo.transform, new Color(.05f, .07f, .16f, oscuro));
        UI.Texto(pantalla.transform, titulo, 82, new Vector2(0, 390), new Vector2(1700, 120), Arte.Amarillo);
        return pantalla.transform;
    }

    void Personajes3D(int soloUno = -1)
    {
        modelos = new GameObject("Modelos");
        for (int i = 0; i < 3; i++)
        {
            if (soloUno >= 0 && i != soloUno) continue;
            float x = soloUno >= 0 ? -4.2f : (i - 1) * 3.3f;
            var m = Arte.Personaje(i, modelos.transform, new Vector3(x, soloUno >= 0 ? .2f : 2.2f, -3.5f));
            if (soloUno < 0) m.transform.localScale = Vector3.one * .9f;
        }
    }

    void Inicio()
    {
        var p = Nueva("La Fábrica de Juguetes", .25f);
        enInicio = true;
        UI.Texto(p, "¡Ayuda a clasificar los regalos antes de Navidad!", 36, new Vector2(0, 300), new Vector2(1500, 60));
        UI.Boton(p, "Jugar", new Vector2(0, 80), new Vector2(460, 90), Arte.Verde, ElegirNivel);
        UI.Boton(p, "Personajes", new Vector2(0, -30), new Vector2(460, 90), Arte.Rojo, ElegirPersonaje);
        UI.Boton(p, "Cómo jugar", new Vector2(0, -140), new Vector2(460, 90), Arte.Azul, Ayuda);
        UI.Boton(p, Audio.Silencio ? "Sonido: no" : "Sonido: sí", new Vector2(0, -250), new Vector2(460, 90), Arte.Oscuro, () => { Audio.Silencio = !Audio.Silencio; Inicio(); });
        UI.Boton(p, "Salir", new Vector2(0, -360), new Vector2(460, 90), Arte.Oscuro, () =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });
        Personajes3D(Datos.Personaje);
    }

    void Ayuda()
    {
        var p = Nueva("Cómo jugar", .85f);
        UI.Texto(p, Datos.Instrucciones, 34, new Vector2(0, 0), new Vector2(1600, 620));
        UI.Boton(p, "Volver", new Vector2(0, -400), new Vector2(360, 90), Arte.Verde, Inicio);
    }

    void ElegirPersonaje()
    {
        var p = Nueva("Elige tu ayudante", .15f);
        for (int i = 0; i < 3; i++)
        {
            int n = i;
            float x = (i - 1) * 450;
            bool sel = Datos.Personaje == i;
            UI.Boton(p, (sel ? "★ " : "") + Datos.Nombres[i], new Vector2(x, -190), new Vector2(400, 90), sel ? Arte.Verde : Arte.Rojo, () => { Datos.Personaje = n; ElegirPersonaje(); });
            UI.Texto(p, Datos.Poderes[i], 32, new Vector2(x, -290), new Vector2(400, 90));
        }
        UI.Boton(p, "Volver", new Vector2(0, -420), new Vector2(360, 80), Arte.Azul, Inicio);
        Personajes3D();
    }

    void ElegirNivel()
    {
        var p = Nueva("Elige un nivel", .7f);
        for (int i = 0; i < 3; i++)
        {
            int n = i + 1;
            bool abierto = n <= Datos.Desbloqueado;
            float x = (i - 1) * 480;
            var b = UI.Boton(p, "Nivel " + n + "\n" + Datos.Niveles[i], new Vector2(x, 40), new Vector2(420, 220), abierto ? (i == 0 ? Arte.Verde : i == 1 ? Arte.Azul : Arte.Rojo) : Arte.Oscuro, () => Carga.Ir("Nivel" + n));
            b.interactable = abierto;
            UI.Texto(p, abierto ? Datos.Colores[i] + " colores · " + Datos.Meta[i] + " regalos\nRécord: " + PlayerPrefs.GetInt("record" + n, 0) : "Bloqueado\nGana el nivel anterior", 30, new Vector2(x, -130), new Vector2(420, 100));
        }
        var bonus = UI.Boton(p, Datos.Bonus ? "★ Bonus: entrega en trineo ★" : "Bonus: gana el nivel 3", new Vector2(0, -260), new Vector2(760, 100), Datos.Bonus ? Arte.Hex("B8860B") : Arte.Oscuro, () => Carga.Ir("Bonus"));
        bonus.interactable = Datos.Bonus;
        UI.Boton(p, "Volver", new Vector2(0, -400), new Vector2(360, 90), Arte.Oscuro, Inicio);
    }
}
