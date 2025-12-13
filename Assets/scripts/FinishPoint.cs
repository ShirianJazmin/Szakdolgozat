using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishPoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            UnlockNewLevel();
            LoadNextLevel();
        }
    }

    void UnlockNewLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;

        int unlocked = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if (currentIndex >= unlocked)
        {
            PlayerPrefs.SetInt("UnlockedLevel", unlocked + 1);
            PlayerPrefs.Save();
        }
    }

    void LoadNextLevel()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            Debug.Log("No more levels!");
    }
}
