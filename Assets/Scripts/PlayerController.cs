using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float torqueAmount = 10f;
    [SerializeField] private float jumpForce = 5f;

    private float _rotationInput;
    
    private Rigidbody2D _rigidbody2D;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (_rotationInput != 0)
        {
            _rigidbody2D.AddTorque(_rotationInput * torqueAmount);
        }

    }

    private void OnRotate(InputValue value)
    {
        _rotationInput = value.Get<float>();
    }

    private void OnJump(InputValue value)
    {
        Debug.Log("Jump pressed");

        //atm  works even if not grounded
        _rigidbody2D.AddForce(jumpForce * Vector2.up, ForceMode2D.Impulse);
        
    }
}
