using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections.Generic;

// Nivel bonus: volar el trineo y soltar regalos en las chimeneas.
public class Bonus : MonoBehaviour
{
    class Casa { public Transform t, guia; public bool entregada, pasada; public Vector3 Chimenea => t.position + new Vector3(.9f, Arte.AlturaChimenea, 0); }
    class Caida { public Transform t; public Vector3 v; }
    class Chispa { public Transform t; public Vector3 v; public float vida; }

    const int TotalCasas = 18;
    const float Separacion = 16, Gravedad = 14;
    const float VelocidadLateral = 17, Punteria = 1.5f;   // para ajustar la dificultad

    readonly List<Casa> casas = new List<Casa>();
    readonly List<Caida> caidas = new List<Caida>();
    readonly List<Chispa> chispas = new List<Chispa>();
    readonly List<Transform> renos = new List<Transform>();
    Transform trineo, personaje, enMano, marcador, nieve;
    Transform[] copos;
    Camera cam;

    Vector3 pos = new Vector3(0, 7.5f, 0), destino = new Vector3(0, 7.5f, 0);
    float velocidad = 7.5f, recarga, tFeliz, tTriste, tLanzar, tAviso, tGlobo;
    int regalos = 26, entregas, puntos, racha;
    bool pausado = true, terminado, camaraCerca;

    Canvas lienzo;
    GameObject overlay;
    Image barraViaje;
    Text tRegalos, tCasas, tPuntos, tCentro, tGloboTexto;
    RectTransform globo;

    void Start()
    {
        Time.timeScale = 1;
        cam = Escenario.Ambiente(gameObject, 1);
        Pueblo();
        Vehiculo();
        Marcador();
        Audio.Musica("bonus");
        var p = Ventana("¡Bonus: Noche de entregas!");
        UI.Texto(p, "Suelta los regalos dentro de las chimeneas. El regalo cae con el impulso del trineo:\nel círculo del suelo marca dónde va a caer. Cuando se ponga VERDE, ¡suéltalo!\n\n" +
            "Flechas o mouse: mover el trineo (también subir y bajar)\nEspacio o clic: soltar regalo\nC: cambiar de cámara\nEsc o P: pausa", 36, new Vector2(0, 40), new Vector2(1600, 500));
        UI.Boton(p, "¡Despegar!", new Vector2(0, -340), new Vector2(460, 100), Arte.Verde, Reanudar);
        ActualizarCamara(1);
    }

    void Pueblo()
    {
        var t = new GameObject("Pueblo").transform;
        float largo = TotalCasas * Separacion + 100;
        Arte.Caja(t, new Vector3(0, -.5f, largo / 2 - 30), new Vector3(90, 1, largo), Arte.Hex("DCE8F5"));
        Arte.Caja(t, new Vector3(0, .01f, largo / 2 - 30), new Vector3(2.5f, .02f, largo), Arte.Hex("9FB3CC"));
        for (int i = 0; i < TotalCasas; i++)
        {
            // Siempre a un lado del camino, nunca encima
            float x = (Random.value < .5f ? -1 : 1) * Random.Range(3.8f, 5.4f);
            var c = new Casa { t = Arte.Casa(i % 3, t, new Vector3(x, 0, 28 + i * Separacion)).transform };
            c.guia = Arte.Bola(t, c.Chimenea + Vector3.up * 1.2f, .45f, Arte.Amarillo, 3).transform;
            casas.Add(c);
        }
        for (float z = -10; z < largo - 40; z += 5.5f)
            foreach (int s in new[] { -1, 1 })
            {
                Arte.Pino(t, new Vector3(s * Random.Range(10f, 15f), 0, z), Random.Range(.8f, 1.6f));
                if (Random.value < .35f)
                {
                    var f = new Vector3(s * 8.6f, 0, z + 2.5f);
                    Arte.P(PrimitiveType.Cylinder, t, f + Vector3.up, new Vector3(.14f, 1, .14f), Arte.Oscuro);
                    Arte.Bola(t, f + Vector3.up * 2.15f, .4f, Arte.Amarillo, 3);
                }
            }
        // Luna y estrellas viajan con la cámara
        var cielo = new GameObject("Cielo").transform;
        cielo.SetParent(cam.transform, false);
        Arte.Bola(cielo, new Vector3(24, 25, 70), 5, Arte.Crema, 1.5f);
        for (int i = 0; i < 60; i++) Arte.Bola(cielo, new Vector3(Random.Range(-55f, 55f), Random.Range(26f, 36f), 80), Random.Range(.15f, .35f), Arte.Blanco, 2);
        nieve = new GameObject("Nieve").transform;
        copos = new Transform[160];
        for (int i = 0; i < copos.Length; i++)
            copos[i] = Arte.Bola(nieve, new Vector3(Random.Range(-14f, 14f), Random.Range(0f, 14f), Random.Range(-8f, 30f)), Random.Range(.04f, .1f), Arte.Blanco, .8f).transform;
    }

