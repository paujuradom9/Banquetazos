using UnityEngine;
using UnityEngine.InputSystem;

// Mismo movimiento que ControlBatman, pero con otros controles:
// Flechas izquierda/derecha = moverse, Flecha arriba = saltar, Flecha abajo = agacharse,
// Enter = golpe, Shift derecho = patada.
[RequireComponent(typeof(CharacterController))]
public class JugadorNahual : MonoBehaviour
{
    public float velocidad = 4f;
    public float fuerzaSalto = 7f;
    public float gravedad = -20f;

    [Tooltip("Rival con el que choca (si se deja vacío se busca a Batman).")]
    public Transform rival;
    public float distanciaMinimaRival = 1f;

    private CharacterController cuerpo;
    private Animator anim;
    private float velocidadCaida;

    void Start()
    {
        cuerpo = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();

        if (rival == null)
        {
            var batman = FindFirstObjectByType<ControlBatman>();
            if (batman != null) rival = batman.transform;
        }

        // Nahual comparte el Animator Controller con Batman:
        // activamos su propia capa para que use sus animaciones.
        if (anim != null)
        {
            int capaNahual = anim.GetLayerIndex("nahual");
            if (capaNahual >= 0) anim.SetLayerWeight(capaNahual, 1f);
        }
    }

    void Update()
    {
        var teclado = Keyboard.current;
        if (teclado == null) return;

        if (cuerpo.isGrounded && velocidadCaida < 0)
        {
            velocidadCaida = -2f;
        }

        bool agachado = teclado.downArrowKey.isPressed && cuerpo.isGrounded;
        if (anim != null)
        {
            anim.SetBool("agachado", agachado);
        }

        float mover = 0f;
        if (!agachado)
        {
            if (teclado.rightArrowKey.isPressed) mover = 1f;
            if (teclado.leftArrowKey.isPressed) mover = -1f;
        }

        // Mismo eje y sentido que Batman: derecha = -Z, izquierda = +Z.
        Vector3 direccion = new Vector3(0, 0, -mover * velocidad);
        float pasoZ = LimiteLuchadores.LimitarAvanceZ(transform, rival, direccion.z * Time.deltaTime, distanciaMinimaRival);
        cuerpo.Move(new Vector3(0, 0, pasoZ));

        if (anim != null)
        {
            // Blend > 0 = camina hacia donde mira (walking), Blend < 0 = camina hacia atrás.
            float haciaAdelante = Vector3.Dot(transform.forward, direccion.normalized);
            anim.SetFloat("Blend", Mathf.Abs(haciaAdelante) < 0.01f ? 0f : Mathf.Sign(haciaAdelante));
        }

        if (teclado.upArrowKey.wasPressedThisFrame && !agachado)
        {
            velocidadCaida = fuerzaSalto;
            if (anim != null) anim.SetTrigger("Jump");
        }

        if ((teclado.enterKey.wasPressedThisFrame || teclado.numpadEnterKey.wasPressedThisFrame) && anim != null)
        {
            anim.SetTrigger("punch");
        }

        if (teclado.rightShiftKey.wasPressedThisFrame && anim != null)
        {
            anim.SetTrigger("kick");
        }

        velocidadCaida += gravedad * Time.deltaTime;
        cuerpo.Move(new Vector3(0, velocidadCaida, 0) * Time.deltaTime);
    }
}
