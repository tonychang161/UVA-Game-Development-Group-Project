using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player; // reference to the player
    public float triggerXPosition = 8f; // when player's x > this, camera moves
    public float cameraMoveSpeed = 2f;  // how fast the camera moves

    private bool shouldMoveCamera = false;

    void Update()
    {
        if (player.position.x >= triggerXPosition)
        {
            shouldMoveCamera = true;
        }

        if (shouldMoveCamera)
        {
            // Move camera to the right smoothly
            if(transform.position.x <= 17){
                transform.position += new Vector3(cameraMoveSpeed * Time.deltaTime, 0, 0);
            }
        }
    }
}