    void Vehiculo()
    {
        trineo = new GameObject("Vuelo").transform;
        Arte.Trineo(trineo, Vector3.zero);
        personaje = Arte.Personaje(Datos.Personaje, trineo, new Vector3(0, .35f, -.2f)).transform;
        personaje.localScale *= .75f;
        enMano = Arte.Regalo(trineo, Arte.Rojo, Arte.Crema).transform;
        enMano.localScale *= .55f;
        for (int i = 0; i < 2; i++)
        {
            var reno = Arte.Reno(trineo, new Vector3(i == 0 ? -.55f : .55f, .2f, 2.7f + i * .5f)).transform;
            renos.Add(reno);
            Arte.Caja(trineo, new Vector3(reno.localPosition.x * .8f, .6f, 1.7f), new Vector3(.05f, .05f, 1.8f), Arte.Madera);
        }
        trineo.position = pos;
        marcador = new GameObject("Marcador").transform;
        for (int i = 0; i < 12; i++)
        {
            float a = i * Mathf.PI / 6;
            Arte.Bola(marcador, new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * .95f, .2f, Arte.Blanco, 2);
        }
    }

    void Marcador()
    {
        lienzo = UI.Lienzo();
        var r = lienzo.transform;
        Vector2 ai = new Vector2(0, 1), ad = new Vector2(1, 1), ac = new Vector2(.5f, 1);
        UI.Panel(r, new Vector2(220, -90), new Vector2(400, 140), new Color(0, 0, 0, .45f), ai);
        tRegalos = UI.Texto(r, "", 36, new Vector2(220, -65), new Vector2(380, 50), null, ai);
        tCasas = UI.Texto(r, "", 36, new Vector2(220, -115), new Vector2(380, 50), null, ai);
        UI.Texto(r, "Recorrido", 28, new Vector2(0, -40), new Vector2(500, 40), null, ac);
        barraViaje = UI.Barra(r, new Vector2(0, -80), new Vector2(600, 28), Arte.Azul, ac);
        UI.Panel(r, new Vector2(-200, -75), new Vector2(360, 100), new Color(0, 0, 0, .45f), ad);
        tPuntos = UI.Texto(r, "", 40, new Vector2(-200, -75), new Vector2(340, 60), Arte.Amarillo, ad);
        UI.Boton(r, "Pausa", new Vector2(-110, 70), new Vector2(180, 80), Arte.Oscuro, Pausar, new Vector2(1, 0));
        var g = UI.Panel(r, Vector2.zero, new Vector2(300, 80), Arte.Crema);
        g.raycastTarget = false;
        globo = g.rectTransform;
        tGloboTexto = UI.Texto(globo, "", 32, Vector2.zero, new Vector2(290, 80), Arte.Oscuro);
        tCentro = UI.Texto(r, "", 62, new Vector2(0, 250), new Vector2(1400, 160), Arte.Amarillo);
        Refrescar();
    }

    void Refrescar()
    {
        tRegalos.text = "Regalos: " + regalos;
        tCasas.text = "Casas: " + entregas + " / " + TotalCasas;
        tPuntos.text = "Puntos: " + puntos;
    }

    void Aviso(string s, float d = 1.4f) { tCentro.text = s; tAviso = d; }
    void Decir(string s) { tGloboTexto.text = s; tGlobo = 1.5f; }

    void Update()
    {
        var k = Keyboard.current;
        var m = Mouse.current;
        if (k != null && !terminado && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame))
        {
            if (pausado) Reanudar(); else Pausar();
        }
        globo.gameObject.SetActive(tGlobo > 0 && !pausado && !terminado);
        tCentro.enabled = tAviso > 0 && !pausado && !terminado;
        if (pausado) return;
        float dt = Time.deltaTime;

