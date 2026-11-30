using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class JugadorNahual : MonoBehaviour
{
    [Header("Movimiento en Z")]
    [SerializeField] private float velocidadCaminar = 6f;
    [SerializeField] private float velocidadSalto = 8f;
    [SerializeField] private float gravedad = -20f;
    [SerializeField] private bool invertirEjeZ = false;

    [Header("Orientación / Giro")]
    [SerializeField] private float anguloMirandoDerecha = 0f;
    [SerializeField] private float anguloMirandoIzquierda = 180f;

    [Header("Agacharse (opcional)")]
    [SerializeField] private float alturaNormal = 2f;
    [SerializeField] private float alturaAgachado = 1.1f;

    [Header("Ataques")]
    [SerializeField] private float duracionGolpe = 0.25f;
    [SerializeField] private float duracionPatada = 0.35f;
    [SerializeField] private GameObject hitboxGolpe;
    [SerializeField] private GameObject hitboxPatada;

    [Header("Animator (opcional)")]
    [SerializeField] private Animator animator;

    private CharacterController controller;
    private Vector3 velocidadVertical;
    private bool estaAgachado;
    private bool estaAtacando;
    private float temporizadorAtaque;
    private int direccionMirada = 1;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (hitboxGolpe != null) hitboxGolpe.SetActive(false);
        if (hitboxPatada != null) hitboxPatada.SetActive(false);
        ActualizarAlturaAgachado(false);
        AplicarRotacion();
    }

    private void Update()
    {
        bool enSuelo = controller.isGrounded;
        if (enSuelo && velocidadVertical.y < 0f)
        {
            velocidadVertical.y = -2f;
        }

        ManejarAtaques();

        float entradaHorizontal = estaAtacando ? 0f : LeerFlechasHorizontales();
        bool flechaArribaPresionada = Input.GetKeyDown(KeyCode.UpArrow);
        bool flechaAbajoMantenida = Input.GetKey(KeyCode.DownArrow);

        if (!estaAtacando)
        {
            estaAgachado = flechaAbajoMantenida && enSuelo;
            ActualizarAlturaAgachado(estaAgachado);

            if (entradaHorizontal > 0.01f)
            {
                direccionMirada = 1;
                AplicarRotacion();
            }
            else if (entradaHorizontal < -0.01f)
            {
                direccionMirada = -1;
                AplicarRotacion();
            }

            if (flechaArribaPresionada && enSuelo && !estaAgachado)
            {
                velocidadVertical.y = velocidadSalto;
            }

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                IniciarAtaque(esPatada: false);
            }
            else if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
            {
                IniciarAtaque(esPatada: true);
            }
        }

        velocidadVertical.y += gravedad * Time.deltaTime;

        float signoZ = invertirEjeZ ? -1f : 1f;
        float velActualZ = estaAgachado ? 0f : entradaHorizontal * velocidadCaminar * signoZ;

        Vector3 movimientoTotal = new Vector3(0f, velocidadVertical.y, velActualZ);
        controller.Move(movimientoTotal * Time.deltaTime);

        ActualizarAnimator(Mathf.Abs(velActualZ), enSuelo);
    }

    private float LeerFlechasHorizontales()
    {
        bool derecha = Input.GetKey(KeyCode.RightArrow);
        bool izquierda = Input.GetKey(KeyCode.LeftArrow);

        if (derecha && !izquierda) return 1f;
        if (izquierda && !derecha) return -1f;
        return 0f;
    }

    private void AplicarRotacion()
    {
        float anguloY = direccionMirada == 1 ? anguloMirandoDerecha : anguloMirandoIzquierda;
        transform.rotation = Quaternion.Euler(0f, anguloY, 0f);
    }

    private void ActualizarAlturaAgachado(bool agachado)
    {
        controller.height = agachado ? alturaAgachado : alturaNormal;
        controller.center = new Vector3(0f, controller.height * 0.5f, 0f);
    }

    private void IniciarAtaque(bool esPatada)
    {
        estaAtacando = true;

        if (esPatada)
        {
            temporizadorAtaque = duracionPatada;
            if (hitboxPatada != null) hitboxPatada.SetActive(true);
            if (hitboxGolpe != null) hitboxGolpe.SetActive(false);
            if (animator != null) animator.SetTrigger("Patada");
        }
        else
        {
            temporizadorAtaque = duracionGolpe;
            if (hitboxGolpe != null) hitboxGolpe.SetActive(true);
            if (hitboxPatada != null) hitboxPatada.SetActive(false);
            if (animator != null) animator.SetTrigger("Golpe");
        }
    }

    private void ManejarAtaques()
    {
        if (!estaAtacando) return;

        temporizadorAtaque -= Time.deltaTime;
        if (temporizadorAtaque <= 0f)
        {
            estaAtacando = false;
            if (hitboxGolpe != null) hitboxGolpe.SetActive(false);
            if (hitboxPatada != null) hitboxPatada.SetActive(false);
        }
    }

    private void ActualizarAnimator(float rapidezHorizontal, bool enSuelo)
    {
        if (animator == null) return;

        animator.SetFloat("VelocidadX", rapidezHorizontal);
        animator.SetBool("EnSuelo", enSuelo);
        animator.SetBool("Agachado", estaAgachado);
    }
}