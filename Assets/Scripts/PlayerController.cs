using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float torqueAmount = 10f;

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
}
