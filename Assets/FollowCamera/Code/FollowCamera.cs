using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private bool followX = true;
    [SerializeField] private bool followY = true;
    [SerializeField] private float lookAhead = 5;
    [SerializeField] private float time = 5;
    private Vector3 velocity;


    private void LateUpdate()
    {
        Vector3 position = transform.position;
        if (followX)
        {
            position.x = player.position.x + player.right.x * lookAhead;
        }
        if (followY)
        {
            position.y = player.position.y;
        }

        transform.position = Vector3.SmoothDamp(transform.position, position, ref velocity, time);
    }
}
