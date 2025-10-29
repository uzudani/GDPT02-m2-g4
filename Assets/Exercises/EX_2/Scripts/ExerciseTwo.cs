using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EX_2 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int[] Number = new int[4];
        Number[0] = 7;
        Number[1] = 14;
        Number[2] = 21;
        Number[3] = 28;

        int sum = Number[0] + Number[1] + Number[2] + Number[3];
        int multiplication = Number[0] * Number[1] * Number[2] * Number[3];

        Debug.Log("Sum: " + sum);
        Debug.Log("Multiplication: " + multiplication);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
