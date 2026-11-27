using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraViewScript : MonoBehaviour
{
    public Camera mainCamera;
    public float viewDuration = 10f;

    private bool isViewing;
    private float timer;
    private Animator cameraAnimator; //

    private void Start()
    {
        // Disable the main camera initially
        mainCamera.enabled = false;

        // Get the animator to disable it later
        cameraAnimator = mainCamera.GetComponent<Animator>();

        // Start the timer
        timer = viewDuration;
        isViewing = true;
    }

    private void Update()
    {
        if (isViewing)
        {
            // Update the timer
            timer -= Time.deltaTime;

            if (timer <= 0f)
            {
                // Enable the main camera
                mainCamera.enabled = true;

                // Disable the animator so SmoothCameraFollow can work without shaking
                if (cameraAnimator != null)
                {
                    cameraAnimator.enabled = false;
                }

                isViewing = false;
                Destroy(this); //
            }
        }
    }
}