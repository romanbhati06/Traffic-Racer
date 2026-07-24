using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] Text SpeedText;
    // [SerializeField] Text GOTotalMoney;
    [SerializeField] Text CGTotalMoney;
    [SerializeField] Text MoneyText;
    [SerializeField] Text GameComlpeteMoneyText;
    [SerializeField] Text GameOverMoneyText;
    // [SerializeField] Text GameOverTopSpeed;
    [SerializeField] Text GameComlpeteTopSpeed;
    [SerializeField] Text CurrentHealth;
    [SerializeField] GameObject GameoverPanel;
    [SerializeField] GameObject GameCompletedPanel;
    [SerializeField] GameObject Game;
    [SerializeField] GameObject PauseGameUI;
    [SerializeField] Text GameDistance;
    [SerializeField] Text GameComlpeteDistance;
    // [SerializeField] Text GameoverDistance;
    [SerializeField] Text Timer;
    
    private Transform activeCar;
    private CarMovement car;
    private Rigidbody carRb;
    private float totalDistance;
    private Vector3 lastPosition;
    private float MDistance;
    private float Top;
    private bool isPause = false;
    private bool isRetry = false;
    private bool isResume = false;
    private bool isMainMenu = false;
    private bool isGarage = false;

    [Header("TIMER MODE")]
    private float TotalTime = 60.00f;
    private float currentTime;
    private bool timerRunning = true;
    private int roundMoney = 0;
    private bool moneyAdded = false;
    private CameraSwitch cameraSwitch;

    void Start()
    {
        roundMoney = 0;    
        moneyAdded = false;
        currentTime = TotalTime;
        timerRunning = true;
        GameoverPanel.SetActive(false);
        GameCompletedPanel.SetActive(false);
        PauseGameUI.SetActive(false);
        Game.SetActive(true);
        // startGame.SetActive(true);

        totalDistance = 0f;
        Top = 0f;

        UpdateActiveCar(true); 
    }

    void Update()
    {
        UpdateActiveCar(false);
        UpdateGameplayUI();
        Gameover();
        GameoverText();
        StartGame();
        RetryGame();
        UpdateTimer();
        GameComplete();

        if (Input.GetKey(KeyCode.M))
        {
            Addmoney();
        }
    }
    void UpdateTimer()
    {
        if (!timerRunning) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0.00f && !car.isgameComplete)
        {
            currentTime = 0.00f;
            timerRunning = false;
            car.isGameover = true;
        }
        if (currentTime <= 10f) Timer.color = Color.red;

        // Timer.text = Mathf.CeilToInt(currentTime).ToString();
        Timer.text = Mathf.CeilToInt(currentTime) + "s".ToString();
        // Timer.text = $"{Mathf.CeilToInt(currentTime)} s";

    }

    //---------------------------------------------------------------------
    // AUTO DETECT ACTIVE CAR
    //---------------------------------------------------------------------
    void UpdateActiveCar(bool firstTime)
    {
        // find active car if null or inactive
        if (activeCar == null || !activeCar.gameObject.activeInHierarchy)
        {
            GameObject[] cars = GameObject.FindGameObjectsWithTag("Player");

            foreach (GameObject c in cars)
            {
                if (c.activeInHierarchy)
                {
                    activeCar = c.transform;
                    car = activeCar.GetComponent<CarMovement>();
                    carRb = activeCar.GetComponent<Rigidbody>();

                    if (firstTime)
                        lastPosition = activeCar.position;
                    break;
                }
            }
        }
    }
    //---------------------------------------------------------------------
    // UPDATE UI
    //---------------------------------------------------------------------
    void UpdateGameplayUI()
    {
        if (car == null) return;

        float speed = carRb.linearVelocity.magnitude * 3.6f;
        Top = Mathf.Max(Top, speed);

        SpeedText.text = speed.ToString("0") + " KM/H";
        CurrentHealth.text = car.CurrentHealth.ToString("0");

        CalculateDistance();

        GameDistance.text = MDistance.ToString("0.00") + " M";
        GameComlpeteDistance.text = MDistance.ToString("0.00") + " M";

        // GOTotalMoney.text = MoneySystem.Money.ToString();
        CGTotalMoney.text = MoneySystem.Money.ToString();
        MoneyText.text = roundMoney.ToString();
        GameComlpeteMoneyText.text = roundMoney.ToString();
        GameOverMoneyText.text = roundMoney.ToString();
    }

    //---------------------------------------------------------------------
    // DISTANCE CALCULATION
    //---------------------------------------------------------------------
    void CalculateDistance()
    {
        if (activeCar == null) return;

        Vector3 disp = activeCar.position - lastPosition;
        totalDistance += disp.magnitude;

        lastPosition = activeCar.position;

        MDistance = totalDistance / 1609.344f;
    }

    //---------------------------------------------------------------------
    // GAMEOVER
    //---------------------------------------------------------------------
    public void Gameover()
    {
        if (car.isGameover && !car.isgameComplete)
        {
            AddRoundMoneyToTotal();
            GameoverPanel.SetActive(true);
            Game.SetActive(false);
            Time.timeScale = 0f;
        }
    }
    public void GameComplete()
    {
        if (car.isgameComplete && !car.isGameover)
        {
            AddRoundMoneyToTotal();
            GameCompletedPanel.SetActive(true);
            Game.SetActive(false);
            Time.timeScale = 0f;
        }
    }
    public void Addmoney()
    {
        roundMoney += 10;
    }
    void AddRoundMoneyToTotal()
    {
        if (moneyAdded) return;

        if (car.isgameComplete) MoneySystem.AddMoney(roundMoney + 100);
        else MoneySystem.AddMoney(roundMoney);

        moneyAdded = true;
    }

    public void GameoverText()
    {
        // GameoverDistance.text = MDistance.ToString("0.00") + " M";
        // GameOverTopSpeed.text = Top.ToString("0") + " KM/H";
        GameComlpeteTopSpeed.text = Top.ToString("0") + " KM/H";
    }

    //---------------------------------------------------------------------
    // START / RETRY / PAUSE FUNCTIONS
    //---------------------------------------------------------------------
    public void StartGame()
    {
        if (car.isStart && !car.isRetry) Debug.Log("Sorry");
            // startGame.SetActive(false); 
    }

    public void RetryGame()
    {
        if (car.isRetry)
        {
            roundMoney = 0;
            moneyAdded = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void PauseButton()
    {
        PauseGameUI.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RetryButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ResumeButton()
    {
        Time.timeScale = 1f;
        PauseGameUI.SetActive(false);
    }
    public void MainMenuButton()
    {
        SceneManager.LoadScene("StartGame");
        if (isMainMenu)
        {
            SceneManager.LoadScene("StartGame");
            isMainMenu = false;
        }
    }
    public void QuitButton()
    {
        Application.Quit();
    }
    public void GarageButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Garage");
        if (isGarage)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Garage");
            isGarage = false;
        }
    }

    public void OnPauseDown() => isPause = true;
    public void OnPauseUp() => isPause = false;

    public void OnRetryDown() => isRetry = true;
    public void OnRetryUp() => isRetry = false;

    public void OnResumeDown() => isResume = true;
    public void OnResumeUp() => isResume = false;
    public void OnMainMenuDown() => isMainMenu = true;
    public void OnMainMenuUp() => isMainMenu = false;

    public void OnGarageDown() => isGarage = true;
    public void OnGarageUp() => isGarage = false;
}
