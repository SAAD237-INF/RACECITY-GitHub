using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCarController : MonoBehaviour
{
    public static bool canControl = false;
    [Header("Wheels collider")]
    public WheelCollider frontLeftWheelCollider;
    public WheelCollider frontRightWheelCollider;
    public WheelCollider backLeftWheelCollider;
    public WheelCollider backRightWheelCollider;

    [Header("Wheels Transform")]
    public Transform frontLeftWheelTransform;
    public Transform frontRightWheelTransform;
    public Transform backLeftWheelTransform;
    public Transform backRightWheelTransform;

    [Header("Car Engine")]
    [HideInInspector]
    public float accelerationForce = 1500f;  // Keep for Timer.cs compatibility
    public float maxMotorTorque = 1800f;
    public float maxSpeed = 120f;
    public float torqueBuildRate = 3f;

    [Header("Reverse")]
    public float maxReverseSpeed = 30f;
    public float reverseTorque = 600f;

    [Header("Braking")]
    // FIX: Reduced brake torque � 8000 was way too strong causing car to lock up
    public float brakeTorque = 2000f;
    public float engineBrakeTorque = 150f;
    public float brakeEngageRate = 3f;

    [Header("Steering")]
    public float maxSteerAngle = 32f;
    public float highSpeedSteerAngle = 12f;
    public float steerResponseRate = 3f;
    public float steerReturnRate = 4f;
    private float _currentSteerAngle = 0f;

    [Header("Gear Simulation")]
    public float[] gearSpeeds = { 0f, 20f, 45f, 75f, 100f };
    public float[] gearTorque = { 0.5f, 0.65f, 0.8f, 0.9f, 1.0f };
    private int _gear = 0;

    [Header("Car Sounds")]
    public AudioSource audioSource;
    public AudioClip accelerationSound;
    public AudioClip slowAccelerationSound;
    public AudioClip stopSound;
    public AudioClip brakeSound;

    [Header("Wheel Friction Settings")]
    public float wheelMass = 50f;
    public float wheelDamping = 0.25f;
    public float suspensionForce = 45000f;
    public float suspensionDamping = 6000f;

    [Header("Stability Settings")]
    public float downForce = 500f;
    public float maxAngularVelocity = 3f;

    private float _currentMotorTorque = 0f;
    private float _currentBrakeTorque = 0f;
    private float currentSpeed = 0f;
    private bool _isBraking = false;
    private Rigidbody carRigidbody;

    // FIX: Mobile input smoothing and stabilization
    private float _smoothedInputHorizontal = 0f;
    private const float INPUT_SMOOTH_RATE = 6f;
    private const float INPUT_DEAD_ZONE = 0.05f;

    private void Start()
    {
        carRigidbody = GetComponent<Rigidbody>();
        carRigidbody.centerOfMass = new Vector3(0, -0.9f, 0);
        carRigidbody.maxAngularVelocity = maxAngularVelocity;

        SetupWheelFriction(frontLeftWheelCollider);
        SetupWheelFriction(frontRightWheelCollider);
        SetupWheelFriction(backLeftWheelCollider);
        SetupWheelFriction(backRightWheelCollider);
    }

    private void SetupWheelFriction(WheelCollider wheel)
    {
        wheel.mass = wheelMass;
        wheel.wheelDampingRate = wheelDamping;

        JointSpring suspension = wheel.suspensionSpring;
        suspension.spring = suspensionForce;
        suspension.damper = suspensionDamping;
        suspension.targetPosition = 0.5f;
        wheel.suspensionSpring = suspension;
        suspension.targetPosition = 0.3f;  // FIX: Lower target position for better grip
        wheel.suspensionSpring = suspension;
        wheel.suspensionDistance = 0.2f;

        WheelFrictionCurve forwardFriction = wheel.forwardFriction;
        forwardFriction.stiffness = 1.2f;  // FIX: Reduced from 1.5 to improve grip stability
        forwardFriction.extremumSlip = 0.4f;
        forwardFriction.extremumValue = 1f;
        forwardFriction.asymptoteSlip = 0.8f;
        forwardFriction.asymptoteValue = 0.5f;
        wheel.forwardFriction = forwardFriction;

        WheelFrictionCurve sidewaysFriction = wheel.sidewaysFriction;
        sidewaysFriction.stiffness = 1.2f;  // FIX: Reduced from 1.5 to improve cornering grip
        sidewaysFriction.extremumSlip = 0.25f;
        sidewaysFriction.extremumValue = 1f;
        sidewaysFriction.asymptoteSlip = 0.5f;
        sidewaysFriction.asymptoteValue = 0.75f;
        wheel.sidewaysFriction = sidewaysFriction;
    }

    private void Update()
    {
        if (!canControl) return; // LOCK: Block audio until GO
        HandleAudio();
    }

    private void FixedUpdate()
    {
        if (!canControl) return; // LOCK: Block all car physics until GO
        // FIX: Ensure consistent physics calculations regardless of frame rate
        currentSpeed = carRigidbody.linearVelocity.magnitude * 3.6f;
        UpdateGear();
        HandleAcceleration();
        HandleSteering();
        HandleBraking();
        UpdateWheelTransforms();
        ApplyDownforce();
    }

    private void UpdateGear()
    {
        _gear = 0;
        for (int i = 0; i < gearSpeeds.Length; i++)
        {
            if (currentSpeed >= gearSpeeds[i])
                _gear = Mathf.Min(i, gearTorque.Length - 1);
        }
    }

    private void HandleAcceleration()
    {
        // FIX: Don't apply motor torque while braking
        if (_isBraking) return;

        if (MobileInput.isForward)
        {
            if (currentSpeed < maxSpeed)
            {
                // FIX: Much slower torque build-up (increased from 3 to 1.2)
                // This makes acceleration gradual and controllable
                float targetTorque = maxMotorTorque * gearTorque[_gear];
                _currentMotorTorque = Mathf.Lerp(
                    _currentMotorTorque,
                    targetTorque,
                    Time.fixedDeltaTime * 1.2f  // 60% slower acceleration buildup
                );
            }
            else
            {
                _currentMotorTorque = Mathf.Lerp(_currentMotorTorque, 0f, Time.fixedDeltaTime * 2f);
            }

            // FIX: Always clear ALL brake torques before applying motor torque
            ClearAllBrakeTorques();

            frontLeftWheelCollider.motorTorque = _currentMotorTorque;
            frontRightWheelCollider.motorTorque = _currentMotorTorque;
            backLeftWheelCollider.motorTorque = _currentMotorTorque;
            backRightWheelCollider.motorTorque = _currentMotorTorque;
        }
        else if (MobileInput.isBackward)
        {
            if (currentSpeed < maxReverseSpeed)
            {
                // FIX: Slower reverse acceleration too
                _currentMotorTorque = Mathf.Lerp(
                    _currentMotorTorque,
                    -reverseTorque,
                    Time.fixedDeltaTime * 1.5f  // Slower reverse buildup
                );
            }
            else
            {
                _currentMotorTorque = Mathf.Lerp(_currentMotorTorque, 0f, Time.fixedDeltaTime * 2f);
            }

            // FIX: Always clear ALL brake torques before applying motor torque
            ClearAllBrakeTorques();

            frontLeftWheelCollider.motorTorque = _currentMotorTorque;
            frontRightWheelCollider.motorTorque = _currentMotorTorque;
            backLeftWheelCollider.motorTorque = _currentMotorTorque;
            backRightWheelCollider.motorTorque = _currentMotorTorque;
        }
        else
        {
            // No input � gradually reduce torque and apply light engine braking
            _currentMotorTorque = Mathf.Lerp(_currentMotorTorque, 0f, Time.fixedDeltaTime * 4f);

            frontLeftWheelCollider.motorTorque = 0f;
            frontRightWheelCollider.motorTorque = 0f;
            backLeftWheelCollider.motorTorque = 0f;
            backRightWheelCollider.motorTorque = 0f;

            // Light engine braking only on rear wheels, but only if not braking
            if (!_isBraking && currentSpeed > 5f)
            {
                backLeftWheelCollider.brakeTorque = engineBrakeTorque;
                backRightWheelCollider.brakeTorque = engineBrakeTorque;
            }
        }
    }

    private void HandleSteering()
    {
        // FIX: Smooth input handling for mobile with dead zone
        float rawHorizontalInput = 0f;
        if (MobileInput.isLeft) rawHorizontalInput = -1f;
        else if (MobileInput.isRight) rawHorizontalInput = 1f;

        // Apply dead zone to prevent drift
        if (Mathf.Abs(rawHorizontalInput) < INPUT_DEAD_ZONE)
            rawHorizontalInput = 0f;

        // Smooth the input to reduce jitter from touch controls
        _smoothedInputHorizontal = Mathf.Lerp(
            _smoothedInputHorizontal,
            rawHorizontalInput,
            Time.fixedDeltaTime * INPUT_SMOOTH_RATE
        );

        // FIX: Improved steering angle calculation with better speed ratio
        float speedRatio = Mathf.Clamp01(currentSpeed / maxSpeed);

        // FIX: Smoother and more realistic high-speed steering reduction
        // Using quadratic interpolation for natural feel
        float steerReduction = speedRatio * speedRatio;
        float targetMaxSteer = Mathf.Lerp(maxSteerAngle, highSpeedSteerAngle, steerReduction);
        float targetSteer = _smoothedInputHorizontal * targetMaxSteer;

        // FIX: Much slower steering response for controlled handling (reduced from 2x to 1x)
        if (_smoothedInputHorizontal != 0)
        {
            _currentSteerAngle = Mathf.Lerp(
                _currentSteerAngle,
                targetSteer,
                Time.fixedDeltaTime * steerResponseRate * 0.8f  // 20% slower response for control
            );
        }
        else
        {
            // FIX: Slower return to center for stable cornering (reduced from 1.75x to 1x)
            _currentSteerAngle = Mathf.Lerp(
                _currentSteerAngle,
                0f,
                Time.fixedDeltaTime * steerReturnRate * 1f  // Normal return speed
            );
        }

        frontLeftWheelCollider.steerAngle = _currentSteerAngle;
        frontRightWheelCollider.steerAngle = _currentSteerAngle;
    }

    private void HandleBraking()
    {
        _isBraking = MobileInput.isBrake;

        if (_isBraking)
        {
            // Cut motor torque immediately when braking
            _currentMotorTorque = 0f;
            frontLeftWheelCollider.motorTorque = 0f;
            frontRightWheelCollider.motorTorque = 0f;
            backLeftWheelCollider.motorTorque = 0f;
            backRightWheelCollider.motorTorque = 0f;

            // FIX: Gradual brake engagement for smooth deceleration
            _currentBrakeTorque = Mathf.Lerp(
                _currentBrakeTorque,
                brakeTorque,
                Time.fixedDeltaTime * brakeEngageRate * 0.8f  // Slightly slower engagement
            );
        }
        else
        {
            // FIX: Smooth brake release for realistic feel
            _currentBrakeTorque = Mathf.Lerp(
                _currentBrakeTorque,
                0f,
                Time.fixedDeltaTime * 4f  // Slower release
            );

            // FIX: Force zero brake torque when very close to zero
            if (_currentBrakeTorque < 10f)
                _currentBrakeTorque = 0f;
        }

        frontLeftWheelCollider.brakeTorque = _currentBrakeTorque;
        frontRightWheelCollider.brakeTorque = _currentBrakeTorque;
        backLeftWheelCollider.brakeTorque = _currentBrakeTorque;
        backRightWheelCollider.brakeTorque = _currentBrakeTorque;
    }

    // FIX: Helper to clear all brake torques at once
    private void ClearAllBrakeTorques()
    {
        _currentBrakeTorque = 0f;
        frontLeftWheelCollider.brakeTorque = 0f;
        frontRightWheelCollider.brakeTorque = 0f;
        backLeftWheelCollider.brakeTorque = 0f;
        backRightWheelCollider.brakeTorque = 0f;
    }

    private void ApplyDownforce()
    {
        // FIX: Reduced downforce to prevent sliding at high speeds
        if (currentSpeed > 20f)
        {
            float speedFactor = Mathf.Clamp01(currentSpeed / maxSpeed);
            carRigidbody.AddForce(-transform.up * downForce * speedFactor * 0.5f);  // 50% less downforce
        }
    }

    private void HandleAudio()
    {
        if (audioSource == null) return;

        if (MobileInput.isForward && currentSpeed > 1f)
        {
            if (audioSource.clip != accelerationSound)
            {
                audioSource.clip = accelerationSound;
                audioSource.Play();
            }
            // FIX: Better audio pitch mapping to actual speed/gear
            float gearPitch = 0.6f + (_gear * 0.25f);  // 0.6 to 1.6 based on gear
            float speedPitch = Mathf.Lerp(0.8f, 1.4f, Mathf.Clamp01(currentSpeed / maxSpeed));
            audioSource.pitch = Mathf.Lerp(gearPitch, speedPitch, 0.7f);
        }
        else if (currentSpeed < 1f)
        {
            if (audioSource.clip != stopSound)
            {
                audioSource.clip = stopSound;
                audioSource.Play();
            }
        }
    }

    private void UpdateWheelTransforms()
    {
        UpdateWheel(frontLeftWheelCollider, frontLeftWheelTransform);
        UpdateWheel(frontRightWheelCollider, frontRightWheelTransform);
        UpdateWheel(backLeftWheelCollider, backLeftWheelTransform);
        UpdateWheel(backRightWheelCollider, backRightWheelTransform);
    }

    private void UpdateWheel(WheelCollider col, Transform tr)
    {
        Vector3 pos;
        Quaternion rot;
        col.GetWorldPose(out pos, out rot);
        tr.position = pos;
        tr.rotation = rot;
    }
}