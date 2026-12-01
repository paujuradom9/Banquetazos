using System.Collections;
using UnityEngine;

public class MostrarInicioPelea : MonoBehaviour
{
    [SerializeField] private GameObject cartelPelea;
    [SerializeField] private float duracionVisible = 1.5f;

    private void Start()
    {
        if (cartelPelea != null)
        {
            StartCoroutine(SecuenciaInicio());
        }
    }

    private IEnumerator SecuenciaInicio()
    {
        cartelPelea.SetActive(true);
        yield return new WaitForSeconds(duracionVisible);
        cartelPelea.SetActive(false);
    }
}