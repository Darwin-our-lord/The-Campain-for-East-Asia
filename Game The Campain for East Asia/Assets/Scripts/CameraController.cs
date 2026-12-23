using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 5f; // Speed of camera rotation
    [SerializeField] float moveSpeed = 5f; // Speed of camera movement  
    [SerializeField] float sprintMoveSpeed = 15f; // Speed of camera movement  
    [SerializeField] float scrollSpeed = 30f; // Speed of camera scroll

    InputAction MoveAction;
    InputAction SprintAction;
    InputAction ScrollAction;
    private void Awake()
    {
        MoveAction = InputSystem.actions.FindAction("Move", throwIfNotFound: true);
        SprintAction = InputSystem.actions.FindAction("Sprint", throwIfNotFound: true);
        ScrollAction = InputSystem.actions.FindAction("Scroll", throwIfNotFound: true);
    }

    // Update is called once per frame
    void Update()
    {
        if (MoveAction.IsPressed())
        {
            Vector2 moveInput = MoveAction.ReadValue<Vector2>();
            float currentMoveSpeed = SprintAction.IsPressed() ? sprintMoveSpeed : moveSpeed;
            Vector3 moveDirection = new Vector3(moveInput.x, 0, moveInput.y);
            transform.Translate(moveDirection * currentMoveSpeed * Time.deltaTime, Space.Self);
        }
        if (ScrollAction.IsPressed())
        {
            float scrollInput = ScrollAction.ReadValue<float>();
            transform.Translate(Vector3.forward * scrollInput * scrollSpeed * Time.deltaTime, Space.Self);
        }
        if (Mouse.current.rightButton.isPressed)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            float rotationX = mouseDelta.x * rotationSpeed * Time.deltaTime;
            float rotationY = -mouseDelta.y * rotationSpeed * Time.deltaTime;
            transform.Rotate(Vector3.up, rotationX, Space.World);
            transform.Rotate(Vector3.right, rotationY, Space.Self);
        }



    }
}
