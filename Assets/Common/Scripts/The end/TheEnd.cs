using UnityEngine;
using UnityEngine.SceneManagement;

public class TheEnd : MonoBehaviour
{
    private const float TitleDuration = 8f;

    [SerializeField] private GameObject theEndTitle;

    private bool showingTitle;
    private float titleElapsed;

    private void Update()
    {
        if (!showingTitle)
            return;

        titleElapsed += Time.deltaTime;
        if (titleElapsed < TitleDuration)
            return;

        showingTitle = false;
        SceneManager.LoadScene(GameScenes.MainMenu);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (theEndTitle == null || !other.gameObject.CompareTag("Player") ||
            !other.TryGetComponent(out Player player) || !player.TryCompleteLevel())
            return;

        showingTitle = true;
        theEndTitle.SetActive(true);
    }
}
