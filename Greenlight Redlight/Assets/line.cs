using UnityEngine;

public class line : MonoBehaviour
{
    public LayerMask TargetLayer;

    public GameObject Player;

    private bool hasLineofSight;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
        private void FixedUpdate()
    {
        RaycastHit2D ray = Physics2D.Raycast(transform.position, transform.position - transform.position);
        if(ray.collider != null)
        {
            hasLineofSight = ray.collider.CompareTag("Player");
            if(hasLineofSight)
            {
                Debug.DrawRay(transform.position, transform.position - transform.position, Color.blue);
                Player.tag = "imune";
            }
            else
            {
                Debug.DrawRay(transform.position, transform.position - transform.position, Color.black);
            }
        }
    }
}
