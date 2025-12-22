using UnityEngine;

public class Life : MonoBehaviour
{
    [SerializeField] private BallController _ballMovement;

    [SerializeField] private int _startLife = 10;

    private int _currentLife;
    public void TakeDamage(int damage)
    {
        _currentLife -= damage;

        DeathCondition();
    }
    private void DeathCondition()
    {
        if (_currentLife <= 0)
        {
            _currentLife = 0;
            _ballMovement.Die();
        }
    }
    public void ResetLife()
    {
        _currentLife = _startLife;
    }
}
