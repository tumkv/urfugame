using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject campaignPanel;

    private void Start()
    {
        Time.timeScale = 1f;

        mainMenuPanel.SetActive(true);
        campaignPanel.SetActive(false);
    }

    public void OpenCampaign()
    {
        mainMenuPanel.SetActive(false);
        campaignPanel.SetActive(true);
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        campaignPanel.SetActive(false);
    }

    public void LoadLevel(int levelNumber)
    {
        string sceneName = "LVL" + levelNumber;

        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError("—цена " + sceneName + " не найдена в Build Profiles.");
        }
    }
}