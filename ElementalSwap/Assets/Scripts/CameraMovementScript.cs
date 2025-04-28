using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 5f; // How fast the camera moves toward its new position

    private Vector3 targetPosition;
    private bool isMoving = false;

    // How much to move each time
    public float moveDistanceX = 8f; // you can adjust this
    public float moveDistanceY = 1f; // you can adjust this

    private void Start()
    {
        targetPosition = transform.position;
    }

private void Update()
{
    if (!isMoving)
    {
        if (player.position.x > 8f)
        {
   
            float newX = targetPosition.y + moveDistanceX;

            // Clamp new Y position between -13 and -3
             newX = Mathf.Clamp(newX, 8f, 26f);

            targetPosition += new Vector3(newX, targetPosition.y, targetPosition.z);
                isMoving = true;
    
        }
        else if (player.position.y < -6f)
        {
            float newY = targetPosition.y - moveDistanceY;

            // Clamp new Y position between -13 and -3
            newY = Mathf.Clamp(newY, -12f, -3f);

            targetPosition = new Vector3(targetPosition.x, newY, targetPosition.z);
            isMoving = true;
        }
    }

    // Move camera toward targetPosition
    if (isMoving)
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
        {
            transform.position = targetPosition;
            isMoving = false;
        }
    }
}
}