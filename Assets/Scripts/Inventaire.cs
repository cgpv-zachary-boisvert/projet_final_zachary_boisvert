using UnityEngine;

public class InventaireCle : MonoBehaviour
{
    [SerializeField]
    private GameObject imageCle;

    /// <summary>
    /// Indique si le joueur possède la clé.
    /// </summary>
    public bool PossedeCle { get; private set; }

    /// <summary>
    /// Cache l'image de la clé au début du jeu.
    /// </summary>
    private void Start()
    {
        imageCle.SetActive(false);
    }

    /// <summary>
    /// Donne la clé au joueur et affiche son image.
    /// </summary>
    public void AjouterCle()
    {
        PossedeCle = true;
        imageCle.SetActive(true);
    }
}