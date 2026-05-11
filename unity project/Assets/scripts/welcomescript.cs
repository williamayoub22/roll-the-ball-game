using UnityEngine;
using UnityEngine.SceneManagement;

public class welcomescript : MonoBehaviour {

	public void StartGame () {

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
		
	}
	
}
