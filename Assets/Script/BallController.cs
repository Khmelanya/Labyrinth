using UnityEngine;

public class BallController : MonoBehaviour
{
    [SerializeField] private ParticleSystem _deathEffect;

    private Rigidbody _rigidbody;
    private Vector3 _startPosition;
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _startPosition = transform.position;
    }
    public void Die()
    {
        if (_deathEffect != null)
            PlayDeathEffect();
    }
    public void ResetBall()
    {
        transform.position = _startPosition;
        gameObject.SetActive(true);
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;   
    }
    private void PlayDeathEffect()
    {
        _deathEffect.transform.position = transform.position;
        _deathEffect.Play();
        gameObject.SetActive(false);

        Debug.Log("Ты проиграл!!! Попробовать еще раз нажми F");
    }
}