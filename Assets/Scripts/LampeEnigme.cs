
using System.Collections;
using UnityEngine;

public class LampeEnigme : MonoBehaviour
{
    [SerializeField]
    private EnigmeLampes enigme;

    [SerializeField]
    private int numero;

    [SerializeField]
    private Light lumiere;

    private bool allumee = false;

    void Start()
    {
        Eteindre();
    }

    public void Interagir()
    {
        enigme.VerifierLampe(numero);
        StopAllCoroutines();
        StartCoroutine(AllumerLumiere());
    }

    private IEnumerator AllumerLumiere()
    {
        lumiere.enabled = true;

        yield return new WaitForSeconds(1f);

        lumiere.enabled = false;
    }

    public void Allumer()
    {
        lumiere.enabled = true;
    }

    public void Eteindre()
    {
        lumiere.enabled = false;
    }
}
