using UnityEngine;

public class CylinderProximityNotifier : MonoBehaviour
{
    public delegate void CollisionAction();
    public static event CollisionAction OnCubeApproachedReference;
    private float proximityThreshold = 2f;
    private bool eventEmitted = false;

    void Update()
    {
        GameObject cubeObject = GameObject.FindGameObjectWithTag("Cube");
        if (!eventEmitted && cubeObject != null)
        {
            float distance = Vector3.Distance(cubeObject.transform.position,
                                                transform.position);

            if (distance < proximityThreshold)
            {
                eventEmitted = true;
                OnCubeApproachedReference?.Invoke();
            }
        }
    }
}
