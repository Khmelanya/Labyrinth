using UnityEngine;

public class ObstacleBomb : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        BallController ballController = other.GetComponent<BallController>();

        if (ballController != null)
        {
            ballController.Die();
            Deactivate();
        }   
    }
    private void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
