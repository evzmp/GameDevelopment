using UnityEngine;
using UnityEngine.UI;

public class OnClick : MonoBehaviour
{
    private Button button;

    public void Start()
    {
        // Get the Button component attached to the same GameObject
        button = GetComponent<Button>();

        // Add a listener to the button's onClick event
        button.onClick.AddListener(ButtonPressed);
    }

    public void ButtonPressed()
    {
        // This method will be called when the button is pressed
        Debug.Log("Button Pressed");
        // Add your custom logic here
    }
}