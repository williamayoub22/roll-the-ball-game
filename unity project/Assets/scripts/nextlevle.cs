using UnityEngine;

public class nextlevle : MonoBehaviour {
    public gamemanger gamemanger;

    private void OnTriggerEnter()
    {
        gamemanger.completelevle();
    }
}
