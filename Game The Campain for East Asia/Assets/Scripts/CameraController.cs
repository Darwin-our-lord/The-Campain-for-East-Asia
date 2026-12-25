using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{

    InputAction MoveAction;
    InputAction SprintAction;
    InputAction ScrollAction;

    Vector3 lastChunkUpdatePos = new Vector3(0,0,0);
    private float pitch = 0f;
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
            float currentMoveSpeed = SprintAction.IsPressed() ? Settings.sprintMoveSpeed : Settings.moveSpeed;
            Vector3 moveDirection = new Vector3(moveInput.x, 0, moveInput.y);
            transform.Translate(moveDirection * currentMoveSpeed * Time.deltaTime, Space.Self);
        }
        if (ScrollAction.IsPressed())
        {
            float scrollInput = ScrollAction.ReadValue<float>();
            transform.Translate(Vector3.forward * scrollInput * Settings.scrollSpeed * Time.deltaTime, Space.Self);
        }
        if (Mouse.current.rightButton.isPressed)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            float rotationX = mouseDelta.x * Settings.rotationSpeed * Time.deltaTime;
            float rotationY = -mouseDelta.y * Settings.rotationSpeed * Time.deltaTime;
            transform.Rotate(Vector3.up, rotationX, Space.World);
            transform.Rotate(Vector3.right, rotationY, Space.Self);

            float attemptedPitch = pitch + rotationY;
            float clampedPitch = Mathf.Clamp(attemptedPitch, -90f, 90f);

            if (attemptedPitch != clampedPitch)
            {
                transform.Rotate(Vector3.right, clampedPitch - attemptedPitch, Space.Self);
            }

            pitch = clampedPitch;
        }
        if(Vector3.Distance(transform.position,lastChunkUpdatePos) > 5)
        {
            lastChunkUpdatePos = transform.position;
            ChunkManager.instance.SettleChunksVisual();
        }



    }
}
