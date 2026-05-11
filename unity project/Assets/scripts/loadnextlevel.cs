using UnityEngine;
using UnityEngine.SceneManagement;

public class loadnextlevel : MonoBehaviour {

    public void LoadNextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

}
