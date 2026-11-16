
using UnityEngine;
using UnityEngine.InputSystem;

public class DeplacementJoueur : MonoBehaviour
{
    [SerializeField]
    private PlayerInput controles;

    [SerializeField]
    private float vitesseDeplacement;

    [SerializeField]
    private Rigidbody rb;

    [SerializeField]
    private Transform cameraTransform;

    private InputAction deplacement;

    void Start()
    {
        rb.GetComponent<Rigidbody>();

        if (controles == null)
            Debug.LogError("Player Input manquant");

        if (rb == null)
            Debug.LogError("Rigidbody manquant");

        if (cameraTransform == null)
            Debug.LogError("Camera manquante");

        deplacement = controles.actions["Move"];
    }

    void FixedUpdate()
    {
        Vector2 mouvement = deplacement.ReadValue<Vector2>();

        Vector3 avant = cameraTransform.forward;
        Vector3 droite = cameraTransform.right;

        avant.y = 0;
        droite.y = 0;

        Vector3 direction = avant.normalized * mouvement.y + droite.normalized * mouvement.x;

        rb.MovePosition(rb.position + direction * vitesseDeplacement * Time.fixedDeltaTime);
    }
}
