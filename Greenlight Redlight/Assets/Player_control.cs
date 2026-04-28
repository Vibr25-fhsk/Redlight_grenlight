using UnityEngine;

public class Player_control : MonoBehaviour
{
    Rigidbody2D rb;
    public int thrust;

    public SpriteRenderer PSpritR;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        PSpritR = GetComponent<SpriteRenderer>();
        PSpritR.color = Color.green;
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.W))
        {
            rb.AddForce(new Vector2(0,1)* thrust);
        }
        //
        if(Input.GetKeyDown(KeyCode.S))
        {
            rb.AddForce(new Vector2(0,-1)* thrust);
        }
        //
        if(Input.GetKeyDown(KeyCode.D))
        {
            rb.AddForce(new Vector2(1,0)* thrust);
        }
        //
        if(Input.GetKeyDown(KeyCode.A))
        {
            rb.AddForce(new Vector2(-1,0)* thrust);
        }
        if(tag=="dead")
        {
            PSpritR.color = Color.red;
            rb.linearVelocity.magnitude.Equals(0);
        }
    }
    

}
