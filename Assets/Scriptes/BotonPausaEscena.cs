using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BotonPausaEscena : MonoBehaviour
{
    [Header("Escena")]
    public string nombreEscenaPausa = "Pausa";

    [Header("Audio opcional")]
    public AudioSource audioSource;
    public AudioClip sonidoClick;
    public float esperaSegundos = 0.2f;

    [Header("Teclado")]
    [Tooltip("Si está activado, la tecla Esc también abre la pausa.")]
    public bool pausarConEsc = true;

    private bool cargando;

    void Update()
    {
        if (!pausarConEsc || cargando) return;

        var teclado = Keyboard.current;
        if (teclado != null && teclado.escapeKey.wasPressedThisFrame)
        {
            IrAPausa();
        }
    }

    public void IrAPausa()
    {
        if (cargando) return;
        cargando = true;

        Time.timeScale = 1f;
        StartCoroutine(CargarEscenaPausa());
    }

    private IEnumerator CargarEscenaPausa()
    {
        if (audioSource != null && sonidoClick != null)
        {
            audioSource.PlayOneShot(sonidoClick);
        }

        if (esperaSegundos > 0f)
        {
            yield return new WaitForSecondsRealtime(esperaSegundos);
        }

        if (!string.IsNullOrEmpty(nombreEscenaPausa))
        {
            SceneManager.LoadScene(nombreEscenaPausa);
        }
    }
}