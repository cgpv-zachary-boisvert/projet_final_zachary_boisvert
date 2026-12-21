using UnityEngine;

public class ZoneFin : MonoBehaviour
{
    [SerializeField]
    private GameObject imageFin;

    /// <summary>
    /// Cache l'image de fin au début du jeu.
    /// </summary>
    private void Start()
    {
        imageFin.SetActive(false);
    }

    /// <summary>
    /// Affiche l'image de fin quand le joueur entre dans la zone.
    /// </summary>
    /// <param name="other">Collider entré dans la zone</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            imageFin.SetActive(true);
        }
    }
}