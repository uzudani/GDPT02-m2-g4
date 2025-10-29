using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExerciseFive : MonoBehaviour
{
    [SerializeField] private int numberToFind;
    [SerializeField] private int arraySize;
    [SerializeField] private int numberOffset;
    // Start is called before the first frame update
    void Start()
    {
        int[] numbers = new int[arraySize];
        int min = numberToFind - numberOffset;
        int max = numberToFind + numberOffset;

        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = Random.Range(min, max);

            if (numbers[i] == numberToFind)
            {
                Debug.Log("Found");
            }
            else if (numbers[i] != numberToFind)
            {
                Debug.Log("Not Found");
            }
        }
        Debug.Log("Iteration Finished");


        // Update is called once per frame
        void Update()
        {

        }
    }
}