        if (k != null && k.cKey.wasPressedThisFrame) { camaraCerca = !camaraCerca; Audio.Sfx("click"); }
        if (!terminado)
        {
            // Mover: las flechas mandan; si no, el trineo sigue al mouse cuando éste se mueve
            float h = 0, v = 0;
            if (k != null)
            {
                h = (k.rightArrowKey.isPressed ? 1 : 0) - (k.leftArrowKey.isPressed ? 1 : 0);
                v = (k.upArrowKey.isPressed ? 1 : 0) - (k.downArrowKey.isPressed ? 1 : 0);
            }
            if (h != 0 || v != 0) { destino.x += h * VelocidadLateral * dt; destino.y += v * 7 * dt; }
            else if (m != null && m.delta.ReadValue().sqrMagnitude > 1)
            {
                var p = m.position.ReadValue();
                destino.x = Mathf.Lerp(-7, 7, Mathf.InverseLerp(Screen.width * .15f, Screen.width * .85f, p.x));
                destino.y = Mathf.Lerp(5.5f, 10, Mathf.InverseLerp(Screen.height * .2f, Screen.height * .8f, p.y));
            }
            destino.x = Mathf.Clamp(destino.x, -7, 7);
            destino.y = Mathf.Clamp(destino.y, 5.5f, 10);

            bool clic = m != null && m.leftButton.wasPressedThisFrame && !(EventSystem.current && EventSystem.current.IsPointerOverGameObject());
            if ((clic || (k != null && k.spaceKey.wasPressedThisFrame)) && recarga <= 0 && regalos > 0) Soltar();
        }
        float antesX = pos.x;
        pos.x = Mathf.Lerp(pos.x, destino.x, 1 - Mathf.Exp(-12 * dt));
        pos.y = Mathf.Lerp(pos.y, destino.y, 1 - Mathf.Exp(-5 * dt));
        pos.z += velocidad * dt;
        float giro = (pos.x - antesX) / Mathf.Max(dt, .001f);

        recarga -= dt; tFeliz -= dt; tTriste -= dt; tLanzar -= dt; tAviso -= dt; tGlobo -= dt;
        Animar(dt, giro);
        Caer(dt);
        Casas();
        ActualizarCamara(1 - Mathf.Exp(-7 * dt));
        UI.Llenar(barraViaje, pos.z / (28 + TotalCasas * Separacion));

