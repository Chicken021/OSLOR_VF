using UnityEngine;

public class GameManager : MonoBehaviour {

    [Header("GamePanels")]
    [SerializeField] GameObject _mainPanel;
    [SerializeField] GameObject _creditsPanel;

    void Start()
    {
        Time.timeScale = 0;
        MainMenu();
    }

    public void Play(){
        _mainPanel.SetActive(false);
        _creditsPanel.SetActive(false);
        Time.timeScale = 1;
    }

    public void Credits()
    {
        _mainPanel.SetActive(false);
        _creditsPanel.SetActive(true);
    }

    public void MainMenu()
    {
        _mainPanel.SetActive(true);
        _creditsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }

}
