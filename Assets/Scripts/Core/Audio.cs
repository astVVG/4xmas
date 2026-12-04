using UnityEngine;

public class Audio : MonoBehaviour
{
    static Audio yo;
    AudioSource musica, efectos;

    static Audio Yo
    {
        get
        {
            if (yo) return yo;
            var g = new GameObject("Audio");
            DontDestroyOnLoad(g);
            yo = g.AddComponent<Audio>();
            yo.musica = g.AddComponent<AudioSource>();
            yo.efectos = g.AddComponent<AudioSource>();
            yo.musica.loop = true;
            Aplicar();
            return yo;
        }
    }
    public static bool Silencio
    {
        get => PlayerPrefs.GetInt("silencio", 0) == 1;
        set { PlayerPrefs.SetInt("silencio", value ? 1 : 0); Aplicar(); }
    }
    static void Aplicar()
    {
        if (!yo) return;
        yo.musica.volume = Silencio ? 0 : .35f;
        yo.efectos.volume = Silencio ? 0 : .8f;
    }
    public static void Musica(string n, float tono = 1)
    {
        var c = Resources.Load<AudioClip>("Audio/" + n);
        var m = Yo.musica;
        m.pitch = tono;
        if (m.clip == c && m.isPlaying) return;
        m.clip = c; m.Play();
    }
    public static void Tono(float t) => Yo.musica.pitch = t;
    public static void Sfx(string n)
    {
        var c = Resources.Load<AudioClip>("Audio/" + n);
        if (c) Yo.efectos.PlayOneShot(c);
    }
}
