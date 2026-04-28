using System.IO;
using UnityEngine;

public class followpath : MonoBehaviour
{
    public Transform[] checkpoints;
    int index = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        
       
        if(transform.position == checkpoints[index].position)
        {
            transform.position = Vector3.MoveTowards(transform.position, checkpoints[index].position, 5 * Time.deltaTime);
            
        }
        else
        {
            if(index <checkpoints.Length -1)
            {
                index = index + 1;
            }
        }
        
    }
}
