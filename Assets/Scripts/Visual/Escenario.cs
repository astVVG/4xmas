using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Taller de Santa: cámara, luces, brillo (Bloom), decoración y nieve.
public class Escenario : MonoBehaviour
{
    Transform[] copos;

    public static void Crear(int tema)
    {
        var e = new GameObject("Escenario").AddComponent<Escenario>();
        e.Construir(Mathf.Clamp(tema, 0, 2));
    }

    // Cámara, luces y brillo, compartidos con el nivel bonus
    public static Camera Ambiente(GameObject dueno, int tema)
    {
        var cam = Camera.main;
        if (!cam) { cam = new GameObject("Camara", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>(); cam.tag = "MainCamera"; }
        cam.transform.position = new Vector3(0, 7.5f, -12.5f);
        cam.transform.rotation = Quaternion.Euler(27, 0, 0);
        cam.fieldOfView = 48;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Arte.Noche;
        cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;

        var vol = dueno.AddComponent<Volume>();
        vol.isGlobal = true; vol.priority = 10;
        var perfil = ScriptableObject.CreateInstance<VolumeProfile>();
        var bloom = perfil.Add<Bloom>(true);
        bloom.intensity.value = .9f; bloom.threshold.value = 1.05f; bloom.scatter.value = .65f;
        vol.profile = perfil;

        var sol = RenderSettings.sun;
        foreach (var l in FindObjectsByType<Light>()) if (l.type == LightType.Directional) sol = l;
        if (!sol) { sol = new GameObject("Sol").AddComponent<Light>(); sol.type = LightType.Directional; }
        sol.transform.rotation = Quaternion.Euler(48, -28, 0);
        sol.color = Arte.Hex(new[] { "FFE3BD", "CFE0FF", "E8CCFF" }[tema]);
        sol.intensity = 1.1f; sol.shadows = LightShadows.Soft;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.42f, .4f, .48f);
        return cam;
    }

    void Construir(int tema)
    {
        var t = transform;
        Color pared = Arte.Hex(new[] { "8C3B3B", "27496D", "4A3470" }[tema]);
        Color suelo = Arte.Hex(new[] { "C99B6D", "7C8DB0", "6D5A8C" }[tema]);

        Ambiente(gameObject, tema);

        Arte.Caja(t, new Vector3(0, -.55f, 2), new Vector3(34, 1, 30), suelo);
        Arte.Caja(t, new Vector3(0, 6, 12.5f), new Vector3(34, 13, 1), pared);

        // Ventanas con cielo nocturno
        foreach (float x in new[] { -6f, 6f })
        {
            Arte.Caja(t, new Vector3(x, 4, 11.9f), new Vector3(4.4f, 3.4f, .2f), Arte.Madera);
            Arte.Caja(t, new Vector3(x, 4, 11.75f), new Vector3(3.9f, 2.9f, .1f), Arte.Noche);
            Arte.Bola(t, new Vector3(x + 1.1f, 4.7f, 11.6f), .6f, Arte.Crema, 1.8f);
            Arte.Pino(t, new Vector3(x - .8f, 2.6f, 11.55f), .6f);
            Arte.Caja(t, new Vector3(x, 4, 11.5f), new Vector3(.12f, 2.9f, .08f), Arte.Madera);
        }
        // Guirnalda de luces
        var cols = new[] { Arte.Rojo, Arte.Amarillo, Arte.Verde, Arte.Azul };
        for (int i = 0; i <= 36; i++)
        {
            float x = -12 + i * (24f / 36), y = 5.9f - Mathf.Abs(Mathf.Sin(i * Mathf.PI / 9)) * .7f;
            Arte.Bola(t, new Vector3(x, y + .2f, 11.8f), .45f, Arte.Hex("1F7A55"));
            Arte.Bola(t, new Vector3(x, y - .1f, 11.6f), .24f, cols[i % 4], 3f);
        }
        Arte.Pino(t, new Vector3(-8.5f, 0, 7), 2f);
        Arte.Pino(t, new Vector3(8.5f, 0, 7), 2f);
        for (int i = 0; i < 6; i++)
        {
            var r = Arte.Regalo(t, cols[i % 4], Arte.Crema);
            r.transform.localPosition = new Vector3((i < 3 ? -1 : 1) * (7f + (i % 3) * .9f), .4f, 3.5f + (i % 2));
            r.transform.localRotation = Quaternion.Euler(0, i * 37, 0);
        }

        copos = new Transform[140];
        for (int i = 0; i < copos.Length; i++)
            copos[i] = Arte.Bola(t, new Vector3(Random.Range(-13f, 13f), Random.Range(0f, 11f), Random.Range(-2f, 11f)), Random.Range(.04f, .11f), Arte.Blanco, .7f).transform;
    }

    void Update()
    {
        for (int i = 0; i < copos.Length; i++)
        {
            var p = copos[i].localPosition;
            p.y -= Time.deltaTime * (.6f + (i % 5) * .15f);
            p.x += Mathf.Sin(Time.time + i) * Time.deltaTime * .25f;
            if (p.y < 0) p.y = 11;
            copos[i].localPosition = p;
        }
    }
}
