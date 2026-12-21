using UnityEngine;

public class Cle : MonoBehaviour
{
    [SerializeField]
    private InventaireCle inventaire;

    /// <summary>
    /// Ajoute la clé à l'inventaire et la retire de la scène.
    /// </summary>
    public void Interagir()
    {
        inventaire.AjouterCle();
        gameObject.SetActive(false);
    }
}