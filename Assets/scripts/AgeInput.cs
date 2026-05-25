using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AgeInput : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;

    public void CheckInput()
    {
        int number;

        // Try to parse the input as an integer
        if (int.TryParse(inputField.text, out number))
        {
            // Check if the number is within the desired range
            if (number >= 1 && number <= 99)
            {
                // The input is valid, you can use the 'number' variable here
                Debug.Log("Valid input: " + number);
            }
            else
            {
                inputField.text = "";
                Debug.Log("Invalid input: Number must be between 1 and 99.");
            }
        }
        else
        {
            inputField.text = "";
            Debug.Log("Invalid input: Please enter a valid number.");
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
