using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class CursorLuchador : MonoBehaviour
{
    public RectTransform manchaCursor;
    public RectTransform[] cuadritos; // Arrastra aquí Cuadro1 al Cuadro6 en orden
    public Sprite[] retratosLuchadores;
    public Image visorRetratoGrande;
    public int columnas = 3;
    public int indiceActual = 0;

    void Start()
    {
        MoverA(indiceActual);
    }

    void Update()
    {
        var teclado = Keyboard.current;
        if (teclado == null || cuadritos == null || cuadritos.Length == 0) return;

        int nuevoIndice = indiceActual;

        if (teclado.dKey.wasPressedThisFrame || teclado.rightArrowKey.wasPressedThisFrame)
            nuevoIndice++;
        else if (teclado.aKey.wasPressedThisFrame || teclado.leftArrowKey.wasPressedThisFrame)
            nuevoIndice--;
        else if (teclado.sKey.wasPressedThisFrame || teclado.downArrowKey.wasPressedThisFrame)
            nuevoIndice += columnas;
        else if (teclado.wKey.wasPressedThisFrame || teclado.upArrowKey.wasPressedThisFrame)
            nuevoIndice -= columnas;

        if (nuevoIndice != indiceActual && nuevoIndice >= 0 && nuevoIndice < cuadritos.Length)
        {
            MoverA(nuevoIndice);
        }
    }

    public void MoverA(int indice)
    {
        if (indice < 0 || indice >= cuadritos.Length) return;
        indiceActual = indice;
        if (manchaCursor != null && cuadritos[indice] != null)
        {
            manchaCursor.position = cuadritos[indice].position;
            if (visorRetratoGrande != null && retratosLuchadores != null && indice < retratosLuchadores.Length)
            {
                visorRetratoGrande.sprite = retratosLuchadores[indice];
            }
        }
    }
}