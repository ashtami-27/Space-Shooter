using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Asteroid : MonoBehaviour
{
    [SerializeField]
    private int speedd = 2;
    [SerializeField]
    private GameObject _explo;
    [SerializeField]
    private SpawnManager _smm;
    void Start()
    {
        _smm = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, speedd * Time.deltaTime);

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag=="Laser")
        {
            Instantiate(_explo, transform.position, Quaternion.identity);
            _smm.StartSpawing();
            Destroy(this.gameObject);
            Destroy(other.gameObject);

        }
    }
}
