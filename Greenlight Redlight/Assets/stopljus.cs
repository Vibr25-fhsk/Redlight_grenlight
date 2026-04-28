using UnityEngine;

public class stopljus : MonoBehaviour
{
    public GameObject Redlight;
    public GameObject Greenlight;
    public GameObject Stoplight;

    public Dockscript dockscript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dockscript = GameObject.Find("npc").GetComponent<Dockscript>();
        Stoplight.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if(dockscript.turn == true)
        {
            Redlight.SetActive(false);
            Greenlight.SetActive(true);
        }
        else
        {
            Greenlight.SetActive(false);
            Redlight.SetActive(true);
        }
        
    }
}
