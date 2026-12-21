using UnityEngine;

public class InventaireCle : MonoBehaviour
{
    [SerializeField]
    private GameObject imageCle;

    public bool PossedeCle { get; private set; }

    private void Start()
    {
        imageCle.SetActive(false);
    }

    public void AjouterCle()
    {
        PossedeCle = true;
        imageCle.SetActive(true);
    }
}