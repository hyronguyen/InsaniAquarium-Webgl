using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class snail : MonoBehaviour
{
    Mouse_Controller controller;
    public float speed = 0.1f;
    Transform PointA;
    Transform PointB;
    private Vector3 origin;
    private bool backToOrigin;
    private bool GoForIt = true;
    public float BeginTime = 0;
    public int NumberOfCounts = 1000;
    private float Counter = 0;
    Rigidbody2D rb_snail;
    // Start is called before the first frame update
    void Start()
    {
        controller=GameObject.FindGameObjectWithTag("GameController").GetComponent<Mouse_Controller>(); 
        PointA = GameObject.FindGameObjectWithTag("a").GetComponent<Transform>();
        PointB = GameObject.FindGameObjectWithTag("b").GetComponent<Transform>();   

        transform.position = PointA.transform.position;
        origin = transform.position;
        rb_snail= GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        SMove();
     
    }

    public void SMove()
    {
        if (GoForIt == true && Counter < NumberOfCounts)
        {
 
            transform.position = Vector3.MoveTowards(transform.position, backToOrigin ? origin : PointB.transform.position, speed * Time.deltaTime);

            if (transform.position == PointB.transform.position || transform.position == origin)
            {
                backToOrigin = !backToOrigin;
          
                Counter += 0.5f;
            }
        }
        if (backToOrigin)
        {
            // Hướng về bên phải
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            // Hướng về bên trái
            transform.localScale = new Vector3(1, 1, 1);
        }

        if (Counter >= NumberOfCounts)
        {
            GoForIt = false;
        }
    }

  
  


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "gold")
        {
            controller.addCoin(50);
            Destroy(collision.gameObject);
           
        }
        else if (collision.gameObject.tag == "silver")
        {
            controller.addCoin(20);
            Destroy(collision.gameObject);
        }

       
    }


}
