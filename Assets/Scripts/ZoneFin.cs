using UnityEngine;

public class ZoneFin : MonoBehaviour
{
    [SerializeField]
    private GameObject imageFin;

    private void Start()
    {
        imageFin.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            imageFin.SetActive(true);
        }
    }
}