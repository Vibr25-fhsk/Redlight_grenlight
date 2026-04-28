using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using JetBrains.Annotations;
using Mono.Cecil.Cil;

public class Dockscript : MonoBehaviour
{
    public float speed = 5.0f;
    public Transform Guide;
    public stopljus Stopljus;
    public bool turn = true;
    public bool startTurn;
    public float degpersek;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Rotate());
        Stopljus = GameObject.Find("Stoplight").GetComponent<stopljus>();
        Guide = GameObject.Find("guide").GetComponent<Transform>();
        StartCoroutine(Rotatebysek());
        
    }

    // Update is called once per frame
    void Update()
    {
        var rot = speed * Time.deltaTime;
        //transform.LookAt(new Vector3(transform.position.x, transform.position.y, Guide.position.z));
        //transform.LookAt(Guide.transform , Vector3.up);

        //Vector3 targetDirection = Guide.position - transform.position;


        //transform.localRotation = Quaternion.Euler(new Vector3(0,0,transform.localRotation.eulerAngles.z + degpersek * Time.deltaTime));
        //transform.localRotation = Quaternion.RotateTowards(transform.localRotation, Guide.rotation , rot);
        transform.up=Guide.transform.position -transform.position;

        /*Vector3 newDirection = Vector3.RotateTowards(transform.forward, targetDirection, rot, 0.0f);
        transform.rotation = Quaternion.LookRotation(newDirection);
        Debug.DrawRay(transform.position, newDirection, Color.red);
        */


    }
   /* private void FixedUpdate wait()
    {
        
    }
*/
    public IEnumerator Rotatebysek()
    {
        while(true)
        {
            degpersek = 5.0f;
            yield return null;
        }
        
    }

    public IEnumerator Rotate()
    {
        
        while(true)
        {
            //var rot = speed * Time.deltaTime;

            //Vector3 targetDirection = target.position - transform.position;
            WaitForSeconds wait = new WaitForSeconds(5f);
            
            yield return wait;
            if(turn == true) 
            {
                //transform.localRotation = Quaternion.Euler(new Vector3(0,0,transform.localRotation.eulerAngles.z + degpersek * Time.deltaTime));
                //transform.rotation = Quaternion.RotateTowards(transform.rotation, Guide.rotation , rot);

                //Vector3 newDirection = Vector3.RotateTowards(transform.forward, targetDirection, rot, 0.0f);
                //transform.rotation = Quaternion.LookRotation(newDirection);

                //transform.LookAt(new Vector3(transform.position.x, transform.position.y, Guide.position.z));
                turn=false;
            }
            else if (turn == false)
            {
                
                /*Vector3 newDirection = Vector3.RotateTowards(transform.forward, targetDirection, rot, -0.0f);
                transform.rotation = Quaternion.LookRotation(newDirection)
                //transform.rotation = Quaternion.Euler(0,0,0);*/
                turn = true;
                
            }
            yield return null;
            
            
        }
    }
    
    

}
