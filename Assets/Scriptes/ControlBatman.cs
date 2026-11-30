using UnityEngine;
using UnityEngine.InputSystem;

public class ControlBatman : MonoBehaviour
{
    public float velocidad = 4f;
    public float fuerzaSalto = 7f;
    public float gravedad = -20f;

    [Tooltip("Rival con el que choca (si se deja vacío se busca a Nahual).")]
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
            var nahual = FindFirstObjectByType<JugadorNahual>();
            if (nahual != null) rival = nahual.transform;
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

        bool agachado = teclado.sKey.isPressed && cuerpo.isGrounded;
        if (anim != null)
        {
            anim.SetBool("agachado", agachado);
        }

        float mover = 0f;
        if (!agachado)
        {
            if (teclado.dKey.isPressed) mover = 1f;
            if (teclado.aKey.isPressed) mover = -1f;
        }

        Vector3 direccion = new Vector3(0, 0, -mover * velocidad);
        float pasoZ = LimiteLuchadores.LimitarAvanceZ(transform, rival, direccion.z * Time.deltaTime, distanciaMinimaRival);
        cuerpo.Move(new Vector3(0, 0, pasoZ));

        if (anim != null)
        {
            anim.SetFloat("Blend", mover);
        }

        if (teclado.wKey.wasPressedThisFrame && !agachado)
        {
            velocidadCaida = fuerzaSalto;
            if (anim != null) anim.SetTrigger("Jump");
        }

        if (teclado.eKey.wasPressedThisFrame && anim != null)
        {
            anim.SetTrigger("punch");
        }

        if (teclado.rKey.wasPressedThisFrame && anim != null)
        {
            anim.SetTrigger("kick");
        }

        velocidadCaida += gravedad * Time.deltaTime;
        cuerpo.Move(new Vector3(0, velocidadCaida, 0) * Time.deltaTime);
    }
}