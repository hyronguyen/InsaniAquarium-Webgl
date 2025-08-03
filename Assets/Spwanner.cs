using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Spwanner : MonoBehaviour
{
 
    public float spwanrate = 100;

    
    //
    public AudioSource Warn;
    public GameObject Enemy;
   
    float timer = 0;
    // Start is called before the first frame update
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {

  
        SpwanEnemy();
       
    }

    public void SpwanEnemy()
    {
        if (timer<spwanrate)
        {
        timer+= Time.deltaTime;
        }
        else
        {  
            Warn.Play();
            Instantiate(Enemy, new Vector3(0, 0, 0), Quaternion.identity);
            timer= 0;
        }
    }
   



}
