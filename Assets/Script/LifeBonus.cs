using UnityEngine;

public class LifeBonus : MonoBehaviour
{
    [SerializeField] private ParticleSystem _lifeEffect;
    private void OnTriggerEnter(Collider other)
    {
        Life life = other.GetComponent<Life>();

        if (life != null)
            PlayBonusEffect(); 
    }

    private void PlayBonusEffect()
    {
        gameObject.SetActive(false);
        _lifeEffect.transform.position = transform.position;
        _lifeEffect.Play();
        
        Debug.Log("Поздравляю с победой!!! Хочешь пройти еще раз, нажми F");
    }
}
