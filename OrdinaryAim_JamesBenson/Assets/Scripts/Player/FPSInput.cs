using UnityEngine;
using System.Collections;
using UnityEngine.Timeline;

[RequireComponent(typeof(CharacterController))]
[AddComponentMenu("Control Script/FPS Input")]
public class FPSInput : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Range(1.0f, 20.0f)] private float _speed = 7.5f;
    [SerializeField] private float _jumpForce = 8.0f;
    [SerializeField] private float _gravity = -9.8f;
    
    private CharacterController _controller;
    
    //added stuff for jumping
    [SerializeField] private KeyCode _jump = KeyCode.Space;
    [SerializeField] private Vector3 verticalVelocity;
    private bool isGrounded;
    
    //added stuff for powerup
    [SerializeField] readonly float _powerUpBoost = 5.0f;
    [SerializeField] readonly float _powerUpDuration = 10.0f;

    //audio
    private AudioSource _source;
    
   
    
    private void Start()
    {
        _controller = GetComponent<CharacterController>();
        _source = GetComponent<AudioSource>();
    }

    private void Update()
    {
        // // Transform-based movement will not trigger collisions.
        // transform.Translate(
        //     Input.GetAxis("Horizontal") * _speed * Time.deltaTime,
        //     0.0f,
        //     Input.GetAxis("Vertical") * _speed * Time.deltaTime
        // );
        if (SceneController.Instance.State == Utilities.GameState.Play)
        {
            float deltaX = Input.GetAxis("Horizontal") * _speed;
            float deltaZ = Input.GetAxis("Vertical") * _speed;
        
            Vector3 movement = new(deltaX, 0.0f, deltaZ);
        
            movement = Vector3.ClampMagnitude(movement, _speed);
        
            movement = transform.TransformDirection(movement);

            //jump code helped by good old youtube
            isGrounded = _controller.isGrounded;

            if (isGrounded && verticalVelocity.y < 0)
            {
                verticalVelocity.y = -2f;
            }
            
            if (Input.GetKeyDown(_jump) && isGrounded)
            {
                verticalVelocity.y = Mathf.Sqrt(_jumpForce * -2f * _gravity);
            }
            
            verticalVelocity.y += _gravity * Time.deltaTime;

            Vector3 finalMovenemt = movement + verticalVelocity;
            _controller.Move(finalMovenemt * Time.deltaTime);   
        }
        
    }
    //Power Up Code
    public void TogglePowerUp(bool start = true)
    {
        if (start)
        {
            StartCoroutine(PowerUpTime());
            _speed += _powerUpBoost;
            _jumpForce += _powerUpBoost;
        }
        else
        {
            _speed -= _powerUpBoost;
            _jumpForce -= _powerUpBoost;
        }
    }
    
    IEnumerator PowerUpTime()
    {
        yield return new WaitForSeconds(_powerUpDuration * 0.5f);

        TogglePowerUp(false);
    }
}

