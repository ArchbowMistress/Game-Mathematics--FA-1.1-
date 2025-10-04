using UnityEngine;

public class Player : MonoBehaviour
{
    public Rigidbody rb;

    public float force = 1000f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("help me please sir");

        rb.AddForce(0, 200, 500);


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
