
using SojaExiles;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionJoueur : MonoBehaviour
{
    [SerializeField]
    private Camera camera;

    [SerializeField]
    private float distance = 3f;

    [SerializeField]
    private PlayerInput controles;

    [SerializeField]
    private GameObject texteInteraction;

    private void Update()
    {
        texteInteraction.SetActive(false);

        DetecterObjet();
    }

    /// <summary>
    /// Crée un rayon à partir du centre de l'écran.
    /// </summary>
    private Ray CreerRayon()
    {
        Vector2 centreEcran = new Vector2(
            Screen.width / 2,
            Screen.height / 2
        );

        return camera.ScreenPointToRay(centreEcran);
    }

    /// <summary>
    /// Détecte les objets devant le joueur à l'aide d'un Raycast.
    /// </summary>
    private void DetecterObjet()
    {
        Ray rayon = CreerRayon();

        if (Physics.Raycast(rayon, out RaycastHit infoRaycast, distance))
        {
            VerifierInteraction(infoRaycast);
        }
    }

    /// <summary>
    /// Vérifie si l'objet détecté est interactif et permet
    /// au joueur d'interagir avec celui-ci.
    /// </summary>
    private void VerifierInteraction(RaycastHit infoRaycast)
    {
        LampeEnigme lampe = infoRaycast.collider.GetComponentInParent<LampeEnigme>();
        Cadre cadre = infoRaycast.collider.GetComponentInParent<Cadre>();
        Cadenas cadenas = infoRaycast.collider.GetComponentInParent<Cadenas>();
        Cle cle = infoRaycast.collider.GetComponentInParent<Cle>();
        InteractionTiroir tirroir = infoRaycast.collider.GetComponentInParent<InteractionTiroir>();
        PorteFinale porteFinale = infoRaycast.collider.GetComponentInParent<PorteFinale>();

        if (lampe != null || cadre != null || cadenas != null || tirroir != null || cle != null || porteFinale != null)
        {
            texteInteraction.SetActive(true);

            if (controles.actions["Interact"].WasPressedThisFrame())
            {
                if (lampe != null)
                {
                    lampe.Interagir();
                }
                else if (cadre != null)
                {
                    cadre.Interagir();
                }
                else if (cadenas != null)
                {
                    cadenas.Interagir();
                }
                else if (cle != null)
                {
                    cle.Interagir();
                }
                else if (porteFinale != null)
                {
                    porteFinale.Interagir();
                }
                else if (tirroir != null)
                {
                    tirroir.Interagir();
                }
            }
        }
    }
}
