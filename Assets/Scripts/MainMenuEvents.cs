using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuEvents : MonoBehaviour
{
    private UIDocument _document;
    private Button _playButton;
    private Button _quitButton;
    private Button _resetButton;
    private Label _bestTimeLabel;

    private void Awake()
    {
        _document = GetComponent<UIDocument>();
        _playButton = _document.rootVisualElement.Q("PlayButton") as Button;
        _playButton.RegisterCallback<ClickEvent>(OnPlayButtonClicked);
        _quitButton = _document.rootVisualElement.Q("QuitButton") as Button;
        _quitButton.RegisterCallback<ClickEvent>(OnQuitButtonClicked);
        _resetButton = _document.rootVisualElement.Q("ResetButton") as Button;
        _resetButton.RegisterCallback<ClickEvent>(OnResetButtonClicked);
        _bestTimeLabel = _document.rootVisualElement.Q("BestTimeLabel") as Label;
    }

    private void OnPlayButtonClicked(ClickEvent evt)
    {
        SceneManager.LoadScene("Project3B-2");
    }

    private void OnQuitButtonClicked(ClickEvent evt)
    {
        UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }

    private void OnResetButtonClicked(ClickEvent evt)
    {
        SaveManager.Instance.ResetSave();
    }

    private void OnDisable()
    {
        _playButton.UnregisterCallback<ClickEvent>(OnPlayButtonClicked);
        _quitButton.UnregisterCallback<ClickEvent>(OnQuitButtonClicked);
        _resetButton.UnregisterCallback<ClickEvent>(OnResetButtonClicked);
    }

    private void UpdateBestTimeLabel()
    {
        SaveData data = SaveSystem.LoadFromFile();
        if (data.lowestTime < 0f)
        {
            _bestTimeLabel.text = "BEST TIME: FIND OUT!";
            return;
        }
        float lowestTime = data.lowestTime;
        int minutes = Mathf.FloorToInt(lowestTime / 60);
        int seconds = Mathf.FloorToInt(lowestTime % 60);
        string textBestTime = string.Format(
            "Best Time: {0:0}:{1:00}", minutes, seconds);
        _bestTimeLabel.text = textBestTime;
    }

    private void Update()
    { 
       UpdateBestTimeLabel(); 
    }
}
