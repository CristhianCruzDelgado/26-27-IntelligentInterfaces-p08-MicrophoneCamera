using UnityEngine;

public class HumanoidObserver : MonoBehaviour
{
    private Rigidbody rigidbody;
    private Transform targetShield;
    private bool isMoving = false;
    private float moveSpeed = 2f;
    private float stopDistance = 0.2f;

    void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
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
            targetShield = shieldObject.transform;
            isMoving = true;
        }
    }

    private void FixedUpdate()
    {
        if (!isMoving || targetShield == null) return;

        Vector3 direction = targetShield.position - rigidbody.position;
        direction.y = 0f;

        if (direction.magnitude < stopDistance)
        {
            isMoving = false;
            rigidbody.linearVelocity = new Vector3(0f, rigidbody.linearVelocity.y, 0f);
            return;
        }

        Vector3 normalizedDirection = direction.normalized;

        if (normalizedDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(normalizedDirection);
            rigidbody.MoveRotation(targetRotation);
        }

        Vector3 nextPosition = rigidbody.position + normalizedDirection * moveSpeed * Time.fixedDeltaTime;
        rigidbody.MovePosition(nextPosition);
    }
}
