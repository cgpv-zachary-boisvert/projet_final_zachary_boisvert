using UnityEngine;

public class Cle : MonoBehaviour
{
    [SerializeField]
    private InventaireCle inventaire;

    public void Interagir()
    {
        inventaire.AjouterCle();
        gameObject.SetActive(false);
    }
}