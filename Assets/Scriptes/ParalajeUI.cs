using UnityEngine;
using UnityEngine.InputSystem;

// Paralaje para imágenes del Canvas: la capa se desplaza según la posición del mouse.
// Cada capa tiene su propia "intensidad" (en píxeles del Canvas): a mayor intensidad, más se mueve.
[RequireComponent(typeof(RectTransform))]
public class ParalajeUI : MonoBehaviour
{
    [Tooltip("Cuántos píxeles se puede mover la capa como máximo desde su posición original.")]
    public float intensidad = 10f;

    [Tooltip("Velocidad con la que la capa sigue al mouse.")]
    public float suavizado = 5f;

    [Tooltip("Agranda la imagen lo justo para que no se vean sus bordes al moverse (útil para el fondo).")]
    public bool cubrirBordes = false;

    private RectTransform rect;
    private Vector2 posicionInicial;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        posicionInicial = rect.anchoredPosition;

        if (cubrirBordes)
        {
            // Tamaño visible en el Canvas (incluye la escala de la imagen).
            Vector2 tamano = Vector2.Scale(rect.rect.size, (Vector2)rect.localScale);
            if (tamano.x > 0f && tamano.y > 0f)
            {
                float factor = Mathf.Max((tamano.x + 2f * intensidad) / tamano.x,
                                         (tamano.y + 2f * intensidad) / tamano.y);
                rect.localScale *= factor;
            }
        }
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        // Posición del mouse de -1 a 1, con (0,0) en el centro de la pantalla.
        Vector2 posMouse = mouse.position.ReadValue();
        Vector2 normalizada = new Vector2(
            Mathf.Clamp(posMouse.x / Screen.width * 2f - 1f, -1f, 1f),
            Mathf.Clamp(posMouse.y / Screen.height * 2f - 1f, -1f, 1f));

        // La capa se mueve en sentido contrario al mouse.
        Vector2 objetivo = posicionInicial - normalizada * intensidad;
        rect.anchoredPosition = Vector2.Lerp(rect.anchoredPosition, objetivo, suavizado * Time.deltaTime);
    }
}
