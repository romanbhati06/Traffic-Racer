using UnityEngine;

public static class MoneySystem
{
    private const int MAX_MONEY = 999999; // change if you want

    public static int Money
    {
        get => PlayerPrefs.GetInt("Money", 0);
        private set
        {
            int clamped = Mathf.Clamp(value, 0, MAX_MONEY);
            PlayerPrefs.SetInt("Money", clamped);
        }
    }

    public static void AddMoney(int amount)
    {
        Money = Money + Mathf.Abs(amount);
    }

    public static void SubtractMoney(int amount)
    {
        Money = Money - Mathf.Abs(amount);
    }

    public static void ResetMoney()
    {
        Money = 0;
    }
}
