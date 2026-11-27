using UnityEngine;

public class SmoothCameraFollow : MonoBehaviour
{
    [Header("Car Targets")]
    public Transform target;    // PlayerCar
    public Transform target1;   // PlayerCar1
    public Transform target2;   // PlayerCar2

    [Header("Camera Settings")]
    public Vector3 offset = new Vector3(0, 3, -7);
    public float positionSmoothTime = 0.15f;
    public float rotationSpeed = 8f;

    private Vector3 _velocity = Vector3.zero;
    private Transform _activeTarget;

    void Start()
    {
        // Auto selects first available target on start
        if (target != null) _activeTarget = target;
        else if (target1 != null) _activeTarget = target1;
        else if (target2 != null) _activeTarget = target2;
    }

    // Call this from Button 1 in Inspector (OnClick)
    public void SwitchTocar1()
    {
        if (target != null)
            _activeTarget = target;
    }

    // Call this from Button 2 in Inspector (OnClick)
    public void SwitchToCar2()
    {
        if (target1 != null)
            _activeTarget = target1;
    }

    // Call this from Button 3 in Inspector (OnClick)
    public void SwitchToCar3()
    {
        if (target2 != null)
            _activeTarget = target2;
    }

    void LateUpdate()
    {
        if (_activeTarget == null) return;

        // Calculate desired position in world space
        Vector3 desiredPosition = _activeTarget.TransformPoint(offset);

        // SmoothDamp for smooth camera movement
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref _velocity,
            positionSmoothTime
        );

        // Smoothly rotate to look at the active car
        Quaternion targetRotation = Quaternion.LookRotation(
            _activeTarget.position - transform.position
        );
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}