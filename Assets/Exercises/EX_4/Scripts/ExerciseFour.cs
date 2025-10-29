using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExerciseFour : MonoBehaviour
{
    [SerializeField] private int StartNumber;
    [SerializeField] private int Amount;
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i <= Amount; i++)
        {
            int Number = StartNumber + i;
            Debug.Log(Number);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
