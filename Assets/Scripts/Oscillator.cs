using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Oscillator : MonoBehaviour
{
    Vector3 StartPos;
    [SerializeField]Vector3 MovementVector;
    float MovementFactor;
    [SerializeField]float period=2f;
    void Start()
    {
        StartPos=transform.position;
       
    }


    void Update()
    {
        if(period<=Mathf.Epsilon){return;}
        float cycles=Time.time/period;
        const float tau=Mathf.PI*2;
        float rawSinwave=Mathf.Sin(cycles*tau);
        MovementFactor=(rawSinwave+1)/2f;
        Vector3 offset=MovementVector*MovementFactor;
        transform.position=StartPos+offset;
    }
     
   
}
