using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScreen : MonoBehaviour
{
    public string nextSceneName = "1_MainMenu";

    private void Update()
    {
        if (Input.anyKeyDown)
        {
            Debug.Log("Any key pressed. Loading: " + nextSceneName);
            SceneManager.LoadScene(nextSceneName);
        }
    }
}