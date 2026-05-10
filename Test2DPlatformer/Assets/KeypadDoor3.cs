using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KeypadDoor3 : MonoBehaviour
{
    private string Answer = "0042";
    [SerializeField] private TextMeshProUGUI Ans;
    private bool isJumping;

    public void Number (int number)
    {
        if (isJumping)
        {
            return;
        }
        Debug.Log("patisame to" + number);
        Ans.text += number.ToString();
    }

    public void Execute() 
    {
        if (Ans.text == Answer) 
        {
			Ans.text = "WELL DONE!";
			GameObject door = GameObject.FindGameObjectWithTag("Door3");
			BoxCollider2D boxCollider = door.GetComponent<BoxCollider2D>();
			Destroy(boxCollider);

			// Change the color of the object to green
			Renderer renderer = door.GetComponent<Renderer>();
			renderer.material.color = Color.green;

            DisableInput();
        }
        else 
        {
            Ans.text = "INCORRECT CODE";
        }
    }

    public void SetJumping(bool jumping)
    {
        isJumping = jumping;
    }

    private void DisableInput()
{
    // Disable the interaction of all buttons in the keypad
    Button[] buttons = GetComponentsInChildren<Button>();
    foreach (Button button in buttons)
    {
        button.interactable = false;
    }
}
}
