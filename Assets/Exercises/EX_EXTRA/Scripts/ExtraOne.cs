using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExtraOne : MonoBehaviour
{
    [SerializeField] private int Number;
    // Start is called before the first frame update
    void Start()
    // Fare stampare alla console la tabellina dell' inspector
    // ctrl+K+D Grazie Luca!!!
    {
        for (int i = 1; i <= 10; i++)
        {
            Debug.Log(i * Number);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
