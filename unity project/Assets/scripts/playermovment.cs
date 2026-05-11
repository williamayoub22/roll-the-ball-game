using UnityEngine;

public class playermovment : MonoBehaviour
{

    public Rigidbody rb;
    public float sideforce = 500f;
    public float backforwordforce = 500f;
    public float backforwordforcespeedx = 0.1f;

    void FixedUpdate()
    {

        if (Input.GetKey("d"))
        {
            rb.AddForce(sideforce * Time.deltaTime, 0, 0,ForceMode.VelocityChange);
            transform.Rotate(0, -backforwordforcespeedx, 0);
        }

        if (Input.GetKey("a"))
        {
            rb.AddForce(-sideforce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
            transform.Rotate(backforwordforcespeedx, 0, 0);
        }

        if (Input.GetKey("w"))
        {
            rb.AddForce(0, 0, backforwordforce * Time.deltaTime);
            transform.Rotate(backforwordforcespeedx, 0, 0);
        }

        if (Input.GetKey("s"))
        {
            rb.AddForce(0, 0, -backforwordforce * Time.deltaTime);
            transform.Rotate(-backforwordforcespeedx, 0, 0);
        }

        if(rb.position.y < -1f)
        {
            FindObjectOfType<gamemanger>().EndGame();
        }
    }
}
      
