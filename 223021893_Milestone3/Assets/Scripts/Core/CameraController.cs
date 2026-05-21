using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Follow Player Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private float followSpeed = 5f;      // Smooth follow speed
    [SerializeField] private float aheadDistance = 2f;    // How far ahead to look
    [SerializeField] private float lookAheadSpeed = 8f;   // How fast lookAhead adapts

    [Header("Room Transition (Optional)")]
    [SerializeField] private bool useRoomLocking = false; // Disable to always follow player
    [SerializeField] private float roomTransitionSpeed = 3f;

    private float currentLookAhead;
    private float targetLookAhead;
    private float roomTargetX;
    private Vector3 velocity = Vector3.zero;

    private void LateUpdate()
    {
        if (useRoomLocking)
        {
            // Room locking mode: camera moves to a fixed X position
            Vector3 targetPos = new Vector3(roomTargetX, transform.position.y, transform.position.z);
            transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, 1f / roomTransitionSpeed);
        }
        else if (player != null)
        {
            // Follow player with look‑ahead
            // Determine look direction (using player's localScale.x as facing direction)
            float facing = Mathf.Sign(player.localScale.x);
            targetLookAhead = facing * aheadDistance;
            currentLookAhead = Mathf.Lerp(currentLookAhead, targetLookAhead, Time.deltaTime * lookAheadSpeed);

            float targetX = player.position.x + currentLookAhead;
            Vector3 targetPos = new Vector3(targetX, transform.position.y, transform.position.z);
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * followSpeed);
        }
    }

    // Call this when the player enters a new room (only if useRoomLocking is true)
    public void MoveToNewRoom(Transform newRoom)
    {
        if (useRoomLocking)
        {
            roomTargetX = newRoom.position.x;
        }
    }

    // Optional: switch between modes at runtime
    public void SetRoomLocking(bool enable)
    {
        useRoomLocking = enable;
        if (!enable && player != null)
        {
            // Immediately snap camera to player when disabling room locking
            transform.position = new Vector3(player.position.x, transform.position.y, transform.position.z);
        }
    }
}