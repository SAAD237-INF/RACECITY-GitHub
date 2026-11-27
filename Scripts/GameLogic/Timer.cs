using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [Header("Timer")]
    public float countDownTimer = 5f;

    [Header("Things to stop")]
    public PlayerCarController playerCarController;
    public PlayerCarController playerCarController1;
    public PlayerCarController playerCarController2;
    public OpponentCar opponentCar;
    public OpponentCar opponentCar1;
    public OpponentCar opponentCar2;


    public Text countDownText;

    void Start()
    {
        PlayerCarController.canControl = false; // LOCK: freeze player car at start
        StartCoroutine(TimeCount());
    }

    void Update()
    {
        if (countDownTimer > 1)
        {
            // Stop all player cars � null checks prevent errors if any are unassigned
            if (playerCarController != null) playerCarController.accelerationForce = 0f;
            if (playerCarController1 != null) playerCarController1.accelerationForce = 0f;
            if (playerCarController2 != null) playerCarController2.accelerationForce = 0f;

            // Stop all opponent cars
            if (opponentCar != null) opponentCar.movingSpeed = 0f;
            if (opponentCar1 != null) opponentCar1.movingSpeed = 0f;
            if (opponentCar2 != null) opponentCar2.movingSpeed = 0f;

        }
        else if (countDownTimer <= 0)
        {
            // Release all player cars with correct acceleration value (1500 not 300)
            if (playerCarController != null) playerCarController.accelerationForce = 1500f;
            if (playerCarController1 != null) playerCarController1.accelerationForce = 1500f;
            if (playerCarController2 != null) playerCarController2.accelerationForce = 1500f;

            // Release all opponent cars
            if (opponentCar != null) opponentCar.movingSpeed = 12f;
            if (opponentCar1 != null) opponentCar1.movingSpeed = 13f;
            if (opponentCar2 != null) opponentCar2.movingSpeed = 14f;

        }
    }

    IEnumerator TimeCount()
    {
        while (countDownTimer > 0)
        {
            countDownText.text = countDownTimer.ToString();
            yield return new WaitForSeconds(1f);
            countDownTimer--;
        }

        countDownText.text = "GO!";
        PlayerCarController.canControl = true; // UNLOCK: allow player to drive
        yield return new WaitForSeconds(1f);
        countDownText.gameObject.SetActive(false);
    }
}