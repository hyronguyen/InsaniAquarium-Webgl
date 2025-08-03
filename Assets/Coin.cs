using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Coin : MonoBehaviour
{
    public AudioSource coins;
    //
    Mouse_Controller manager;
    // Start is called before the first frame update
    void Start()
    {
        manager= GameObject.FindGameObjectWithTag("GameController").GetComponent<Mouse_Controller>();
        Destroy(gameObject, 10f);
    }

    // Update is called once per frame
    private void OnMouseDown()
    {
     if(Input.GetMouseButtonDown(0))
        {
            if (gameObject.tag == "gold")
            {
                StartCoroutine(add(50));
            }
            else if (gameObject.tag == "silver")
            {
                StartCoroutine(add(20));
            }
        }

    }
     private IEnumerator add(int x )
    {
        coins.Play();
        manager.addCoin(x);
        yield return  new WaitForSeconds(0.3f);
        Destroy(gameObject);
    }
}
