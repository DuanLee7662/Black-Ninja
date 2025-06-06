using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Main_Menu : MonoBehaviour
{
    public Text coinText; // UI hiển thị số coin trong menu
    public int totalCoins;

    void Start()
    {
        if (Game.Instance != null)
    {
        totalCoins = Game.Instance.totalCoins;
    }
    else
    {
        totalCoins = PlayerPrefs.GetInt("TotalCoins", 0) + PlayerPrefs.GetInt("TempCoins", 0);
        PlayerPrefs.SetInt("TotalCoins", totalCoins);
        PlayerPrefs.SetInt("TempCoins", 0);
        PlayerPrefs.Save();
    }
    coinText.text = totalCoins.ToString();
    }

    public void LoadGame()
    {
        SceneManager.LoadScene("Main_Level");
    }

    public void UnlimitedGame()
    {
        SceneManager.LoadScene("UMap");
    }

    public void LoadShop()
    {
        SceneManager.LoadScene("Shop");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}