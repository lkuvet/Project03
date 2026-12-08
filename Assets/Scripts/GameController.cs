using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [Header("Game Data")]
    [SerializeField] private float _tapLimitDuration = 30f;
    [SerializeField] public Unit _playerUnitPrefab;
    [SerializeField] public Transform _playerUnitSpawnLocation;
    [SerializeField] public UnitSpawner _unitSpawner;
    [SerializeField] private InputBroadcaster _input;
    [SerializeField] private float _timeToWin = 30;
    [SerializeField] private LevelSave _levelSave;
    [SerializeField] AudioClip _gamePlayMusic;
    public bool HasWon { get; private set; }
    public float ElapsedTime { get; private set; }
    public float TapLimitDuration => _tapLimitDuration;
    public UnityEvent OnWin;
    public UnityEvent OnLose;

    public Unit PlayerUnitPrefab => _playerUnitPrefab;
    public Transform PlayerUnitSpawnLocation => _playerUnitSpawnLocation;
    public UnitSpawner UnitSpawner => _unitSpawner;
    public InputBroadcaster Input => _input;

    public void EnterLoseState()
    {
        OnLose?.Invoke();
    }

    private void Start()
    {
        ElapsedTime = 0;
        HasWon = false;
        AudioSource audioSource = AudioHelper.PlayClip2D(_gamePlayMusic, 0.3f, true);
    }

    private void Update()
    {
        ElapsedTime += Time.deltaTime;
        if (ElapsedTime >= _timeToWin && HasWon == false)
        {
            EnterWinState();
        }

        if (ElapsedTime  > _timeToWin)
        {
            EnterLoseState();
        }
    }

    public void EnterWinState()
    {
        HasWon = true;
        OnWin?.Invoke();
        _levelSave.SaveLowestTime(ElapsedTime);
    }

    public void ReturnMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
