using UnityEngine;

public class CubePlayer : MonoBehaviour
{
    private Rigidbody rigidbody;
    private Vector3 direction;
    private float speed = 2f;

    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        UpdateDirection();
    }

    private void FixedUpdate()
    {
        rigidbody.linearVelocity = 
            new Vector3(direction.x * speed, 
                        rigidbody.linearVelocity.y, 
                        direction.z * speed);
    }

    private void UpdateDirection()
    {
        float xAxisVelocity = Input.GetAxisRaw("Horizontal");
        float zAxisVelocity = Input.GetAxisRaw("Vertical");
        direction = new Vector3(xAxisVelocity, 0f, zAxisVelocity).normalized;
    }
}
