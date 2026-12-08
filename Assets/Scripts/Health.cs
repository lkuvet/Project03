using JetBrains.Annotations;
using System;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] public int _currentHealth = 100;
    [SerializeField] private ParticleSystem _deathParticles = null;
    [SerializeField] private int _healthMax = 100;
    [SerializeField] AudioClip _damagedSound = null;
    [SerializeField] AudioClip _killSound = null;
    public UnityEvent OnKilled;
    public event Action<float> OnPlayerDamaged = delegate { };

    public void TakeDamage(int amount)
    {
        _currentHealth -= amount;
        AudioSource audioSource = AudioHelper.PlayClip2D(_damagedSound, 1);
        audioSource.pitch = UnityEngine.Random.Range(.5f, 1);
        if (TryGetComponent<PlayerCharacter>(out var player))
        {
            OnPlayerDamaged?.Invoke(amount);
        }


        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            Kill();
        }
    }

    public void Kill()
    {
        OnKilled?.Invoke();

        Destroy(gameObject);

        AudioSource audioSource = AudioHelper.PlayClip2D(_killSound, 1);
        audioSource.pitch = UnityEngine.Random.Range(.5f, 1);

        if (_deathParticles != null)
        {
            Instantiate(_deathParticles, transform.position, transform.rotation);
        }
    }
}
