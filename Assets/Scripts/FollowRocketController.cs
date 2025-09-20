using UnityEngine;

public class FollowRocketComponent : MonoBehaviour
{
    [SerializeField] private Transform rocket;
    [SerializeField] private Vector3 offset;
    [SerializeField] private float smoothing;
    
    void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        var nextPosition = Vector3.Lerp(transform.position, rocket.position + offset, Time.fixedDeltaTime * smoothing);

        transform.position = nextPosition;
    }
}
