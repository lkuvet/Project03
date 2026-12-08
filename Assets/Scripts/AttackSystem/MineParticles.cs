using UnityEngine;

public class MineParticles : MonoBehaviour
{
    [SerializeField] ParticleSystem mineParticle = null;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            mineParticle.Play();
        }
    }
private void Spark()
    {
        mineParticle.Play();
    }
}
