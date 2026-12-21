using UnityEngine;

public class PorteFinale : MonoBehaviour
{
    [SerializeField]
    private InventaireCle inventaire;

    [SerializeField]
    private Porte porte;

    /// <summary>
    /// Ouvre la porte seulement si le joueur possède la clé.
    /// </summary>
    public void Interagir()
    {
        if (inventaire.PossedeCle)
        {
            porte.Ouvrir();
        }
        else
        {
            Debug.Log("Tu as besoin de la clé !");
        }
    }
}