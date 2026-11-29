using UnityEngine;

public class CamaraSeguir : MonoBehaviour
{
    public Transform objetivo;
    public float suavizado = 6f;
    public bool seguirEnX = false;
    public bool seguirEnY = false;
    public bool seguirEnZ = true;

    private Vector3 distanciaInicial;

    void Start()
    {
        if (objetivo != null)
        {
            distanciaInicial = transform.position - objetivo.position;
        }
    }

    void LateUpdate()
    {
        if (objetivo == null) return;

        Vector3 posicionDeseada = transform.position;

        if (seguirEnX) posicionDeseada.x = objetivo.position.x + distanciaInicial.x;
        if (seguirEnY) posicionDeseada.y = objetivo.position.y + distanciaInicial.y;
        if (seguirEnZ) posicionDeseada.z = objetivo.position.z + distanciaInicial.z;

        transform.position = Vector3.Lerp(transform.position, posicionDeseada, suavizado * Time.deltaTime);
    }
}