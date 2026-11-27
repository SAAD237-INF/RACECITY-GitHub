using UnityEngine;
using UnityEngine.EventSystems;

// Attach this script to each button
// Set the ButtonType in Inspector for each button
public class MobileInput : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum ButtonType { Forward, Backward, Left, Right, Brake }

    [Header("Button Type")]
    public ButtonType buttonType;

    // Static booleans — PlayerCarController reads these
    public static bool isForward = false;
    public static bool isBackward = false;
    public static bool isLeft = false;
    public static bool isRight = false;
    public static bool isBrake = false;

    // Called when finger touches the button
    public void OnPointerDown(PointerEventData eventData)
    {
        SetButton(true);
    }

    // Called when finger lifts off the button
    public void OnPointerUp(PointerEventData eventData)
    {
        SetButton(false);
    }

    private void SetButton(bool value)
    {
        switch (buttonType)
        {
            case ButtonType.Forward: isForward = value; break;
            case ButtonType.Backward: isBackward = value; break;
            case ButtonType.Left: isLeft = value; break;
            case ButtonType.Right: isRight = value; break;
            case ButtonType.Brake: isBrake = value; break;
        }
    }

    // Safety — reset all inputs if object is disabled
    private void OnDisable()
    {
        SetButton(false);
    }
}