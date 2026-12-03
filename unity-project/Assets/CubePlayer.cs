using UnityEngine;

public class CubePlayer : MonoBehaviour
{
    private Rigidbody body;
    private Vector3 direction;
    private float speed = 2f;

    void Start()
    {
        body = GetComponent<Rigidbody>();
    }

    void Update()
    {
        UpdateDirection();
    }

    private void FixedUpdate()
    {
        body.linearVelocity = 
            new Vector3(direction.x * speed, 
                        body.linearVelocity.y, 
                        direction.z * speed);
    }

    private void UpdateDirection()
    {
        float xAxisVelocity = Input.GetAxisRaw("Horizontal");
        float zAxisVelocity = Input.GetAxisRaw("Vertical");
        direction = new Vector3(xAxisVelocity, 0f, zAxisVelocity).normalized;
    }
}
