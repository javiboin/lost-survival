using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _sprintMultiplier = 2f;
    [SerializeField] private float _jumpForce = 5f;
    [SerializeField] private float _lookSensitivity = 4f;
    private Vector2 movement;
    private Rigidbody _rigidbody;
    private float _pitch;
    [SerializeField] private Transform _cameraTransform;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnMove(InputValue inputValue)
    {
        movement = inputValue.Get<Vector2>();
    }

    private void Update()
    {
        Vector3 move = new Vector3(movement.x, 0, movement.y) * _speed * Time.deltaTime;
        transform.Translate(move, Space.Self); 
    }

    private void OnJump(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            Debug.Log("Jump");
            _rigidbody.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
        }
    }

    private void OnLook(InputValue inputValue)
    {
        Vector2 lookInput = inputValue.Get<Vector2>();

        float mouseX = lookInput.x * _lookSensitivity * Time.deltaTime;
        float mouseY = lookInput.y * _lookSensitivity * Time.deltaTime;

        transform.Rotate(Vector3.up * mouseX);

         // Rotación vertical de la cámara
        _pitch -= mouseY;
        _pitch = Mathf.Clamp(_pitch, -80f, 80f);

        _cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);

    }

    private void OnSprint(InputValue inputValue)
    {
        // Aumntar velocidad de movimiento
        if (inputValue.isPressed)
        {
            _speed *= _sprintMultiplier; // Aumentar la velocidad
        }
        else
        {
            _speed /= _sprintMultiplier; // Restaurar la velocidad original
        }
    }
}


