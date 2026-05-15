using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionObject : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference interactAction;

    private bool isPlayerInside;

    private void OnEnable()
    {
        if (interactAction != null)
        {
            interactAction.action.Enable();
            interactAction.action.performed += OnInteractPerformed;
        }
    }

    private void OnDisable()
    {
        if (interactAction != null)
        {
            interactAction.action.performed -= OnInteractPerformed;
            interactAction.action.Disable();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInside = true;

            Debug.Log("Press E to interact");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
            StopInteract();
            Debug.Log("Interaction hidden");
        }
    }

    private void OnInteractPerformed(InputAction.CallbackContext context)
    {
        if (!isPlayerInside)
            return;

        Interact();
    }

    public virtual void Interact()
    {
        Debug.Log($"Interacted with {gameObject.name}");
    }

    public virtual void StopInteract()
    {
        Debug.Log($"Stopped interacting with {gameObject.name}");
    }
}