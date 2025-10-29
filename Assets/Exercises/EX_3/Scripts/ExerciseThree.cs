using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExerciseThree : MonoBehaviour
{
    [SerializeField] private int Number = 30;
    // Start is called before the first frame update
    void Start()
        // Avevo messo il primo if contenente "&&" come ultimo if e non stampava
        // "FizzBuzz", mentre inserendo questo if come prima condizione, ho risolto.
    {
        for (int i = 1; i < Number; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
            {
                Debug.Log("FizzBuzz");
            }
            else if (i % 3 == 0)
            {
                Debug.Log("Fizz");
            }
            else if (i % 5 == 0)
            {
                Debug.Log("Buzz");
            }
            else
            {
                Debug.Log(i);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
