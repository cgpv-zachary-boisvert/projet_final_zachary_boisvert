using UnityEngine;

public class PorteFinale : MonoBehaviour
{
    [SerializeField]
    private InventaireCle inventaire;

    [SerializeField]
    private Porte porte;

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