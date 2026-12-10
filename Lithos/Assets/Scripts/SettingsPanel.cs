using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    [SerializeField] Button settingsButton;
    [SerializeField] GameObject settingsPanel;
    [SerializeField] GameObject closeButton;

    public void SettingsPanelOpen()
    {
        settingsPanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void SettingsPanelClose()
    {
        settingsPanel.SetActive(false);
        Time.timeScale = 1;
    }

    void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
        {
            PauseGame();
        }
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            PauseGame();
        }
    }

    void PauseGame()
    {
        if (Time.timeScale == 0)
        {
            return;
        }

        SettingsPanelOpen();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
