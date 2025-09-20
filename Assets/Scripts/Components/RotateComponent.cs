using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateComponent : MonoBehaviour
{
    [SerializeField] private float speed; 
    [SerializeField] private bool isClockWise;


    private int numberClockWise;
    void Start()
    {
        numberClockWise = isClockWise ? 1 : -1;
    }
    
    void Update()
    {
        transform.Rotate(Vector3.forward * speed * numberClockWise * Time.deltaTime);
    }
}
