using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] float MainThrust = 100f;
    [SerializeField] float RotationSpeed = 1f;
    [SerializeField] ParticleSystem thruster;
    [SerializeField] ParticleSystem thruster2;
    [SerializeField] ParticleSystem engine;
    [SerializeField]float fuel=100f;


    AudioSource AudioSource;
    public bool IsAlive = true;

    void Start()
    {

        rb = GetComponent<Rigidbody>();
        AudioSource = GetComponent<AudioSource>();
    }


    void Update()
    {

        if (IsAlive)
        {
            ProcessThrust();
            ProcessRotation();
        }

    }
    public int getFuel(){
return (int)fuel;
    }
    public void Disablecontrol()
    {
        IsAlive = false;
        AudioSource.Stop();
        engine.Stop();
        thruster.Stop();
        thruster2.Stop();
    }
    void ProcessThrust()
    {
        if (Input.GetKey(KeyCode.Space)&&fuel>=0)
        {
            rb.AddRelativeForce(Vector3.up * MainThrust * Time.deltaTime);
float fuelspend=10*Time.deltaTime;
fuel=fuel-fuelspend;
            if (!AudioSource.isPlaying)
            {
                engine.Play();
                AudioSource.Play();

            }

        }
        else
        {
            engine.Stop();

            if (AudioSource.isPlaying)
            {
                AudioSource.Stop();

            }

        }

    }
    void ProcessRotation()
    {
        float x = Input.GetAxis("Horizontal");

        if (x < 0)
        {
            if (!thruster2.isPlaying)
            {
                thruster2.Play();
            }
           ApplyRotation(RotationSpeed);
}
        else
                if (x > 0)
        {
            if (!thruster.isPlaying)
            {
                thruster.Play();
            }

            ApplyRotation(-RotationSpeed);

        }
        else
        {
            thruster.Stop();
            thruster2.Stop();
        }

    }


    void ApplyRotation(float RotationValue)
    {

        rb.AddTorque(Vector3.forward * RotationValue * Time.deltaTime);

    }
}
