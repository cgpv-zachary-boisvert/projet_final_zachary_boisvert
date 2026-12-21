using UnityEngine;

public class Porte : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private AudioSource sonOuverture;

    public void Ouvrir()
    {
        animator.SetTrigger("Ouvrir");
        sonOuverture.Play();
    }
}