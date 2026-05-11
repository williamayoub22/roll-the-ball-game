using UnityEngine;
using UnityEngine.SceneManagement;

public class gamemanger : MonoBehaviour {
    public float restartDelay = 2f;
    bool gamehasended = false;
    public GameObject completelevelui;
    public void completelevle()
    {
        completelevelui.SetActive(true);
    }
    public void EndGame()
    {
        if (gamehasended == false)
        {
            gamehasended = true;
            Debug.Log("GMAE OVER");
        }
        Invoke("Restart", restartDelay);
    }
    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
