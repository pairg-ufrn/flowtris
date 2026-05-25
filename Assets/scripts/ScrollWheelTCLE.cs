using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollWheelTCLE : MonoBehaviour
{
    [SerializeField] private Scrollbar scrollbar;
    public float scrollSensitivity = 0.1f; // Adjust this value for sensitivity

    void Update()
    {
        float scrollDelta = Input.GetAxis("Mouse ScrollWheel");

        if (scrollDelta != 0)
        {
            scrollbar.value += scrollDelta * scrollSensitivity;
        }
    }
}
