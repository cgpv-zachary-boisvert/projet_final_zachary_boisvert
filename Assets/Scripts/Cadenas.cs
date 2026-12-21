using UnityEngine;
using UnityEngine.Events;
using TMPro;
using EtatsCadenas;

public class Cadenas : MonoBehaviour
{
    [SerializeField]
    private EnigmeCouleurs enigme;

    [SerializeField]
    public GameObject canvasCadenas;

    [SerializeField]
    private TMP_Text[] textesChiffres;

    [SerializeField]
    private TMP_Text texteResultat;

    /// <summary>
    /// Événement déclenché quand le bon code est entré.
    /// </summary>
    public UnityEvent cadenasReussi;

    private int[] chiffres = new int[4];

    public bool InteractionDemandee { get; private set; }
    public bool FermetureDemandee { get; private set; }
    public bool CodeCorrect { get; private set; }
    public MonoBehaviour scriptDeplacement;
    public MonoBehaviour scriptCamera;

    private EtatCadenas etatActuel;
    private EtatCadenas prochainEtat;

    /// <summary>
    /// Initialise la machine à états.
    /// </summary>
    private void Awake()
    {
        prochainEtat = new EtatVerrouille();
        etatActuel = null;
    }

    /// <summary>
    /// Initialise l'interface du cadenas.
    /// </summary>
    private void Start()
    {
        canvasCadenas.SetActive(false);
        ActualiserChiffres();
    }

    /// <summary>
    /// Exécute la machine à états et gère les transitions.
    /// </summary>
    private void Update()
    {
        if (prochainEtat != etatActuel)
        {
            prochainEtat.OnEntrer(this);
        }

        etatActuel = prochainEtat;
        prochainEtat = etatActuel.OnExecuter(this);

        if (etatActuel != prochainEtat)
        {
            etatActuel.OnSortir(this);
        }
    }

    /// <summary>
    /// Demande une interaction avec le cadenas.
    /// </summary>
    public void Interagir()
    {
        if (etatActuel is EtatVerrouille)
        {
            InteractionDemandee = true;
        }
    }

    /// <summary>
    /// Affiche le Canvas et libère la souris.
    /// </summary>
    public void OuvrirInterface()
    {
        InteractionDemandee = false;
        FermetureDemandee = false;

        texteResultat.text = "";
        canvasCadenas.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    /// <summary>
    /// Cache le Canvas et verrouille la souris.
    /// </summary>
    public void FermerInterface()
    {
        canvasCadenas.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    /// <summary>
    /// Demande la fermeture de l'interface.
    /// </summary>
    public void Fermer()
    {
        FermetureDemandee = true;
    }

    /// <summary>
    /// Augmente le chiffre sélectionné.
    /// </summary>
    public void Augmenter(int numero)
    {
        chiffres[numero]++;

        if (chiffres[numero] > 9)
        {
            chiffres[numero] = 0;
        }

        ActualiserChiffres();
    }

    /// <summary>
    /// Diminue le chiffre sélectionné.
    /// </summary>
    public void Diminuer(int numero)
    {
        chiffres[numero]--;

        if (chiffres[numero] < 0)
        {
            chiffres[numero] = 9;
        }

        ActualiserChiffres();
    }

    /// <summary>
    /// Actualise les chiffres dans l'interface.
    /// </summary>
    private void ActualiserChiffres()
    {
        for (int i = 0; i < chiffres.Length; i++)
        {
            textesChiffres[i].text = chiffres[i].ToString();
        }
    }

    /// <summary>
    /// Vérifie si le code entré est correct.
    /// </summary>
    public void Valider()
    {
        if (etatActuel is EtatSaisieCode)
        {
            CodeCorrect = enigme.VerifierCode(
                chiffres[0],
                chiffres[1],
                chiffres[2],
                chiffres[3]
            );

            if (!CodeCorrect)
            {
                texteResultat.text = "Code incorrect !";
            }
        }
    }
}