using UnityEngine;

public class Rotator : MonoBehaviour
{
    private int _firstSide = 1;
    private int _secondSide = -1;

    [SerializeField] private float _rotateSpeed = 50f;

    private int _currentSide;
    private void Awake()
    {
        transform.Rotate(Vector3.up * _rotateSpeed * _currentSide * Time.deltaTime);
        _currentSide = DetermineRotatorSide();
    }
    private int DetermineRotatorSide()
    {
        int chance = Random.Range(0, 2);
        return chance == 0 ? _firstSide : _secondSide;
    }
    private void Update()
    {
        transform.Rotate(Vector3.up * _rotateSpeed * _currentSide * Time.deltaTime);
    }
}
