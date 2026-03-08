using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIcomponents : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    private Text Score;
    [SerializeField]
    private Text Overtext;
    [SerializeField]
    private Image lives;
    [SerializeField]
    private Sprite[] _livespirite;
    [SerializeField]
    private Text Restart;
    [SerializeField]
    private Text Resume;
    [SerializeField]
    private Text Pause;
    void Start()
    {
        Overtext.gameObject.SetActive(false);
        Restart.gameObject.SetActive(false);
        Pause.gameObject.SetActive(true);
        Resume.gameObject.SetActive(false);
        StartCoroutine(Ppause());
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            Hause();
        }
        if (Input.GetKeyDown(KeyCode.Q) && Time.timeScale == 0)
        {
            Presume();
            Resume.gameObject.SetActive(false);
        }


        }
    public void UpdateScore(int score)
    {
        Score.text = "Score:" + score;
    }
    public void UpdateLives(int life)
    {
        lives.sprite = _livespirite[life];
        if (life == 0)
        {
            Overtext.gameObject.SetActive(true);
            Restart.gameObject.SetActive(true);
            StartCoroutine(Resttart());
            StartCoroutine(GameFlickeer());
            
        }
    }
    IEnumerator GameFlickeer(){
        while (true){
            Overtext.text = "GAME OVER";
            yield return new WaitForSeconds(0.5f);
            Overtext.text = "";
            yield return new WaitForSeconds(0.5f);
        }
    }
    IEnumerator Resttart()
    {
        yield return new WaitForSeconds(3f);
        Restart.gameObject.SetActive(false);


    }
    IEnumerator Ppause()
    {
        yield return new WaitForSeconds(3.0f);
        Pause.gameObject.SetActive(false);
    }
    public void Hause()
    {
        //pause ka function
        
         Time.timeScale = 0;
        
        Resume.gameObject.SetActive(true);
        
    }
    public void Presume()
    {

        Time.timeScale = 1;
        
    
       
        
    }
    
}
