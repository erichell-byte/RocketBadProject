using System;
using TouchControlsKit;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RocketController : MonoBehaviour
{
    [SerializeField] private int flyForce;
    [SerializeField] private float rotSpeed;
    [SerializeField] ParticleSystem firstParticle;
    [SerializeField] ParticleSystem secondParticle;
    [SerializeField] BadThingsDetectorComponent _badThingsDetectorComponent;

    private readonly string _horizontalAxis = "Horizontal";
    private Rigidbody _rb;
    private bool isRotationLeft;
    private bool isRotationRight;

    public Action OnRocketStartLaunch;
    public Action OnRocketStopLaunch;
    
    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }
    
    private void Update()
    {
        Launch();
        Rotate();
        CheckUIButton();
    }

    private void CheckUIButton()
    {
        if( TCKInput.GetAction( "RotateLeft", EActionEvent.Press ) )
        {
            RotateLeft();
        }
        if( TCKInput.GetAction( "RotateRight", EActionEvent.Press ) )
        {
            RotateRight();
        }
        
    }

    private void RotateRight()
    {
        transform.Rotate(Vector3.forward * rotSpeed * Time.deltaTime);
    }

    private void RotateLeft()
    {
        transform.Rotate(-Vector3.forward * rotSpeed * Time.deltaTime);
    }

    public void Launch()
    {
        if (Input.GetKey(KeyCode.Space) || TCKInput.GetAction( "Launch", EActionEvent.Press ))
        {
            _rb.AddRelativeForce(Vector3.up * flyForce * Time.deltaTime);
            
            if (!firstParticle.isPlaying && !secondParticle.isPlaying)
            {
                firstParticle.Play();
                secondParticle.Play();
            }
            else
            {
                var firstParticleMain = firstParticle.main;
                firstParticleMain.startLifetime = 1.5f;
                var secondParticleMain = secondParticle.main;
                secondParticleMain.startLifetime = 1.5f;
            }
            OnRocketStartLaunch?.Invoke();
        }
        else
        {
            var firstParticleMain = firstParticle.main;
            firstParticleMain.startLifetime = 0f;
            var secondParticleMain = secondParticle.main;
            secondParticleMain.startLifetime = 0f;
            OnRocketStopLaunch?.Invoke();
        }
    }
    
    private void Rotate()
    {
        float rotationSpeed = rotSpeed * Time.deltaTime;
        var horizontal = Input.GetAxis(_horizontalAxis);
        if (horizontal != 0)
        {
            transform.Rotate(Vector3.forward * horizontal * rotationSpeed);
        }
    }
}
