using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class ext : MonoBehaviour
{
    public GameObject Player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        DontDestroyOnLoad(this.gameObject);
        
    }
    public void Awake()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        //if(Player.tag=="dead")

    }
}


