using UnityEngine;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;
    [SerializeField] float thrustForce = 200f;
    [SerializeField] float rotationForce = 200f;
    [SerializeField] AudioClip mainEngine;
    [SerializeField] ParticleSystem mainThrust;
    [SerializeField] ParticleSystem rightThrust;
    [SerializeField] ParticleSystem leftThrust;

    Rigidbody rb;
    AudioSource audioSource;
    private void Start() {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }
    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
    }

    void FixedUpdate()
    {
        ProcessThrust();    
        ProcessRotation();
    }

    void ProcessThrust(){
        if (thrust.IsPressed())
        {
            rb.AddRelativeForce(Vector3.up * thrustForce * Time.fixedDeltaTime);
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(mainEngine);
            }
            if (!mainThrust.isPlaying)
            {
                mainThrust.Play();
            }
        }
        else
        {
            mainThrust.Stop();
            audioSource.Stop();
        }
    }
    void ProcessRotation(){
        float rotationInput = rotation.ReadValue<float>();
        rb.freezeRotation = true; //freeze the physics system and you take control
        if (rotationInput < 0)
        {
            transform.Rotate(0, 0, 1 * rotationForce * Time.fixedDeltaTime);
            if (!leftThrust.isPlaying)
            {
                rightThrust.Stop();
                leftThrust.Play();
            }
        }
        else if (rotationInput > 0)
        {
            transform.Rotate(0, 0, -1 * rotationForce * Time.fixedDeltaTime);
            if (!rightThrust.isPlaying)
            {
                leftThrust.Stop();
                rightThrust.Play();
            }
        }
        else
        {
            leftThrust.Stop();
            rightThrust.Stop();
        }
        rb.freezeRotation = false;
    }
}
