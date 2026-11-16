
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


    private void Update()
    {
        if (controles.actions["Interact"].WasPressedThisFrame())
        {
            Vector2 centreEcran = new Vector2(
                Screen.width / 2,
                Screen.height / 2
            );

            Ray rayon = camera.ScreenPointToRay(centreEcran);

            if (Physics.Raycast(rayon, out RaycastHit infoRaycast, distance))
            {
                Debug.Log("Objet détecté : " + infoRaycast.transform.name);
            }
        }
    }
}
