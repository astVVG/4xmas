using UnityEngine;

// Referencias a los prefabs que usa el juego (se llena solo desde el editor)
public class Catalogo : ScriptableObject
{
    public GameObject[] regalos, personajes, cajas, basura;
    public GameObject[] casas;
    public GameObject trineo, reno;
    public GameObject pino, boteBasura, tunel, hielo;
}
