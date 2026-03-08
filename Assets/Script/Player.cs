using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player: MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    private float speed;
    [SerializeField]
    private GameObject LaserPrefab;
    [SerializeField]
    private float firing = 0.5f;
    [SerializeField]
    private float canfire = 0.0f;
    [SerializeField]
    private int _lives = 3;
    [SerializeField]
    private SpawnManager sm;
    [SerializeField]
    private GameObject _tripleprefab;
    [SerializeField]
    private bool isActive = false;
    [SerializeField]
    private bool _isShield = false;
    [SerializeField]
    private GameObject Shields;
    [SerializeField]
    private int score = 0;
    [SerializeField]
    private UIcomponents uimanager;
    [SerializeField]
    private GameObject RightShot;
    [SerializeField]
    private GameObject LeftShot;
    [SerializeField]
    private AudioSource ad;
    [SerializeField]
    private AudioClip laser_shot;
   
    

    void Start()
    {
        transform.position = new Vector3(0, -2.36f, 0);
      sm = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();
        if (sm == null)
        {
            Debug.LogError("Error");
        }
        uimanager = GameObject.Find("Canvas").GetComponent<UIcomponents>();
        RightShot.SetActive(false);
        LeftShot.SetActive(false);
        ad = GameObject.Find("AudioSource").GetComponent<AudioSource>();
        Shields.SetActive(true);
        

    }

    // Update is called once per frame
    void Update()
    {
    
        calculateMovement();
        laser();
    }
    void calculateMovement()
    {

        //transform.Translate(Vector3.right*speed*Time.deltaTime);
        float horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * speed * Time.deltaTime);
        float verticalInput = Input.GetAxis("Vertical");
        transform.Translate(Vector3.up * verticalInput * speed * Time.deltaTime);
        // float y= transform.position.y;
        //y = Mathf.Clamp(y, -3.46f, 5.52f);
        //transform.position = new Vector3(transform.position.x, y, transform.position.z);
        if (transform.position.y < -3.46f)
        {
            transform.position = new Vector3(transform.position.x, 5.52f, transform.position.z);
        }
        if (transform.position.y > 5.52f)
        {
            transform.position = new Vector3(transform.position.x, -3.46f, transform.position.z);
        }
        if (transform.position.x < -9.22f)
        {
            transform.position = new Vector3(9.154f, transform.position.y, transform.position.z);
        }
        if (transform.position.x > 9.154f)
        {
            transform.position = new Vector3(-9.22f, transform.position.y, transform.position.z);
        }
    }
    void laser()
    {
        if (Input.GetKeyDown(KeyCode.Space)&&Time.time>canfire)
        {
            //Debug.Log("Space is pressed");
            canfire = Time.time + firing;
            if (isActive==true)
            {
                Debug.Log("Triple shot active");
                Instantiate(_tripleprefab, transform.position, Quaternion.identity);

            }
            else
            {
                Instantiate(LaserPrefab, transform.position + new Vector3(0, 1.6f, 0), Quaternion.identity);

            }
            ad.PlayOneShot(laser_shot);
        }
    }
    public void Damage()
    {
        if (_isShield == true)
        {
            
            return;
        }
        _lives=_lives-1;
        uimanager.UpdateLives(_lives);
        if (_lives < 1)
        {
            sm.OnPlayerDeath();
            Destroy(this.gameObject);
        }
        if (_lives==2)
        {
            RightShot.SetActive(true);
        }
        else if (_lives == 1)
        {
            LeftShot.SetActive(true);
        }
       

    }
    public void isTripleShot()
    {
        isActive = true;
        StartCoroutine(_tripleshot());
    }
    IEnumerator _tripleshot()
    {
        yield return new WaitForSeconds(5.0f);
        isActive = false;
        
    }
    public void isPowerUpSpeed()
    {
        speed *= 2.0f;
        StartCoroutine(PowerSpeed());
    }
    IEnumerator PowerSpeed()
    {
        yield return new WaitForSeconds(5.0f);
        speed /= 2.0f;
        
    }
    public void isShieldActive()
    {
        _isShield = true;
        StartCoroutine(ShieldDuration());
        Shields.SetActive(true);
    }

    IEnumerator ShieldDuration()
    {
        yield return new WaitForSeconds(5f);
        _isShield = false;
        Shields.SetActive(false);
    }
    public void AddScore(int points)
    {
        score += points;
        uimanager.UpdateScore(score);
    }
}
    

