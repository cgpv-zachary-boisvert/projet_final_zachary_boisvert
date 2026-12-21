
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

    /// <summary>
    /// Éteint la lampe au début du jeu.
    /// </summary>
    void Start()
    {
        Eteindre();
    }

    /// <summary>
    /// Transmet le choix du joueur à l'énigme et allume la lampe un instant.
    /// </summary>
    public void Interagir()
    {
        enigme.VerifierLampe(numero);
        StopAllCoroutines();
        StartCoroutine(AllumerLumiere());
    }

    /// <summary>
    /// Allume la lumière pendant une seconde.
    /// </summary>
    private IEnumerator AllumerLumiere()
    {
        lumiere.enabled = true;

        yield return new WaitForSeconds(1f);

        lumiere.enabled = false;
    }

    /// <summary>
    /// Allume la lumière.
    /// </summary>
    public void Allumer()
    {
        lumiere.enabled = true;
    }

    /// <summary>
    /// Éteint la lumière.
    /// </summary>
    public void Eteindre()
    {
        lumiere.enabled = false;
    }
}
