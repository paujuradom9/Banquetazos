using UnityEngine;

// Evita que los luchadores se atraviesen: si uno avanza hacia el otro en el eje Z,
// el movimiento se recorta para que nunca queden más cerca que "distanciaMinima".
public static class LimiteLuchadores
{
    public static float LimitarAvanceZ(Transform yo, Transform rival, float movimientoZ, float distanciaMinima)
    {
        if (rival == null || Mathf.Approximately(movimientoZ, 0f)) return movimientoZ;

        float haciaRival = rival.position.z - yo.position.z;

        // Solo limitamos si se mueve hacia el rival; alejarse siempre está permitido.
        if (Mathf.Sign(movimientoZ) != Mathf.Sign(haciaRival)) return movimientoZ;

        float espacioLibre = Mathf.Max(0f, Mathf.Abs(haciaRival) - distanciaMinima);
        return Mathf.Sign(movimientoZ) * Mathf.Min(Mathf.Abs(movimientoZ), espacioLibre);
    }
}
