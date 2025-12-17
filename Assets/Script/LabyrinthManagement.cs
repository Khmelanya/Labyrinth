using UnityEngine;

public class LabyrinthManagement : MonoBehaviour
{
    [SerializeField] private float _sensitivity = 50f;

    private string _horizontalAxis = "Horizontal";
    private string _verticalAxis = "Vertical";

    private float _xInput;
    private float _zInput;

    private Vector3 _startPosition;
    private Quaternion _startRotation;
    private void Awake()
    {
        _startPosition = transform.position;   
        _startRotation = transform.rotation;
    }
    private void Update()
    {
        ReadInput();
    }
    private void FixedUpdate()
    {
        ApplyTilt();
    }
    private void ApplyTilt()
    {
        Vector3 rotationStep = new Vector3(_zInput, 0f, -_xInput) * _sensitivity * Time.deltaTime;
        transform.Rotate(rotationStep, Space.Self);
    }
    private void ReadInput()
    {
        _xInput = Input.GetAxis(_horizontalAxis);
        _zInput = Input.GetAxis(_verticalAxis);
    }
    public void ResetLabyrinth()
    {
        transform.position = _startPosition;
        transform.rotation = _startRotation;
    }
}


