using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI; // Panel Pause Menu
    private bool isPaused = false; // Trạng thái game có đang Pause không

    void Update()
    {
        // Khi nhấn phím ESC hoặc nút Pause, bật/tắt Menu Pause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    // Hàm Resume Game
    public void ResumeGame()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    // Hàm Pause Game
    public void PauseGame()
    {
        pauseMenuUI.SetActive(true); 
        Time.timeScale = 0f; 
        isPaused = true;
    }

    // Hàm Restart Game
    public void RestartGame()
    {
        Time.timeScale = 1f; // Đảm bảo game chạy bình thường sau khi restart
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Load lại màn chơi hiện tại
    }

    public void ExitGame()
    {
        Time.timeScale = 1f; // Tránh bị Pause khi về menu
        SceneManager.LoadScene("Menu"); // Thay "MainMenu" bằng tên Scene menu chính của bạn
    }
}
