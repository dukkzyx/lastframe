using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator animator;
    [SerializeField]private CharacterController controller;

    void Start()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Velocidad REAL del CharacterController
        Vector3 velocidad = controller.velocity;
        velocidad.y = 0f; // ignorar caída/salto

        bool isMoving = velocidad.magnitude > 0.1f;

        animator.SetBool("IsRunning", isMoving);
    }
}