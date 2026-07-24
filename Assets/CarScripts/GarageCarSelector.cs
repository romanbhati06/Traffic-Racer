using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GarageCarSelector : MonoBehaviour
{
    [SerializeField] private GameObject[] cars;
    [SerializeField] private GameObject Levels;
    [SerializeField] private GameObject Lanes;

    public Text priceText;
    public Text moneyText;

    public GameObject buyButton;
    public GameObject selectButton;
    public GameObject selectedButton;

    public GameObject lockedIcon;
    public GameObject unlockedIcon;
    public GameObject LavelPanel;
    public GameObject ButtonsPanel;
    public LoadScreen loadScreen;
    private const string LEVEL_KEY = "CurrentLevel";
    private const string CONTROL_KEY = "ControlType";
    private int control = 0;
    private int index = 0;

    private int[] price = { 0, 0, 0 , 0 , 0 , 0};

    void Awake()
    {
        Time.timeScale = 1f;

        buyButton.SetActive(false);
        selectButton.SetActive(false);
        selectedButton.SetActive(false);
        lockedIcon.SetActive(false);
        unlockedIcon.SetActive(false);
        LavelPanel.SetActive(false);
        ButtonsPanel.SetActive(true);
        // loadScreen.SetActive(false);
    }

    void Start()
    {
        Time.timeScale = 1f;
        index = PlayerPrefs.GetInt("SelectedCar", 0);
        control = PlayerPrefs.GetInt("ControlType", 0);
        ShowCar();
    }

    public void NextCarButton()
    {
        index++;
        if (index >= cars.Length)
            index = 0;

        ShowCar();
    }

    public void PrevCarButton()
    {
        index--;
        if (index < 0)
            index = cars.Length - 1;

        ShowCar();
    }

    void ShowCar()
    {
        for (int i = 0; i < cars.Length; i++)
            cars[i].SetActive(i == index);

        moneyText.text = PlayerPrefs.GetInt("Money", 0).ToString();

        bool unlocked = PlayerPrefs.GetInt("CarUnlocked_" + index, (index == 0 ? 1 : 0)) == 1;
        int selectedCar = PlayerPrefs.GetInt("SelectedCar", 0);

        if (unlocked)
        {
            lockedIcon.SetActive(false);
            unlockedIcon.SetActive(true);

            buyButton.SetActive(false);

            if (selectedCar == index)
            {
                selectedButton.SetActive(true);
                selectButton.SetActive(false);
                priceText.text = "SELECTED";
            }
            else
            {
                selectedButton.SetActive(false);
                selectButton.SetActive(true);
                priceText.text = "OWNED";
            }
        }
        else
        {
            lockedIcon.SetActive(true);
            unlockedIcon.SetActive(false);

            selectedButton.SetActive(false);
            selectButton.SetActive(false);
            buyButton.SetActive(true);

            priceText.text = "PRICE: " + price[index];
        }
    }

    public void BuyCar()
    {
        int money = PlayerPrefs.GetInt("Money", 0);
        int carPrice = price[index];

        if (money >= carPrice)
        {
            money -= carPrice;
            PlayerPrefs.SetInt("Money", money);

            PlayerPrefs.SetInt("CarUnlocked_" + index, 1);

            ShowCar();
        }
        else
        {
            Debug.Log("NOT ENOUGH MONEY!");
        }
    }

    public void SelectCar()
    {
        PlayerPrefs.SetInt("SelectedCar", index);
        ShowCar();
    }

    public void StartButton()
    {
        LavelPanel.SetActive(true);
        Lanes.SetActive(true);
        Levels.SetActive(false);
        ButtonsPanel.SetActive(false);
    }
    public void CloseButton()
    {
        LavelPanel.SetActive(false);
        ButtonsPanel.SetActive(true);
    }
    public void BackButton()
    {
        Levels.SetActive(false);
        Lanes.SetActive(true);
    }
    public void GarageLoadLevel(int levelNumber)
    {
        PlayerPrefs.SetInt(LEVEL_KEY, levelNumber);
        // PlayerPrefs.SetInt(CONTROL_KEY, control);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        loadScreen.LoadLevel("Level" + levelNumber.ToString("00"));
    }

    public void MainMenuButton()
    {
        SceneManager.LoadScene("StartGame");
    }
    public void garageStartButton(){

    }
    public void OneWayRoad()
    {
        PlayerPrefs.SetInt("Lanes",0);
        Lanes.SetActive(false);
        Levels.SetActive(true);
    }
    public void TwoWayRoad()
    {
        PlayerPrefs.SetInt("Lanes",1);
        Lanes.SetActive(false);
        Levels.SetActive(true);
    }

}