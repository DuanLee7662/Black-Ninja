using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public void LoadMainMenu()
    {
        SceneManager.LoadScene("Menu");
    }
    public void LoadUMapAgain()
    {
        SceneManager.LoadScene("UMap");
    }
    public void LoadNormalMapAgain()
    {
        SceneManager.LoadScene("Main_Level");
    }
}
