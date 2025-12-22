
using UnityEngine;

public class LabyrinthManagement : MonoBehaviour
{

    [SerializeField] private float _sensitivity = 50f;

    private const string HorizontalAxis = "Horizontal";
    private const string VerticalAxis = "Vertical";

    private float _xInput;
    private float _zInput;

    private Rigidbody _rigidbody;

    private Quaternion _startRotation;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _startRotation = _rigidbody.rotation;
    }

    private void Update()
    {
        ReadInput();
    }

    private void FixedUpdate()
    {
        ApplyTilt();
    }

    private void ReadInput()
    {
        _xInput = Input.GetAxis(HorizontalAxis);
        _zInput = Input.GetAxis(VerticalAxis);
    }

    private void ApplyTilt()
    {
        Vector3 rotation = new Vector3(_zInput, 0f, -_xInput) * _sensitivity * Time.fixedDeltaTime;
        Quaternion deltaRotation = Quaternion.Euler(rotation);
        _rigidbody.MoveRotation(_rigidbody.rotation * deltaRotation);
    }

    public void ResetLabyrinth()
    {
        _rigidbody.angularVelocity = Vector3.zero;
        _rigidbody.rotation = _startRotation;
    }
}