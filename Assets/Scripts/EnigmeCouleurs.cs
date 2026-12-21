using UnityEngine;

public class EnigmeCouleurs : MonoBehaviour
{
    [SerializeField]
    private GameObject[] poolRouge;

    [SerializeField]
    private GameObject[] poolBleu;

    [SerializeField]
    private GameObject[] poolVert;

    [SerializeField]
    private GameObject[] poolJaune;

    private int nombreRouge;
    private int nombreBleu;
    private int nombreVert;
    private int nombreJaune;

    /// <summary>
    /// Initialise l'énigme au démarrage.
    /// </summary>
    private void Start()
    {
        GenererObjets();
    }

    /// <summary>
    /// Génère le nombre d'images de chaque couleur.
    /// </summary>
    private void GenererObjets()
    {
        nombreRouge = ActiverPool(poolRouge);
        nombreBleu = ActiverPool(poolBleu);
        nombreVert = ActiverPool(poolVert);
        nombreJaune = ActiverPool(poolJaune);

        Debug.Log("Code : " + nombreBleu + nombreJaune
    + nombreRouge + nombreVert);
    }

    /// <summary>
    /// Active un nombre aléatoire d'images dans un pool.
    /// </summary>
    private int ActiverPool(GameObject[] pool)
    {
        int nombre = Random.Range(1, pool.Length + 1);

        for (int i = 0; i < pool.Length; i++)
        {
            pool[i].SetActive(i < nombre);
        }

        return nombre;
    }

    /// <summary>
    /// Vérifie si le code entré dans le cadenas est correct.
    /// </summary>
    public bool VerifierCode(int bleu, int jaune, int rouge, int vert)
    {
        return bleu == nombreBleu &&
               jaune == nombreJaune &&
               rouge == nombreRouge &&
               vert == nombreVert;
    }
}