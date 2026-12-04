using UnityEngine;

public static class Datos
{
    public static readonly string[] Nombres = { "Santa", "Elfa Chispa", "Muñeco Copo" };
    public static readonly string[] Poderes = { "Aguanta más:\n4 corazones", "Gana 50% más\npuntos", "La banda va\n15% más lenta" };
    public static readonly string[] Niveles = { "El taller", "Nochebuena", "Magia polar" };
    public static readonly int[] Meta = { 15, 22, 30 };          // regalos por nivel
    public static readonly int[] Colores = { 2, 3, 4 };
    public static readonly float[] Velocidad = { 2.2f, 2.6f, 2.9f };

    public static int Personaje { get => PlayerPrefs.GetInt("personaje", 0); set => PlayerPrefs.SetInt("personaje", value); }
    public static int Desbloqueado { get => PlayerPrefs.GetInt("desbloqueado", 1); set => PlayerPrefs.SetInt("desbloqueado", value); }

    public static bool Bonus { get => PlayerPrefs.GetInt("bonus", 0) == 1; set => PlayerPrefs.SetInt("bonus", value ? 1 : 0); }

    public const string Instrucciones =
        "Los regalos llegan por la banda. Envía cada uno a la caja de SU MISMO COLOR\nantes de que llegue al final.\n\n" +
        "Flechas  ←  ↓  ↑  →  (cada caja muestra la suya)\no clic en los botones de color.\n\n" +
        "La BASURA va al bote: tecla Espacio o clic. No tires regalos.\n" +
        "Siempre se envía lo más cercano al final. Si te equivocas o se cae, pierdes un corazón.\n" +
        "Obstáculos: el túnel esconde los regalos; el hielo (nivel 2 y 3) se rompe\ncon una pulsación extra; en el nivel 3 hay ventiscas.\n" +
        "Cada 5 regalos la banda acelera. Los aciertos seguidos dan más puntos.\n\nEsc o P: pausa";
}
