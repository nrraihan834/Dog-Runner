using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float forwardSpeed = 5f;
    public float jumpForce = 8f;
    public float laneDistance = 3f;
    public LayerMask groundLayer;
    private CharacterController controller;
    private Vector3 direction;
    private int targetLane = 0; // middle lane
    private bool isSliding = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Always move forward
        direction.z = forwardSpeed;

        // Gravity
        direction.y += Physics.gravity.y * Time.deltaTime;

        // Jump
        if (Input.GetKeyDown(KeyCode.UpArrow) && IsGrounded())
            Jump();

        // Slide
        if (Input.GetKeyDown(KeyCode.DownArrow) && !isSliding)
            StartCoroutine(Slide());

        // Lane change
        if (Input.GetKeyDown(KeyCode.LeftArrow)) targetLane = Mathf.Max(-1, targetLane - 1);
        if (Input.GetKeyDown(KeyCode.RightArrow)) targetLane = Mathf.Min(1, targetLane + 1);

        // Move to target lane
        Vector3 targetPosition = transform.position.z * Vector3.forward +
                                 transform.position.y * Vector3.up;
        if (targetLane == -1) targetPosition += Vector3.left * laneDistance;
        if (targetLane == 1) targetPosition += Vector3.right * laneDistance;
        transform.position = Vector3.Lerp(transform.position, targetPosition, 10 * Time.deltaTime);

        controller.Move(direction * Time.deltaTime);
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 0.2f, groundLayer);
    }

    void Jump()
    {
        direction.y = jumpForce;
    }

    System.Collections.IEnumerator Slide()
    {
        isSliding = true;
        controller.height = 0.5f;
        yield return new WaitForSeconds(1f);
        controller.height = 2f;
        isSliding = false;
    }
}