        if (!terminado && caidas.Count == 0 && (pos.z > 40 + (TotalCasas - 1) * Separacion || regalos == 0)) Terminar();
    }

    Vector3 PuntoSalida => trineo.position + new Vector3(0, .2f, -.2f);

    // Dónde cruzará el regalo la altura de las chimeneas
    Vector3 Prediccion()
    {
        var o = PuntoSalida;
        float t = Mathf.Sqrt(2 * Mathf.Max(0, o.y - Arte.AlturaChimenea) / Gravedad);
        return new Vector3(o.x, Arte.AlturaChimenea, o.z + velocidad * t);
    }

    void Soltar()
    {
        regalos--;
        recarga = .55f;
        tLanzar = .35f;
        var cols = new[] { Arte.Rojo, Arte.Verde, Arte.Azul, Arte.Amarillo };
        var g = Arte.Regalo(null, cols[regalos % 4], Arte.Crema).transform;
        g.localScale *= .7f;
        g.position = PuntoSalida;
        caidas.Add(new Caida { t = g, v = new Vector3(0, 0, velocidad) });
        Audio.Sfx("click");
        Refrescar();
    }

    void Animar(float dt, float giro)
    {
        trineo.position = pos + Vector3.up * Mathf.Sin(Time.time * 2.5f) * .15f;
        trineo.rotation = Quaternion.Euler(0, giro, -giro * 1.2f);

        // El personaje se inclina, mira la chimenea, lanza, celebra o se lamenta
        var objetivo = casas.Find(c => !c.entregada && c.Chimenea.z > pos.z);
        float mirar = 0;
        if (objetivo != null) { var d = objetivo.Chimenea - pos; mirar = Mathf.Clamp(Mathf.Atan2(d.x, Mathf.Max(d.z, 2)) * Mathf.Rad2Deg, -60, 60); }
        float salto = tFeliz > 0 ? Mathf.Abs(Mathf.Sin(tFeliz * 12)) * .6f : Mathf.Sin(Time.time * 4) * .04f;
        float lanzar = tLanzar > 0 ? Mathf.Sin(tLanzar / .35f * Mathf.PI) : 0;
        personaje.localPosition = new Vector3(Mathf.Clamp(mirar / 200, -.3f, .3f), .35f + salto, -.2f);
        var rot = Quaternion.Euler(lanzar * 35 + (tTriste > 0 ? 18 : 0), 180 + mirar, -giro);
        // El modelo mira hacia -Z: girado 180° ve hacia adelante
        if (tFeliz > 0) rot = Quaternion.Euler(0, 180 + tFeliz * 360, 0);
        personaje.localRotation = Quaternion.Slerp(personaje.localRotation, rot, 1 - Mathf.Exp(-14 * dt));

        enMano.gameObject.SetActive(recarga <= 0 && regalos > 0);
        enMano.localPosition = new Vector3(Mathf.Sin(mirar * Mathf.Deg2Rad) * .9f, 1.15f + Mathf.Sin(Time.time * 5) * .06f, .6f);

        for (int i = 0; i < renos.Count; i++)
        {
            int n = 0;
            foreach (Transform parte in renos[i])
                if (parte.name == "Pata") parte.localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 9 + n++ * 1.6f + i) * 35, 0, 0);
        }

        var pred = Prediccion();
        marcador.position = pred + Vector3.up * .1f;
        marcador.Rotate(0, 90 * dt, 0);
        bool apunta = casas.Exists(c => !c.entregada && Distancia(pred, c.Chimenea) < Punteria);
        foreach (Transform punto in marcador) punto.GetComponent<Renderer>().sharedMaterial = Arte.Mat(apunta ? Arte.Verde : Arte.Blanco, 2);
        marcador.gameObject.SetActive(!terminado);

        for (int i = 0; i < copos.Length; i++)
        {
            var p = copos[i].position;
            p.y -= dt * (.8f + i % 4 * .2f);
            if (p.y < 0) p.y += 14;
            if (p.z < pos.z - 10) p.z += 40;
            copos[i].position = p;
        }
    }

    static float Distancia(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

    void Caer(float dt)
    {
        for (int i = caidas.Count - 1; i >= 0; i--)
        {
            var c = caidas[i];
            var antes = c.t.position;
            c.v.y -= Gravedad * dt;
            var ahora = antes + c.v * dt;
            c.t.position = ahora;
            c.t.Rotate(120 * dt, 200 * dt, 0);
            bool fin = false;
            if (antes.y >= Arte.AlturaChimenea && ahora.y < Arte.AlturaChimenea)
            {
                var cruce = Vector3.Lerp(antes, ahora, Mathf.InverseLerp(antes.y, ahora.y, Arte.AlturaChimenea));
                var casa = casas.Find(x => !x.entregada && Distancia(cruce, x.Chimenea) < Punteria);
                if (casa != null) { Acierto(casa); fin = true; }
            }
            if (!fin && ahora.y < .3f)
            {
                racha = 0; tTriste = 1;
                Audio.Sfx("mal");
                Decir("¡Uy, casi!");
                Chispas(ahora, Arte.Blanco);
                fin = true;
            }
            if (fin) { Destroy(c.t.gameObject); caidas.RemoveAt(i); }
        }
        for (int i = chispas.Count - 1; i >= 0; i--)
        {
            var c = chispas[i];
            c.vida -= dt;
            c.v += Vector3.down * 8 * dt;
            c.t.position += c.v * dt;
            c.t.localScale = Vector3.one * Mathf.Max(0, c.vida) * .3f;
            if (c.vida <= 0) { Destroy(c.t.gameObject); chispas.RemoveAt(i); }
        }
    }

    void Acierto(Casa c)
    {
        c.entregada = true;
        c.guia.gameObject.SetActive(false);
        entregas++; racha++; tFeliz = 1;
        puntos += (Datos.Personaje == 1 ? 150 : 100) + racha * 10;
        Audio.Sfx("bien");
        Decir(Datos.Personaje == 0 ? "¡Jo, jo, jo!" : Datos.Personaje == 1 ? "¡Yupi!" : "¡Genial!");
        Chispas(c.Chimenea, Arte.Amarillo);
        Arte.Bola(c.t, new Vector3(.9f, Arte.AlturaChimenea + .7f, 0), .5f, Arte.Verde, 3);
        // Cada 5 entregas el trineo acelera
        if (entregas % 5 == 0) { velocidad += .8f; Audio.Sfx("rapido"); Aviso("¡Más rápido!"); }
        else if (racha >= 3) Aviso("¡Racha x" + racha + "!", 1);
        Refrescar();
    }

    void Casas()
    {
        foreach (var c in casas)
        {
            if (c.guia.gameObject.activeSelf) c.guia.position = c.Chimenea + Vector3.up * (1.2f + Mathf.Sin(Time.time * 4) * .2f);
            if (!c.pasada && c.t.position.z < pos.z - 4) { c.pasada = true; c.guia.gameObject.SetActive(false); }
        }
    }

    void Chispas(Vector3 p, Color color)
    {
        for (int i = 0; i < 22; i++)
        {
            var g = Arte.Bola(null, p, .2f, i % 3 == 0 ? Arte.Rojo : color, 2).transform;
            chispas.Add(new Chispa { t = g, v = new Vector3(Random.Range(-3f, 3f), Random.Range(2f, 7f), Random.Range(-3f, 3f)), vida = .9f });
        }
    }

    // La cámara sigue al personaje; se acerca al celebrar
    void ActualizarCamara(float suave)
    {
        Vector3 donde, mira;
        if (camaraCerca) { donde = pos + new Vector3(6.5f, 2.5f, -3.5f); mira = pos + new Vector3(0, -1, 3); }
        else if (tFeliz > 0) { donde = pos + new Vector3(2.5f, 2.2f, -5); mira = pos + new Vector3(0, -.5f, 3); }
        else { donde = pos + new Vector3(4, 2.5f, -6.5f); mira = pos + new Vector3(-.5f, -2, 5); }   // vista en ángulo
        // En Z va pegada al trineo para no quedarse atrás
        float z = Mathf.Lerp(cam.transform.position.z - pos.z, donde.z - pos.z, suave);
        var p = Vector3.Lerp(cam.transform.position, donde, suave);
        p.z = pos.z + (suave >= 1 ? donde.z - pos.z : Mathf.Clamp(z, -12, -3));
        cam.transform.position = p;
        cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, Quaternion.LookRotation(mira - p), suave);
        if (globo)
        {
            var s = cam.WorldToViewportPoint(personaje.position + Vector3.up * 2.6f);
            globo.anchorMin = globo.anchorMax = s;
        }
    }

    Transform Ventana(string titulo)
    {
        if (overlay) Destroy(overlay);
        overlay = UI.Capa(lienzo.transform, new Color(.04f, .06f, .14f, .8f));
        UI.Texto(overlay.transform, titulo, 76, new Vector2(0, 390), new Vector2(1700, 120), Arte.Amarillo);
        return overlay.transform;
    }

    void Pausar()
    {
        if (terminado) return;
        pausado = true;
        Time.timeScale = 0;
        var p = Ventana("Pausa");
        UI.Texto(p, "Flechas o mouse: mover · Espacio o clic: soltar · C: cámara", 34, new Vector2(0, 280), new Vector2(1500, 60));
        UI.Boton(p, "Continuar", new Vector2(0, 150), new Vector2(460, 90), Arte.Verde, Reanudar);
        UI.Boton(p, "Reiniciar", new Vector2(0, 40), new Vector2(460, 90), Arte.Rojo, () => Carga.Ir("Bonus"));
        UI.Boton(p, Audio.Silencio ? "Sonido: no" : "Sonido: sí", new Vector2(0, -70), new Vector2(460, 90), Arte.Oscuro, () => { Audio.Silencio = !Audio.Silencio; Pausar(); });
        UI.Boton(p, "Menú principal", new Vector2(0, -180), new Vector2(460, 90), Arte.Oscuro, () => Carga.Ir("Menu"));
    }

    void Reanudar()
    {
        pausado = false;
        Time.timeScale = 1;
        recarga = .3f;   // evita soltar un regalo con el mismo clic
        if (overlay) Destroy(overlay);
    }

    void Terminar()
    {
        terminado = true;
        int estrellas = entregas >= 14 ? 3 : entregas >= 9 ? 2 : entregas >= 4 ? 1 : 0;
        if (puntos > PlayerPrefs.GetInt("recordBonus", 0)) PlayerPrefs.SetInt("recordBonus", puntos);
        PlayerPrefs.Save();
        Audio.Sfx("ganar");
        var p = Ventana("¡Feliz Navidad!");
        UI.Texto(p, new string('★', estrellas) + new string('☆', 3 - estrellas), 120, new Vector2(0, 220), new Vector2(900, 160), Arte.Amarillo);
        UI.Texto(p, "Casas con regalo: " + entregas + " / " + TotalCasas + "\nPuntos: " + puntos + "\nRécord: " + PlayerPrefs.GetInt("recordBonus", 0), 44, new Vector2(0, 30), new Vector2(900, 200));
        UI.Boton(p, "Volar otra vez", new Vector2(0, -170), new Vector2(460, 90), Arte.Verde, () => Carga.Ir("Bonus"));
        UI.Boton(p, "Menú principal", new Vector2(0, -280), new Vector2(460, 90), Arte.Oscuro, () => Carga.Ir("Menu"));
    }

    void OnApplicationFocus(bool foco)
    {
        if (!foco && !pausado && !terminado && lienzo) Pausar();
    }
}
