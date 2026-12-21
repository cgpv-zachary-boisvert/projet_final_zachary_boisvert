
using UnityEngine;
using SojaExiles;

public class InteractionTiroir : MonoBehaviour
{
    [SerializeField]
    private Drawer_Pull_X tiroir;

    [SerializeField]
    private Animator animator;

    private bool ouvert = false;

    /// <summary>
    /// Ouvre ou ferme le tiroir avec les animations du kit Brick Project Studio.
    /// </summary>
    public void Interagir()
    {
        if (ouvert == false)
        {
            animator.Play("openpull_01");
            ouvert = true;
        }
        else
        {
            animator.Play("closepush_01");
            ouvert = false;
        }
    }
}
