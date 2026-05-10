using UnityEngine;

public class CalculatorButton : MonoBehaviour
{
    public string value;

    private CalculatorInputDisplay inputDisplay;
    private Door door;

    private void Awake()
    {
        inputDisplay = FindObjectOfType<CalculatorInputDisplay>();
        door = FindObjectOfType<Door>();
    }

    public void OnClick()
    {
        if (!door.IsUnlocked)
        {
            inputDisplay.AppendInput(value);
            door.CheckCode(inputDisplay.GetInput());
        }
    }
}
