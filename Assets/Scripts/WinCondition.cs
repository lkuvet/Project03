using UnityEngine;

public class WinCondition : MonoBehaviour
{
    [SerializeField] private GameController _gameController;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _gameController.EnterWinState();

        }
    }
}

