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
    private bool isX = false;
    private bool isY = false;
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
   
            float newX = targetPosition.x + moveDistanceX;
            targetPosition = new Vector3(17.5f, targetPosition.y, targetPosition.z);

            isMoving = true;
            isX = true;
    
        }
        else if (player.position.x <= 8f)
            {
            float newX = targetPosition.x + moveDistanceX;
            targetPosition = new Vector3(0, targetPosition.y, targetPosition.z);
            isMoving = true;
            isX = true;
            }

        if (player.position.y < -6f)
        {
            float newY = targetPosition.y - moveDistanceY;

            // Clamp new Y position between -13 and -3
            newY = Mathf.Clamp(newY, -12f, -3f);

            targetPosition = new Vector3(targetPosition.x, newY, targetPosition.z);
            isMoving = true;
            isY = true;
        }
            else if (player.position.y >= -6f)
        {
            float newY = targetPosition.y - moveDistanceY;

            // Clamp new Y position between -13 and -3
            newY = Mathf.Clamp(newY, -1f, 5f);

            targetPosition = new Vector3(targetPosition.x, newY, targetPosition.z);
            isMoving = true;
            isY = true;
        }
    }

    // Move camera toward targetPosition
    if (isMoving)
    {
        if (isY){
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        }
        else if (isX){
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        }

        if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
        {
            transform.position = targetPosition;
            isMoving = false;
            isX = false;
            isY = false;
        }
    }
}
}