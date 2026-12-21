using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class EnigmeLampes : MonoBehaviour
{
    [SerializeField]
    private LampeEnigme[] lampes;

    [SerializeField]
    private int longueurSequence = 3;

    [SerializeField]
    private float intervalle = 5f;

    public UnityEvent enigmeReussie;

    private int[] sequence;
    private int progression = 0;
    private bool enCours = false;
    private bool terminee = false;

    void Start()
    {
        GenererSequence();
        StartCoroutine(AfficherSequence());
    }

    /// <summary>
    /// Rempli la séquence avec des indices aléatoire
    /// </summary>
    void GenererSequence()
    {
        sequence = new int[longueurSequence];

        for (int i = 0; i < sequence.Length; i++)
        {
            sequence[i] = Random.Range(0, lampes.Length);
        }
    }

    /// <summary>
    /// Montre la séquence jusqu'à la réussite
    /// </summary>
    /// <returns>Attend 1 seconde avant de refaire la séquence</returns>
    IEnumerator AfficherSequence()
    {
        while (!terminee)
        {
            enCours = true;

            foreach (int numero in sequence)
            {
                lampes[numero].Allumer();
                yield return new WaitForSeconds(1f);

                lampes[numero].Eteindre();
                yield return new WaitForSeconds(0.5f);
            }

            enCours = false;

            yield return new WaitForSeconds(intervalle);
        }
    }

    /// <summary>
    /// Vérifie la lampe choisi et dit si réussie quand la séquence est complète
    /// </summary>
    /// <param name="numero">numéro de la bonne lampe</param>
    public void VerifierLampe(int numero)
    {
        if (enCours || terminee)
            return;

        if (numero == sequence[progression])
        {
            progression++;
            Debug.Log("Bonne lampe !");

            if (progression == sequence.Length)
            {
                terminee = true;
                Debug.Log("Énigme réussie !");
                enigmeReussie.Invoke();
            }
        }
        else
        {
            progression = 0;
            Debug.Log("Mauvais ordre !");
        }
    }
}