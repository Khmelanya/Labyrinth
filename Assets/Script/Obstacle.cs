using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [SerializeField] private int _damage;

    private void OnCollisionEnter(Collision collision)
    {
        Life life = collision.collider.GetComponent<Life>();
        if (life != null)

        life.TakeDamage(_damage);
    }
}
