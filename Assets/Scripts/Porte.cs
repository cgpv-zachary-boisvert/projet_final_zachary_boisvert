using UnityEngine;

public class Porte : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private AudioSource sonOuverture;

    /// <summary>
    /// Lance l'animation d'ouverture et joue le son.
    /// </summary>
    public void Ouvrir()
    {
        animator.SetTrigger("Ouvrir");
        sonOuverture.Play();
    }
}