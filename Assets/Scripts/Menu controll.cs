using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [Header("Setting UI trong Scene Menu")]
    public GameObject settingCanvasOrPanel;

    private void Start()
    {
        if (settingCanvasOrPanel != null)
        {
            settingCanvasOrPanel.SetActive(false);
        }
    }

    // Nút Play: chuyển sang màn chơi LV1
    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LV1");
    }

    // Nút Setting: bật bảng / Canvas Setting trong Scene Menu
    public void OpenSetting()
    {
        if (settingCanvasOrPanel != null)
        {
            settingCanvasOrPanel.SetActive(true);
        }
    }

    // Nút đóng (X / Close) trong bảng Setting
    public void CloseSetting()
    {
        if (settingCanvasOrPanel != null)
        {
            settingCanvasOrPanel.SetActive(false);
        }
    }

    // Nút Home (nếu dùng ở màn chơi hoặc reset về Menu)
    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}