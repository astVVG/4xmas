using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Nivel : MonoBehaviour
{
    public int numero = 1;

    class Regalo { public Transform t; public int color; public bool basura; public Transform hielo; public float vuelo; public Vector3 desde; public int destino; }
    class Chispa { public Transform t; public Vector3 v; public float vida; }

    const float Inicio = 10f, Fin = -2f, Altura = 1.05f;
    static readonly string[] NombreColor = { "ROJO", "VERDE", "AZUL", "AMARILLO" };

    readonly List<Regalo> banda = new List<Regalo>(), volando = new List<Regalo>();
    readonly List<Chispa> chispas = new List<Chispa>();
    readonly List<Transform> rayas = new List<Transform>();
    Color[] paleta;
    Transform[] cajas;
    int[] flechas;           // 0 izq, 1 abajo, 2 arriba, 3 der
    float[] rebote;
    Transform ayudante;
    int Bote => flechas.Length;     // índice del bote de basura (la última "caja")
    int salidas;
    float reloj, ventisca;
    Image niebla;

    int idx, total, resueltos, aciertos, vidas, maxVidas, puntos, combo, rapidez = 1;
    float velocidad, espera = 2.5f, tAviso, tSalto, tDano;
    bool pausado, terminado;

    Canvas lienzo;
    GameObject overlay;
    Image[] corazones;
    Image barraNivel, barraRapidez, barraPeligro, destello;
    Text tProgreso, tPuntos, tCombo, tRapidez, tAvisoTexto;

    void Start()
    {
        Time.timeScale = 1;
        idx = Mathf.Clamp(numero - 1, 0, 2);
        total = Datos.Meta[idx];
        maxVidas = vidas = Datos.Personaje == 0 ? 4 : 3;
        velocidad = Datos.Velocidad[idx] * (Datos.Personaje == 2 ? .85f : 1);
        paleta = new[] { Arte.Rojo, Arte.Verde, Arte.Azul, Arte.Amarillo };
        flechas = idx == 0 ? new[] { 0, 3 } : idx == 1 ? new[] { 0, 1, 3 } : new[] { 0, 1, 2, 3 };
        Escenario.Crear(idx);
        Fabrica();
        Marcador();
        Audio.Musica("nivel" + numero);
        Aviso("Nivel " + numero + ": " + Datos.Niveles[idx] + "\n¡Prepárate!", 2.3f);
    }

    void Fabrica()
    {
        var t = new GameObject("Fabrica").transform;
        float largo = Inicio - Fin + 1, medio = (Inicio + Fin) / 2;
        Arte.Caja(t, new Vector3(0, .3f, medio), new Vector3(1.7f, .6f, largo), Arte.Oscuro);
        foreach (int s in new[] { -1, 1 })
            Arte.Caja(t, new Vector3(.95f * s, .55f, medio), new Vector3(.2f, .35f, largo), Arte.Rojo);
        for (int i = 0; i < 13; i++)
            rayas.Add(Arte.Caja(t, new Vector3(0, .61f, Fin + i), new Vector3(1.65f, .03f, .15f), Arte.Hex("5C6078")).transform);
        // Máquina de donde salen los regalos
        Arte.Caja(t, new Vector3(0, 2.3f, Inicio + .7f), new Vector3(3, 1.6f, 1.6f), Arte.Verde);
        foreach (int s in new[] { -1, 1 }) Arte.Caja(t, new Vector3(1.25f * s, .8f, Inicio + .7f), new Vector3(.5f, 1.6f, 1.6f), Arte.Verde);
        Arte.Bola(t, new Vector3(0, 3.4f, Inicio + .5f), .7f, Arte.Amarillo, 2.5f);
        // Marca del final de la banda
        Arte.Caja(t, new Vector3(0, .63f, Fin - .35f), new Vector3(1.7f, .05f, .25f), Arte.Amarillo, 1.5f);

        int n = flechas.Length + 1;
        cajas = new Transform[n];
        rebote = new float[n];
        for (int i = 0; i < n; i++)
        {
            var pos = new Vector3((i - (n - 1) / 2f) * 2.3f, 0, -4.3f);
            cajas[i] = (i == Bote ? Arte.Bote(t, pos) : Arte.CajaColor(i, t, pos)).transform;
        }
        // Obstáculo del nivel 1 en adelante: túnel que esconde los regalos
        Arte.Tunel(t, new Vector3(0, 0, idx == 0 ? 5f : 4.3f));
        ayudante = Arte.Personaje(Datos.Personaje, t, new Vector3(-3.4f, 0, .3f)).transform;
    }

    void Marcador()
    {
        lienzo = UI.Lienzo();
        var r = lienzo.transform;
        Vector2 ai = new Vector2(0, 1), ad = new Vector2(1, 1), ac = new Vector2(.5f, 1), ab = new Vector2(.5f, 0);
        destello = UI.Capa(r, Color.clear).GetComponent<Image>();
        destello.raycastTarget = false;
        niebla = UI.Capa(r, Color.clear).GetComponent<Image>();
        niebla.raycastTarget = false;

        UI.Panel(r, new Vector2(220, -95), new Vector2(400, 150), new Color(0, 0, 0, .45f), ai);
        UI.Texto(r, Datos.Nombres[Datos.Personaje], 30, new Vector2(220, -55), new Vector2(380, 40), null, ai);
        corazones = new Image[maxVidas];
        for (int i = 0; i < maxVidas; i++)
        {
            corazones[i] = UI.Panel(r, new Vector2(220 + (i - (maxVidas - 1) / 2f) * 80, -118), new Vector2(68, 68), Arte.Rojo, ai);
            corazones[i].sprite = UI.Corazon;
            corazones[i].type = Image.Type.Simple;
        }

        tProgreso = UI.Texto(r, "", 34, new Vector2(0, -40), new Vector2(700, 44), null, ac);
        barraNivel = UI.Barra(r, new Vector2(0, -85), new Vector2(600, 30), Arte.Verde, ac);
        barraPeligro = UI.Barra(r, new Vector2(0, -125), new Vector2(600, 16), Arte.Amarillo, ac);

        UI.Panel(r, new Vector2(-220, -110), new Vector2(400, 180), new Color(0, 0, 0, .45f), ad);
        tPuntos = UI.Texto(r, "", 40, new Vector2(-220, -55), new Vector2(380, 50), Arte.Amarillo, ad);
        tCombo = UI.Texto(r, "", 28, new Vector2(-220, -97), new Vector2(380, 40), null, ad);
        tRapidez = UI.Texto(r, "", 28, new Vector2(-220, -137), new Vector2(380, 40), null, ad);
        barraRapidez = UI.Barra(r, new Vector2(-220, -172), new Vector2(340, 18), Arte.Rojo, ad);

        UI.Boton(r, "Pausa", new Vector2(-110, 70), new Vector2(180, 80), Arte.Oscuro, Pausar, new Vector2(1, 0));

        var simbolos = new[] { "←", "↓", "↑", "→" };
        int n = flechas.Length + 1;
        for (int i = 0; i < n; i++)
        {
            int c = i;
            string etiqueta = i == Bote ? "Espacio\nBASURA" : simbolos[flechas[i]] + "  " + NombreColor[i];
            Color col = i == Bote ? Arte.Hex("5C677D") : paleta[i] * .85f + Color.black * .15f;
            UI.Boton(r, etiqueta, new Vector2((i - (n - 1) / 2f) * 290, 70), new Vector2(270, 100), col, () => Enviar(c), ab);
        }
        tAvisoTexto = UI.Texto(r, "", 70, new Vector2(0, 190), new Vector2(1500, 220), Arte.Amarillo);
        Refrescar();
    }

    void Refrescar()
    {
        for (int i = 0; i < maxVidas; i++) corazones[i].color = i < vidas ? Arte.Rojo : new Color(1, 1, 1, .18f);
        tProgreso.text = "Regalos: " + aciertos + " / " + total;
        tPuntos.text = "Puntos: " + puntos;
        tCombo.text = combo > 1 ? "Combo x" + combo : "";
        tRapidez.text = "Velocidad " + rapidez;
        UI.Llenar(barraNivel, aciertos / (float)total);
        UI.Llenar(barraRapidez, rapidez / 6f);
    }

    void Aviso(string s, float dur = 1.5f) { tAvisoTexto.text = s; tAviso = dur; }

    void Update()
    {
        var k = Keyboard.current;
        if (k != null && !terminado && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame))
        {
            if (pausado) Reanudar(); else Pausar();
        }
        float dt = Time.deltaTime;
        Animar(dt);
        if (pausado || terminado) return;

        if (k != null)
        {
            var teclas = new[] { k.leftArrowKey, k.downArrowKey, k.upArrowKey, k.rightArrowKey };
            for (int i = 0; i < flechas.Length; i++)
                if (teclas[flechas[i]].wasPressedThisFrame) { Enviar(i); break; }
            if (k.spaceKey.wasPressedThisFrame) Enviar(Bote);
        }
        if (terminado) return;

        // Se necesitan tantos regalos acertados como la meta; los fallos se reponen.
        espera -= dt;
        int pendientes = 0;
        foreach (var r in banda) if (!r.basura) pendientes++;
        if (espera <= 0 && aciertos + pendientes < total)
        {
            Aparecer();
            espera = Mathf.Max(2.6f, 4.2f - idx * .3f) / velocidad;
        }

        // Obstáculo del nivel 3: ventisca que nubla la vista
        if (idx == 2)
        {
            reloj += dt;
            if (reloj > 14) { reloj = 0; ventisca = 3; Aviso("¡Ventisca!", 1.2f); Audio.Sfx("hielo"); }
        }
        ventisca = Mathf.Max(0, ventisca - dt);
        niebla.color = new Color(.85f, .92f, 1, Mathf.Clamp01(Mathf.Min(ventisca, 3 - ventisca)) * .55f);

        foreach (var r in banda) r.t.position += Vector3.back * velocidad * dt;
        float cercania = banda.Count > 0 ? Mathf.InverseLerp(Inicio, Fin, banda[0].t.position.z) : 0;
        UI.Llenar(barraPeligro, cercania);
        barraPeligro.color = Color.Lerp(Arte.Amarillo, Arte.Rojo, cercania);

        if (banda.Count > 0 && banda[0].t.position.z <= Fin - .35f)
        {
            var r = banda[0];
            banda.RemoveAt(0);
            Chispas(r.t.position, Arte.Blanco);
            Destroy(r.t.gameObject);
            Fallo(r.basura ? "¡La basura se coló!" : "¡Se cayó un regalo!");
        }
    }

    void Aparecer()
    {
        salidas++;
        var inicio = new Vector3(0, Altura, Inicio);
        // El tercero siempre es basura y, desde el nivel 2, el quinto viene congelado
        bool basura = salidas == 3 || (salidas > 3 && Random.value < .2f);
        int color = basura ? Bote : Random.Range(0, flechas.Length);
        var g = (basura ? Arte.Basura(Random.Range(0, 3), null, inicio) : Arte.Regalo(null, paleta[color], Arte.Crema)).transform;
        g.position = inicio;
        var nuevo = new Regalo { t = g, color = color, basura = basura };
        if (!basura && idx >= 1 && (salidas == 5 || (salidas > 5 && Random.value < .18f)))
            nuevo.hielo = Arte.Hielo(g, Vector3.zero).transform;
        banda.Add(nuevo);
        if (salidas == 3) Aviso("¡Basura!\nEnvíala al bote con Espacio", 2.2f);
        else if (nuevo.hielo && salidas == 5) Aviso("¡Regalo congelado!\nPulsa una vez para romper el hielo", 2.2f);
    }

    void Enviar(int caja)
    {
        if (pausado || terminado || banda.Count == 0) return;
        var r = banda[0];
        if (r.hielo)
        {
            // El primer intento solo rompe el hielo
            Chispas(r.t.position, Arte.Hex("BDEBFF"));
            Destroy(r.hielo.gameObject);
            r.hielo = null;
            Audio.Sfx("hielo");
            return;
        }
        banda.RemoveAt(0);
        r.destino = caja; r.desde = r.t.position;
        volando.Add(r);
        tSalto = .35f;
        if (r.basura && r.color == caja)
        {
            combo++;
            puntos += Datos.Personaje == 1 ? 15 : 10;
            Audio.Sfx("basura");
        }
        else if (r.color == caja)
        {
            aciertos++; resueltos++; combo++;
            int g = 10 * Mathf.Min(combo, 5);
            puntos += Datos.Personaje == 1 ? g * 3 / 2 : g;
            Audio.Sfx("bien");
            if (aciertos >= total) { Refrescar(); Terminar(true); return; }
            if (aciertos % 5 == 0)
            {
                rapidez++;
                velocidad *= 1.13f;
                Audio.Tono(1 + (rapidez - 1) * .025f);
                Audio.Sfx("rapido");
                Aviso("¡Más rápido!\nVelocidad " + rapidez);
            }
            else if (combo == 5) Aviso("¡Genial! Combo x5", 1);
        }
        else Fallo(r.basura ? "¡Eso va a la basura!" : caja == Bote ? "¡No tires los regalos!" : "¡Ese color no era!");
        Refrescar();
    }

    void Fallo(string motivo)
    {
        combo = 0; vidas--; tDano = .5f;
        Audio.Sfx("mal");
        Aviso(vidas == 1 ? motivo + "\n¡Último corazón!" : motivo, 1.2f);
        Refrescar();
        if (vidas <= 0) Terminar(false);
    }

    void Chispas(Vector3 p, Color c)
    {
        for (int i = 0; i < 16; i++)
        {
            var g = Arte.Bola(null, p, .16f, i % 3 == 0 ? Arte.Amarillo : c, 2f).transform;
            chispas.Add(new Chispa { t = g, v = new Vector3(Random.Range(-2.5f, 2.5f), Random.Range(2f, 6f), Random.Range(-2.5f, 2.5f)), vida = .8f });
        }
    }

    void Animar(float dt)
    {
        if (!pausado)
        {
            if (!terminado)
                foreach (var s in rayas)
                {
                    var p = s.position;
                    p.z -= velocidad * dt;
                    if (p.z < Fin) p.z += 12;
                    s.position = p;
                }
            tAviso -= dt;
            tDano -= dt;
        }
        for (int i = volando.Count - 1; i >= 0; i--)
        {
            var r = volando[i];
            r.vuelo += dt / .4f;
            var meta = cajas[r.destino].position + Vector3.up * .8f;
            var p = Vector3.Lerp(r.desde, meta, r.vuelo);
            p.y += Mathf.Sin(Mathf.Clamp01(r.vuelo) * Mathf.PI) * 2;
            r.t.position = p;
            r.t.Rotate(0, 500 * dt, 200 * dt);
            if (r.vuelo < 1) continue;
            if (r.color == r.destino) { Chispas(meta, r.basura ? Arte.Verde : paleta[r.color]); rebote[r.destino] = .3f; }
            Destroy(r.t.gameObject);
            volando.RemoveAt(i);
        }
        for (int i = chispas.Count - 1; i >= 0; i--)
        {
            var c = chispas[i];
            c.vida -= dt;
            c.v += Vector3.down * 10 * dt;
            c.t.position += c.v * dt;
            c.t.localScale = Vector3.one * Mathf.Max(0, c.vida) * .2f;
            if (c.vida <= 0) { Destroy(c.t.gameObject); chispas.RemoveAt(i); }
        }
        for (int i = 0; i < cajas.Length; i++)
        {
            rebote[i] = Mathf.Max(0, rebote[i] - dt);
            cajas[i].localScale = Vector3.one * (1 + Mathf.Sin(rebote[i] / .3f * Mathf.PI) * .18f);
        }
        tSalto = Mathf.Max(0, tSalto - dt);
        float y = Mathf.Sin(tSalto / .35f * Mathf.PI) * .7f + Mathf.Abs(Mathf.Sin(Time.time * 3)) * .08f;
        ayudante.position = new Vector3(-3.4f, y, .3f);
        ayudante.rotation = Quaternion.Euler(0, -25, tDano > 0 ? Mathf.Sin(Time.time * 40) * 8 : 0);
        destello.color = new Color(.9f, .1f, .15f, Mathf.Clamp01(tDano) * .6f);
        if (terminado) niebla.color = Color.clear;
        tAvisoTexto.enabled = tAviso > 0 && !pausado && !terminado;
        tAvisoTexto.transform.localScale = Vector3.one * (1 + Mathf.Max(0, tAviso - 1.2f) * .3f);
    }

    Transform Ventana(string titulo)
    {
        if (overlay) Destroy(overlay);
        overlay = UI.Capa(lienzo.transform, new Color(.04f, .06f, .14f, .85f));
        UI.Texto(overlay.transform, titulo, 80, new Vector2(0, 390), new Vector2(1600, 120), Arte.Amarillo);
        return overlay.transform;
    }

    void Pausar()
    {
        if (terminado) return;
        pausado = true;
        Time.timeScale = 0;
        var p = Ventana("Pausa");
        UI.Boton(p, "Continuar", new Vector2(0, 180), new Vector2(460, 90), Arte.Verde, Reanudar);
        UI.Boton(p, "Cómo jugar", new Vector2(0, 70), new Vector2(460, 90), Arte.Azul, AyudaPausa);
        UI.Boton(p, "Reiniciar nivel", new Vector2(0, -40), new Vector2(460, 90), Arte.Rojo, () => Carga.Ir("Nivel" + numero));
        UI.Boton(p, Audio.Silencio ? "Sonido: no" : "Sonido: sí", new Vector2(0, -150), new Vector2(460, 90), Arte.Oscuro, () => { Audio.Silencio = !Audio.Silencio; Pausar(); });
        UI.Boton(p, "Menú principal", new Vector2(0, -260), new Vector2(460, 90), Arte.Oscuro, () => Carga.Ir("Menu"));
    }

    void AyudaPausa()
    {
        var p = Ventana("Cómo jugar");
        UI.Texto(p, Datos.Instrucciones, 34, new Vector2(0, 0), new Vector2(1600, 620));
        UI.Boton(p, "Volver", new Vector2(0, -400), new Vector2(360, 90), Arte.Verde, Pausar);
    }

    void Reanudar()
    {
        pausado = false;
        Time.timeScale = 1;
        if (overlay) Destroy(overlay);
    }

    void Terminar(bool gano)
    {
        terminado = true;
        Audio.Tono(1);
        Audio.Sfx(gano ? "ganar" : "perder");
        if (gano) Datos.Desbloqueado = Mathf.Max(Datos.Desbloqueado, Mathf.Min(3, numero + 1));
        if (gano && numero == 3) Datos.Bonus = true;
        if (puntos > PlayerPrefs.GetInt("record" + numero, 0)) PlayerPrefs.SetInt("record" + numero, puntos);
        PlayerPrefs.Save();
        var p = Ventana(gano ? (numero == 3 ? "¡Salvaste la Navidad!" : "¡Nivel superado!") : "¡Oh, no! Sin corazones");
        UI.Texto(p, "Regalos: " + aciertos + " / " + total + "\nPuntos: " + puntos + "\nRécord: " + PlayerPrefs.GetInt("record" + numero, 0), 46, new Vector2(0, 150), new Vector2(900, 220));
        if (gano && numero == 3) UI.Boton(p, "¡Bonus: entregar!", new Vector2(0, -60), new Vector2(460, 90), Arte.Verde, () => Carga.Ir("Bonus"));
        if (gano && numero < 3) UI.Boton(p, "Siguiente nivel", new Vector2(0, -60), new Vector2(460, 90), Arte.Verde, () => Carga.Ir("Nivel" + (numero + 1)));
        UI.Boton(p, "Jugar otra vez", new Vector2(0, -170), new Vector2(460, 90), Arte.Rojo, () => Carga.Ir("Nivel" + numero));
        UI.Boton(p, "Menú principal", new Vector2(0, -280), new Vector2(460, 90), Arte.Oscuro, () => Carga.Ir("Menu"));
    }

    void OnApplicationFocus(bool foco)
    {
        if (!foco && !pausado && !terminado && lienzo) Pausar();
    }
}
