using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fish_Controller : MonoBehaviour
{
    public AudioSource eatingsound;
    float coinTimer = 0;
   
    public float Coinrate = 15;
    //spawncoin
    public GameObject BigFish;
    public GameObject silver;
    //life system
    bool isDead = false;
  
   public float deadflag = 10;
    float timer_dead= 0;
    //amimation
    Animator fishanimator;
    // he thong tim thuc an
    private GameObject foodgannhat;
    private GameObject[] foods;
    //thanh doi
    bool Hungry_stat = false;

    public float hungry_time = 10;
    float timer = 0;
    //di chuyen
    Vector3 ToPos;
    [SerializeField]
    float fish_speed;

    float x = 2.6f;
    float y = 1.5f;
    float arrivalDistance = 0.1f;

    void Start()
    {
      
        fishanimator = GetComponent<Animator>();
        ChosePos();
        StartCoroutine(EvoleAfter());

    }
    void Update()
    {
        
        DeadSystem();
        Hungry();
        FishMove();
        Coinner();
    }
    // di chuyen
     void ChosePos()
    {
        float ranx = Random.RandomRange(x,-x);
        float rany = Random.RandomRange(y, -y);
        ToPos = new Vector3(ranx, rany, 0); 
    }
    void FishMove()
    {
       if ( Hungry_stat==true) 
        {
            foods = GameObject.FindGameObjectsWithTag("food");
            GameObject nearestfood = FindNearestBanana();
            foodgannhat = nearestfood;
            if (nearestfood!=null)
            {
                Vector3 targetPosition = nearestfood.transform.position;
                Vector3 moveDirection = (targetPosition - transform.position).normalized;
                turnAround(moveDirection.x);
                transform.position += moveDirection * 1 * Time.deltaTime;
            }

            else if (Vector3.Distance(transform.position, ToPos) > arrivalDistance)
            {
                Vector3 direction = (ToPos - transform.position).normalized;

                turnAround(direction.x);
                transform.position += direction * fish_speed * Time.deltaTime;
            }
            else
            {
                ChosePos();
            }

        }
        else
        {
            if (Vector3.Distance(transform.position, ToPos) > arrivalDistance)
            {
                Vector3 direction = (ToPos - transform.position).normalized;

                turnAround(direction.x);
                transform.position += direction * fish_speed * Time.deltaTime;
            }
            else
            {
                ChosePos();
            }
        }


    }
    void DeadSystem()
    {
        if (Hungry_stat == true && !isDead)
        {
            if (timer_dead < deadflag)
            {
                timer_dead += Time.deltaTime;
            }
            else
            {
                isDead = true;
                StartCoroutine(PerformDeathAnimationAndDestroy());
            }
        }

    }
    private IEnumerator PerformDeathAnimationAndDestroy()
    {
        fishanimator.SetBool("IsDead", true);

        // Chờ đến khi animation hoàn thành (thời gian có thể thay đổi dựa trên animation)
        yield return new WaitForSeconds(1);

        // Hủy đối tượng sau khi animation hoàn thành
        Destroy(gameObject);
    }
    private IEnumerator EvoleAfter()
    {
        yield return new WaitForSeconds(40);
        Instantiate(BigFish,transform.position,Quaternion.identity);
        Destroy(gameObject);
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
        ;
    }
    // he thong doi
    void  Hungry()
    {
        if (timer < hungry_time && Hungry_stat == false)
        {
            timer += Time.deltaTime;
        }
        else if (timer >= hungry_time && Hungry_stat == false) 
        {
            
            timer= 0;
            fishanimator.SetBool("Hungry", true);
            Hungry_stat = true;
            
        }
       
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("food") && Hungry_stat == true)
        {
            eatingsound.Play();
            Destroy(foodgannhat);
            fishanimator.SetBool("Hungry", false);
            Hungry_stat = false;
        }
    }
    //tim thuc an gan nhat
    GameObject FindNearestBanana()
    {
        GameObject nearestBanana = null;
        float nearestDistance = float.MaxValue;

        foreach (GameObject banana in foods)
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

    void Coinner()
    {
        if (coinTimer < Coinrate)
        {
            coinTimer += Time.deltaTime;
        }
        else
        {
            Instantiate(silver, transform.position, Quaternion.identity);
            coinTimer= 0;
        }
    }
   



}
