using UnityEngine;
using UnityEngine.SceneManagement;

public class S_SceneManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void OnEnable()
    {
        S_UIManager.SceneChange += RestartGamble;
    }

    private void OnDisable()
    {
        S_UIManager.SceneChange -= RestartGamble;

    }

   private void RestartGamble()
    {
        SceneManager.LoadScene("Slot");
      
    }
}
