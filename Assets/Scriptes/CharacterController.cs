using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ControladorNahual : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidadCaminar = 6f;
    [SerializeField] private float velocidadSalto = 8f;
    [SerializeField] private float gravedad = -20f;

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
    private int direccionMirada = 1; // 1 = derecha, -1 = izquierda

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (hitboxGolpe != null) hitboxGolpe.SetActive(false);
        if (hitboxPatada != null) hitboxPatada.SetActive(false);
        ActualizarAlturaAgachado(false);
    }

    private void Update()
    {
        bool enSuelo = controller.isGrounded;
        if (enSuelo && velocidadVertical.y < 0f)
        {
            velocidadVertical.y = -2f;
        }

        ManejarAtaques();

        float moverX = estaAtacando ? 0f : LeerFlechasHorizontales();
        bool flechaArribaPresionada = Input.GetKeyDown(KeyCode.UpArrow);
        bool flechaAbajoMantenida = Input.GetKey(KeyCode.DownArrow);

        if (!estaAtacando)
        {
            estaAgachado = flechaAbajoMantenida && enSuelo;
            ActualizarAlturaAgachado(estaAgachado);

            if (moverX > 0.01f)
            {
                direccionMirada = 1;
                AplicarRotacion();
            }
            else if (moverX < -0.01f)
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

        float velActualX = estaAgachado ? 0f : moverX * velocidadCaminar;
        Vector3 movimientoTotal = new Vector3(velActualX, velocidadVertical.y, 0f);
        controller.Move(movimientoTotal * Time.deltaTime);

        ActualizarAnimator(velActualX, enSuelo);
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
        float anguloY = direccionMirada == 1 ? 90f : -90f;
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

    private void ActualizarAnimator(float velX, bool enSuelo)
    {
        if (animator == null) return;

        animator.SetFloat("VelocidadX", Mathf.Abs(velX));
        animator.SetBool("EnSuelo", enSuelo);
        animator.SetBool("Agachado", estaAgachado);
    }
}