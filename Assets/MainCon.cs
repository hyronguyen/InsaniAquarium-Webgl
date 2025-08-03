using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainCon : MonoBehaviour
{

    public GameObject tilp;
    public GameObject creditpanel;
    public GameObject how;

    public void CloseCreditPanel()
    {
        tilp.SetActive(true);
        creditpanel.SetActive(false);
    }
    public void Credit_Panel()
    {
        tilp.SetActive(false);
        creditpanel.SetActive(true);
    }
    public void LoadNextScene()
    {
    
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void ClosehPanel()
    {
        tilp.SetActive(true);
        how.SetActive(false);
    }
    public void h_Panel()
    {
        tilp.SetActive(false);
        how.SetActive(true);
    }



}
