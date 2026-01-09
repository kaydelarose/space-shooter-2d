using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private GameObject _howToPlayPanel;

    public void LoadGame()
    {
        SceneManager.LoadScene(1);
    }

    public void ShowHowToPlay()
    {
        _mainMenuPanel.SetActive(false);
        _howToPlayPanel.SetActive(true);
    }

    public void HideHowToPlay()
    {
        _howToPlayPanel.SetActive(false);
        _mainMenuPanel.SetActive(true);
    }
}

