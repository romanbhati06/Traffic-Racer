using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGameScript : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject OptionPanel;
    [SerializeField] private GameObject NewGamePanel;

    [Header("Loading")]
    [SerializeField] private LoadScreen loadScreen; 

    private bool isStartGame;
    private bool isNewGame;
    private bool isGarage;
    private bool isQuit;
    private bool isOption;

    void Start()
    {
        Time.timeScale = 1f;
        OptionPanel.SetActive(false);
        NewGamePanel.SetActive(false);
    }

    // ================= START / CONTINUE =================
    public void ContinueButton()
    {
        if (isStartGame) {
            Time.timeScale = 1f;
            loadScreen.LoadLevel("Garage");
            isStartGame = false;;
        }
        Time.timeScale = 1f;
        loadScreen.LoadLevel("Garage");
        isStartGame = false;
    }

    // ================= NEW GAME =================
    public void ConfirmNewGameButton()
    {
        NewGamePanel.SetActive(true);
    }

    public void CancleButton()
    {
        NewGamePanel.SetActive(false);
    }

    public void NewGameButton()
    {

        if (isNewGame) {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();

            Time.timeScale = 1f;
            loadScreen.LoadLevel("Garage");
            isNewGame = false;
        }

        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        loadScreen.LoadLevel("Garage");
        isNewGame = false;
    }

    // ================= OPTIONS =================
    public void Option()
    {
        OptionPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void CloseOption()
    {
        OptionPanel.SetActive(false);
        Time.timeScale = 1f;
        isOption = false;
    }

    // ================= GARAGE (NO LOADING) =================
    public void GarageButton()
    {
        if (isGarage)
        {
            Time.timeScale = 1f;
            loadScreen.LoadLevel("Garage");
            isGarage = false;   
        }

        Time.timeScale = 1f;
        loadScreen.LoadLevel("Garage");
        isGarage = false;
    }

    // ================= QUIT =================
    public void QuitButton()
    {
        if (isQuit){
            Application.Quit();
            isQuit = false;
        }

        Application.Quit();
        isQuit = false;
    }

    // ================= POINTER EVENTS =================
    public void OnStartGameDown() => isStartGame = true;
    public void OnStartGameUp() => isStartGame = false;

    public void OnNewGameDown() => isNewGame = true;
    public void OnNewGameUp() => isNewGame = false;

    public void OnGarageDown() => isGarage = true;
    public void OnGarageUp() => isGarage = false;

    public void OnQuitDown() => isQuit = true;
    public void OnQuitUp() => isQuit = false;

    public void OnOptionDown() => isOption = true;
    public void OnOptionUp() => isOption = false;
}
