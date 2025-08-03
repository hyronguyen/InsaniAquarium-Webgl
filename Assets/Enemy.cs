using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    Mouse_Controller controller;
    public AudioSource hit_sound;
    [SerializeField]
    int enemy_life;
    private GameObject[] fishes;
    Color red = new Color(255f, 0.0f, 0.0f);
    Color white = new Color(255f, 255f, 255f);
    // Start is called before the first frame update
    void Start()
    {
        controller= GameObject.FindGameObjectWithTag("GameController").GetComponent<Mouse_Controller>();    
    }

    // Update is called once per frame
    void Update()
    {
        Isdead();
        EnemyMove();
     
    }
    void EnemyMove()
    {
        fishes = GameObject.FindGameObjectsWithTag("fish");
        GameObject nearestfood = FindNearestBanana();

        if (nearestfood != null)
        {
            Vector3 targetPosition = nearestfood.transform.position;
            Vector3 moveDirection = (targetPosition - transform.position).normalized;
            turnAround(moveDirection.x);
            transform.position += moveDirection * 0.5f * Time.deltaTime;
        }
    }
    void turnAround(float x)
    {
        if (x < 0)
        {
            Turnleft();
        }
        else
        {
            Turnright();
        }
    }

    void Turnleft()
    {

        transform.localScale = new Vector3(1, 1, 1);
    }
    void Turnright()
    {
        transform.localScale = new Vector3(-1, 1, 1);

    }
    //find nearest
    GameObject FindNearestBanana()
    {
        GameObject nearestBanana = null;
        float nearestDistance = float.MaxValue;

        foreach (GameObject banana in fishes)
        {
            float distance = Vector3.Distance(transform.position, banana.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestBanana = banana;
            }
        }

        return nearestBanana;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == ("fish")){
            Destroy(collision.gameObject);
        }
    }

    private void OnMouseDown()
    {
        if (Input.GetMouseButtonDown(0))
        {
            hit_sound.Play();   
           StartCoroutine(Hiteffetc());
            enemy_life -= 1;
        }
    }

    void Isdead()
    {
        if(enemy_life== 0) 
        {
        controller.addCoin(30);
        Destroy(gameObject);    
        }
    }

    private IEnumerator Hiteffetc()
    {
        GetComponent<SpriteRenderer>().color = red; 

        yield return new WaitForSeconds(0.1f);

        GetComponent<SpriteRenderer>().color = white;
    }
}
