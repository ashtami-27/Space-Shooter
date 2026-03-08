using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    private float sspped = 7.0f;
    private Player _player;
    Animator m_anim;
    [SerializeField]
    private AudioSource ad;
    [SerializeField]
    private AudioClip _eexx;
    
    void Start()
    {
        _player = GameObject.Find("Player").GetComponent<Player>();
         m_anim = GetComponent<Animator>();
        ad = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * sspped * Time.deltaTime);
        if (transform.position.y < -4.12f)
        {
            transform.position = new Vector3(Random.Range(-3.97f, 6.06f), 6.09f, transform.position.z);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)

    {
        
        if (other.gameObject.CompareTag("Player"))
        {
            Player player = other.gameObject.GetComponent<Player>();
            if (player != null)
            {
                player.Damage();
            }
           sspped = 0;
            m_anim.SetTrigger("OnEnemyDeath");
            ad.PlayOneShot(_eexx);
            Destroy(gameObject,2.6f);
        }
        if (other.CompareTag("Laser"))
        {
            Destroy(other.gameObject);
            // destroy laser
            if (_player != null)
            {
           
                _player.AddScore(10);
            }
            sspped = 0;
            m_anim.SetTrigger("OnEnemyDeath");
            ad.PlayOneShot(_eexx);
            Destroy(gameObject, 2.6f);      // destroy enemy

        }
        
    }


    // if (other.tag == "Laser")
    //{
    // Destroy(other.gameObject);
    // Destroy(this.gameObject);
    //}
}


