using UnityEngine;

public class CylinderProximityNotifier : MonoBehaviour
{
    public delegate void CollisionAction();
    public static event CollisionAction OnCubeApproachedReference;
    private Transform cube;
    private float proximityThreshold = 2f;
    private bool eventEmitted = false;

    void Start()
    {
        GameObject cubeObject = GameObject.FindGameObjectWithTag("Cube");
        if (cubeObject != null)
        {
            cube = cubeObject.transform;
        }
    }

    void Update()
    {
        if (cube != null && !eventEmitted) 
        {
            if (Vector3.Distance(cube.position, transform.position) < proximityThreshold)
            {
                eventEmitted = true;
                OnCubeApproachedReference?.Invoke();
            }
        }
    }
}
