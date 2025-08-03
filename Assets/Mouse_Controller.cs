using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Mouse_Controller : MonoBehaviour
{
    Spwanner se;
    //
    public GameObject OverPanel;
    GameObject[] checkfishes;
    public Text timerText;
    private float startTime;
    //
    public TextMeshProUGUI money_display;
    int totalcoin = 150;
    public AudioClip[] ac;
    AudioSource audio;
    public GameObject fishPrefab;
    public GameObject snail;
    float time4point;
    bool isGameOver = false;

    Vector3 MousPos;
    public Camera cam;
    public GameObject food;
    // Start is called before the first frame update
    void Start()
    {
        startTime = Time.time;
        audio = GetComponent<AudioSource>();
        se = GameObject.FindGameObjectWithTag("se").GetComponent<Spwanner>();
    }

    // Update is called once per frame
    void Update()
    {
        checkgameOver();
        timedisplay();
        AddFood();
        money_display.text = totalcoin.ToString() + " $";
    }

    private void timedisplay()
    {
        float elapsedTime = Time.time - startTime;
        time4point = elapsedTime;
        diff(elapsedTime);
        int hours = (int)(elapsedTime / 3600);
        int minutes = (int)((elapsedTime % 3600) / 60);
        int seconds = (int)(elapsedTime % 60);
        timerText.text = "Time: " + hours.ToString("0") + "h " + minutes.ToString("0") + "m " + seconds.ToString("0") + "s";

    }

    public void diff(float time)
    {
        if (time > 360f)
        {
            se.spwanrate = 20;
          
        }
        else if (time > 180f)
        {
            se.spwanrate = 50;
         
        }
    }
    void AddFood()
    {
        if (Input.GetMouseButtonDown(1) && totalcoin >= 3)
        {
            if (!EventSystem.current.IsPointerOverGameObject())
            {
                MousPos = cam.ScreenToWorldPoint(Input.mousePosition);
                Instantiate(food, new Vector3(MousPos.x, MousPos.y, 0), Quaternion.identity);
                totalcoin -= 3;
            }
        }
    }

    public void AddFish()
    {
        if (totalcoin >= 100)
        {
            StartCoroutine(BuySound());
            Instantiate(fishPrefab, new Vector3(0, 2, 0), Quaternion.identity);
            totalcoin -= 100;
        }

    }

    private IEnumerator BuySound()
    {
        audio.clip = ac[0];
        audio.Play();
        yield return new WaitForSeconds(0.1f);
        audio.clip = ac[1];
        audio.Play();
    }

    public void addCoin(int amount)
    {

        totalcoin = totalcoin + amount;
    }

    public void checkgameOver()
    {
        checkfishes = GameObject.FindGameObjectsWithTag("fish");

        if (checkfishes.Length == 1 && !isGameOver)
        {
            OverPanel.SetActive(true);

            
        }
    }
    public void AddSnail()
    {
        if (totalcoin >= 600)
        {
            StartCoroutine(BuySound());
            Instantiate(snail, new Vector3(-0.08257636f, -1.5f, 0), Quaternion.identity);
            totalcoin -= 600;
        }

    }
    public void ResetGame()
    {
        isGameOver = false;  // Đặt lại biến cờ để chuẩn bị cho lần chơi tiếp theo
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Mainmenu()
    {
        Application.ExternalCall("SaveTimeForPoint", time4point);
        isGameOver = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);

    }

  
}
