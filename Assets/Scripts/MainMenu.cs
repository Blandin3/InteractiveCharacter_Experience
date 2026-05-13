using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public Animator transition;

    public void Options()
    {
        PlayerPrefs.SetString("Previous", SceneManager.GetActiveScene().name);
        StartCoroutine(LoadScene("Options"));
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Exited");
    }

    public void LoadGame()
    {
        StartCoroutine(LoadScene("GameScene"));
    }

    IEnumerator LoadScene(string scene)
    {
        transition.SetTrigger("Start");
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(scene);

    }

    public void LoadMainMenu()
    {
        StartCoroutine(LoadScene("MainMenu"));
    }


}
