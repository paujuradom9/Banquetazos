using UnityEngine;

// Cámara de pelea: sigue el punto medio entre los dos personajes y se acerca o aleja
// según la distancia entre ellos, para mantener a ambos en cuadro.
// Nunca cambia su altura (Y) ni su rotación: solo se mueve adelante/atrás e izquierda/derecha.
[RequireComponent(typeof(Camera))]
public class CamaraSeguir : MonoBehaviour
{
    [Header("Personajes (si se dejan vacíos se buscan solos)")]
    public Transform jugador1;
    public Transform jugador2;

    [Header("Encuadre")]
    [Tooltip("Espacio extra a cada lado de los personajes, en metros.")]
    public float margen = 1.5f;
    [Tooltip("Distancia mínima a los personajes. Si es 0 se usa la distancia inicial de la escena.")]
    public float distanciaMinima = 0f;
    [Tooltip("Distancia máxima a la que se puede alejar la cámara.")]
    public float distanciaMaxima = 14f;

    [Header("Suavizado")]
    public float suavizado = 6f;

    private Camera cam;
    private Vector3 direccionAtras; // dirección horizontal desde el punto medio hacia la cámara
    private float alturaFija;

    void Start()
    {
        cam = GetComponent<Camera>();

        if (jugador1 == null)
        {
            var batman = FindFirstObjectByType<ControlBatman>();
            if (batman != null) jugador1 = batman.transform;
        }
        if (jugador2 == null)
        {
            var nahual = FindFirstObjectByType<JugadorNahual>();
            if (nahual != null) jugador2 = nahual.transform;
        }

        alturaFija = transform.position.y;

        if (jugador1 == null || jugador2 == null) return;

        // Guardamos desde qué lado mira la cámara al inicio, solo en el plano horizontal.
        Vector3 desdeMedio = transform.position - PuntoMedio();
        desdeMedio.y = 0f;
        float distanciaInicial = desdeMedio.magnitude;
        direccionAtras = distanciaInicial > 0.01f ? desdeMedio / distanciaInicial : -Horizontal(transform.forward);

        if (distanciaMinima <= 0f) distanciaMinima = distanciaInicial;
        if (distanciaMaxima < distanciaMinima) distanciaMaxima = distanciaMinima;
    }

    void LateUpdate()
    {
        if (jugador1 == null || jugador2 == null) return;

        Vector3 medio = PuntoMedio();

        // Separación de los personajes medida en el eje izquierda/derecha de la cámara.
        Vector3 derecha = Horizontal(transform.right);
        float separacion = Mathf.Abs(Vector3.Dot(jugador1.position - jugador2.position, derecha));

        // Distancia necesaria para que ambos quepan en el campo de visión horizontal.
        float mitadFovVertical = cam.fieldOfView * 0.5f * Mathf.Deg2Rad;
        float tanMitadFovHorizontal = Mathf.Tan(mitadFovVertical) * cam.aspect;
        float distancia = (separacion * 0.5f + margen) / tanMitadFovHorizontal;
        distancia = Mathf.Clamp(distancia, distanciaMinima, distanciaMaxima);

        Vector3 posicionDeseada = medio + direccionAtras * distancia;
        posicionDeseada.y = alturaFija;

        transform.position = Vector3.Lerp(transform.position, posicionDeseada, suavizado * Time.deltaTime);
    }

    private Vector3 PuntoMedio()
    {
        Vector3 medio = (jugador1.position + jugador2.position) * 0.5f;
        medio.y = 0f;
        return medio;
    }

    private static Vector3 Horizontal(Vector3 v)
    {
        v.y = 0f;
        return v.sqrMagnitude > 0.0001f ? v.normalized : Vector3.forward;
    }
}
