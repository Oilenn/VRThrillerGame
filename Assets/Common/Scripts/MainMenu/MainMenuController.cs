using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject settings;
    [SerializeField] private GameObject volume;
    [SerializeField] private GameObject creators;
    [SerializeField] private TMP_Text volumeValue;
    //[SerializeField] private List<GameObject> stages = new List<GameObject>();
    //private int currentStage = 0;

    //public void StepOff()
    //{
    //    stages[currentStage].SetActive(false);
    //    currentStage--;
    //    stages[currentStage].SetActive(true);
    //}

    public void LoadGame()
    {
        SceneManager.LoadScene(GameScenes.Load);
    }
    public void OpenMenu()
    {
        mainMenu.SetActive(true);
        settings.SetActive(false);
        volume.SetActive(false);
        creators.SetActive(false);
    }
    public void OpenSettings()
    {
        settings.SetActive(true);
        mainMenu.SetActive(false);
    }

    public void OpenVolume()
    {
        UpdateVolumeValue();
        volume.SetActive(true);
        mainMenu.SetActive(false);
        settings.SetActive(false);
    }

    public void OpenCreators()
    {
        creators.SetActive(true);
        settings.SetActive(false);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void ChangeVolume(int percentagePoints)
    {
        AudioListener.volume = Mathf.Clamp01(AudioListener.volume + percentagePoints / 100f);
        UpdateVolumeValue();
    }

    private void UpdateVolumeValue()
    {
        if (volumeValue != null)
            volumeValue.text = $"{Mathf.RoundToInt(AudioListener.volume * 100f)}%";
    }
}
