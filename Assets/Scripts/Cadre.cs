using UnityEngine;

public class Cadre : MonoBehaviour
{
    [SerializeField]
    private Animator animator;
    private bool deplace = false;


    /// <summary>
    /// Lance l'animation du cadre
    /// </summary>
    public void Interagir()
    {
        deplace = !deplace;
        animator.SetBool("Deplace", deplace);
    }
}
