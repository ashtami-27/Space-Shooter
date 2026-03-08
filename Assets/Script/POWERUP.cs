using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class POWERUP : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    private float speed = 3.0f;
    [SerializeField]
    private int pid;
    [SerializeField]
    private AudioClip ad;
   
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(speed * Vector3.down * Time.deltaTime);
        if (transform.position.y < -3.28f)
        {
            Destroy(this.gameObject);
        }
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Player player = other.transform.GetComponent<Player>();
            AudioSource.PlayClipAtPoint(ad, transform.position);
            if (player != null)
            {
                switch (pid) {
                    case 1:
                        player.isTripleShot();
                        break;
                    case 2:
                        player.isPowerUpSpeed();
                        break;
                    case 3:
                        player.isShieldActive();
                        break;
                    default:
                        Debug.Log("hh");
                        break;
                }

               
            }
            Destroy(this.gameObject);
        }
    }
}
