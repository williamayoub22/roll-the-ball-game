using UnityEngine;

public class hit : MonoBehaviour {

    public playermovment movement;

    void OnCollisionEnter(Collision hitsome)
    {
        if(hitsome.collider.tag =="ob")
        {
            Debug.Log("you hit something");
            movement.enabled =false;
            FindObjectOfType<gamemanger>().EndGame();
        }
        
    }

}
