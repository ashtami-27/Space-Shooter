using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Reload : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        Relload();
    }
    public void Relload()
    {
        if (Input.GetKeyUp(KeyCode.R))
        {
            SceneManager.LoadScene(1);
        }
    }
}
