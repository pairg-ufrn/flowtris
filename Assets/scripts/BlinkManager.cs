using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlinkManager : MonoBehaviour
{
    //this is a class created to handle the tiles blinking when a line is completed
    //it was necessary to create this only because for the tiles blink there's a call to a new concurrent routine (Coroutine)
    //and for Coroutines to be started, the class needs to be Monobehaviour in UNity. Therefore, I created a blink manager
    private static BlinkManager blinkManager;

    public static BlinkManager Instance
    {
        get
        {
            if (blinkManager == null)
            {
                blinkManager = new GameObject("BlinkManager").AddComponent<BlinkManager>();//pega o opbjeto BlinkManager que tem o script dos blinkingObjects
            }
            return blinkManager;
        }
    }

    public new Coroutine StartCoroutine(IEnumerator routine)
    {
        return base.StartCoroutine(routine);
    }

    public new void StopCoroutine(Coroutine routine)
    {
        base.StopCoroutine(routine);
    }
}
