using UnityEngine;

public class Game : MonoBehaviour
{
    public static Game Instance; // Singleton
    public int totalCoins;
    private const string COIN_KEY = "TotalCoins"; // Key cho totalCoins
    private const string TEMP_COINS_KEY = "TempCoins"; // Key cho coin tạm

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("Game singleton initialized.");
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Khởi tạo totalCoins và xử lý tempCoins từ PlayerPrefs
        totalCoins = PlayerPrefs.GetInt(COIN_KEY, 0);
        int tempCoins = PlayerPrefs.GetInt(TEMP_COINS_KEY, 0);
        if (tempCoins > 0)
        {
            AddCoins(tempCoins);
            PlayerPrefs.SetInt(TEMP_COINS_KEY, 0); // Reset tempCoins
            PlayerPrefs.Save();
            Debug.Log("Transferred " + tempCoins + " temp coins to total. New total: " + totalCoins);
        }
    }

    void Start()
    {
        totalCoins = PlayerPrefs.GetInt(COIN_KEY, 0);
    }

    public void AddCoins(int amount)
{
    totalCoins += amount;
    PlayerPrefs.SetInt(COIN_KEY, totalCoins);
    PlayerPrefs.Save();
    Debug.Log("Added " + amount + " coins. New total: " + totalCoins);
}


    public void UseCoins(int amount)
    {
        totalCoins -= amount;
        PlayerPrefs.SetInt(COIN_KEY, totalCoins);
        PlayerPrefs.Save();
    }

    public bool HasEnoughCoins(int amount)
    {
        return totalCoins >= amount;
    }

    // Lưu coin tạm vào PlayerPrefs nếu Game.Instance không tồn tại
    public static void StoreTempCoins(int amount)
    {
        int currentTemp = PlayerPrefs.GetInt(TEMP_COINS_KEY, 0);
        PlayerPrefs.SetInt(TEMP_COINS_KEY, currentTemp + amount);
        PlayerPrefs.Save();
        Debug.Log("Stored " + amount + " coins in TempCoins. Total temp: " + (currentTemp + amount));
    }
}