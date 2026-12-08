using System;
using UnityEngine;
using UnityEngine.UIElements;

public class GameHUDController : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    private UIDocument _document;
    private VisualElement _loseMenuVisualTree;
    private Button _loseMenuButton;
    private VisualElement _winMenuVisualTree;
    private Button _winMenuButton;
    private Label _elapsedTimeLabel;
    private Label _lowestTimeLabel;
    private VisualElement _playerHUDVisualTree;

    private void Awake()
    {
        _document = GetComponent<UIDocument>();
        _loseMenuVisualTree = _document.rootVisualElement.Q("LoseMenuVisualTree");
        _loseMenuButton = _loseMenuVisualTree.Q("LoseMenuButton") as Button;
        _winMenuVisualTree = _document.rootVisualElement.Q("WinMenuVisualTree");
        _winMenuButton = _winMenuVisualTree.Q("WinMenuButton") as Button;
        _elapsedTimeLabel = _document.rootVisualElement.Q("ElapsedTimeLabel") as Label;
        _lowestTimeLabel = _document.rootVisualElement.Q("BestTimeLabel") as Label;
        _playerHUDVisualTree = _document.rootVisualElement.Q("PlayerHUDVisualTree");
    }

    private void OnEnable()
    {
        _loseMenuButton.RegisterCallback<ClickEvent>(OnLoseMenuButtonClick);
        _winMenuButton.RegisterCallback<ClickEvent>(OnWinMenuButtonClick);

        _gameController.OnLose.AddListener(DisplayLoseMenu);
        _gameController.OnWin.AddListener(DisplayWinMenu);
    }

    private void OnDisable()
    {
        _loseMenuButton.UnregisterCallback<ClickEvent>(OnLoseMenuButtonClick);
        _winMenuButton.UnregisterCallback<ClickEvent>(OnWinMenuButtonClick);

        _gameController.OnLose.RemoveListener(DisplayLoseMenu);
        _gameController.OnWin.RemoveListener(DisplayWinMenu);
    }

    private void OnLoseMenuButtonClick(ClickEvent evt)
    {
        _loseMenuVisualTree.style.display = DisplayStyle.None;
        _gameController.ReturnMainMenu();
    }

    private void OnWinMenuButtonClick(ClickEvent evt)
    {
        _winMenuVisualTree.style.display = DisplayStyle.None;
        _gameController.ReturnMainMenu();
    }

    private void Start()
    {
        DisableAllDisplays();
    }

    private void DisableAllDisplays()
    {
        _loseMenuVisualTree.style.display = DisplayStyle.None;
        _winMenuVisualTree.style.display = DisplayStyle.None;
        _playerHUDVisualTree.style.display = DisplayStyle.Flex;
    }

    public void DisplayLoseMenu()
    {
        _loseMenuVisualTree.style.display = DisplayStyle.Flex;
        _playerHUDVisualTree.style.display = DisplayStyle.None;
    }

    public void DisplayWinMenu()
    {
        _winMenuVisualTree.style.display = DisplayStyle.Flex;
        _playerHUDVisualTree.style.display = DisplayStyle.None;
    }

    private void Update()
    {
        UpdateElapsedTimeLabel();
        UpdateLowestTimeLabel();

    }

    private void UpdateElapsedTimeLabel()
    {
        float elapsedTime = _gameController.ElapsedTime;
        int minutes = Mathf.FloorToInt(elapsedTime / 60) % 60;
        int seconds = Mathf.FloorToInt(elapsedTime % 60);
        string textElapsedTime = string.Format("Time Elapsed: {0:0}:{1:00}", minutes, seconds);
        _elapsedTimeLabel.text = textElapsedTime;
    }


    private void UpdateLowestTimeLabel()
    {
        SaveData data = SaveSystem.LoadFromFile();
        float lowestTime = data.lowestTime;
        if (lowestTime < 0f)
        {
            _lowestTimeLabel.text = "Best Time: TBD";
            return;
        }
        int minutes = Mathf.FloorToInt(lowestTime / 60) % 60;
        int seconds = Mathf.FloorToInt(lowestTime % 60);
        string textLowestTime = string.Format(
            "Best Time: {0:0}:{1:00}", minutes, seconds);
        _lowestTimeLabel.text = textLowestTime;
    }

}
