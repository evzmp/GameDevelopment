using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class CalculatorInputDisplay : MonoBehaviour
{
    public Text inputText;

    private string input = "";

    public void AppendInput(string value)
    {
        input += value;
        inputText.text = input;
        Debug.Log("input is:" + input);
    }

    public string GetInput()
    {
        return input;
    }

    public void ClearInput()
    {
        input = "";
        inputText.text = input;
        Debug.Log("Input cleared");
    }
}