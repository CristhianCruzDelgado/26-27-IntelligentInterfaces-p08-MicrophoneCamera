using UnityEngine;

public class HumanoidObserver : MonoBehaviour
{
    private Rigidbody body;
    private Transform shield;
    private float moveSpeed = 2f;
    private float stopDistance = 0.2f;
    private bool isMoving = false;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        CylinderProximityNotifier.OnCubeApproachedReference += 
            HandleProximityEvent;
    }

    void OnDisable()
    {
        CylinderProximityNotifier.OnCubeApproachedReference -= 
            HandleProximityEvent;
    }

    private void HandleProximityEvent()
    {
        GameObject shieldObject = GameObject.FindGameObjectWithTag("Shield");
        if (shieldObject != null)
        {
            shield = shieldObject.transform;
            isMoving = true;
        }
    }

    private void FixedUpdate()
    {
        if (shield != null && isMoving)
        {
            Vector3 direction = shield.position - body.position;
            direction.y = 0f;

            if (direction.magnitude < stopDistance)
            {
                isMoving = false;
                body.linearVelocity = new Vector3(0f, body.linearVelocity.y, 0f);
                return;
            }

            Vector3 normalizedDirection = direction.normalized;
            body.MoveRotation(Quaternion.LookRotation(normalizedDirection));

            Vector3 nextPosition = 
                body.position + 
                normalizedDirection * moveSpeed * Time.fixedDeltaTime;
            body.MovePosition(nextPosition);
        }
    }
}
