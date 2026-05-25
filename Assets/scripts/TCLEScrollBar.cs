using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class TCLEScrollRect : MonoBehaviour
{
    [SerializeField] GameObject agreeTCLEButton;
    [SerializeField] GameObject disagreeTCLEButton;
    [SerializeField] Scrollbar ScrollBarTCLE;
    // Start is called before the first frame update
    void Awake()
    {
        agreeTCLEButton.SetActive(false);
        disagreeTCLEButton.SetActive(false);
        //Debug.Log("TCLEScrollRECT// buttons are set to not be visible");
    }

    // Update is called once per frame
    void Update()
    {
        if (ScrollBarTCLE.value <= 0)
        {
            //Debug.Log("TCLEScrollRECT// buttons of TCLe are visible now!");
            agreeTCLEButton.SetActive(true);
            disagreeTCLEButton.SetActive(true);
        }
    }
}
