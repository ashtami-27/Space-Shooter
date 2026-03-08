using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    private GameObject enemyprefab;
    [SerializeField]
    private GameObject _enemycontainer;
    private bool _isspawn = false;
    [SerializeField]
    private GameObject[] poweruppp;
    public void StartSpawing()
    {
        StartCoroutine(SpawnRoutine());
        StartCoroutine(PowerUpSpawn());
    }

    // Update is called once per frame
    void Update()
    {

    }
    IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(3.0f);
        while (_isspawn == false)
        {
            Vector3 newpos = new Vector3(Random.Range(-5f, 5f), 3f, 0);

            GameObject enemy = Instantiate(enemyprefab, newpos, Quaternion.identity);
            enemy.transform.parent = _enemycontainer.transform;
            yield return new WaitForSeconds(5.0f);
        }
    }
    IEnumerator PowerUpSpawn()
    {
        yield return new WaitForSeconds(3.0f);
        while (_isspawn == false)
        {
            Vector3 poweruppos = new Vector3(Random.Range(-5f, 5f), 3f, 0);
            int Randomups = Random.Range(0, 3);
            Instantiate(poweruppp[Randomups], poweruppos, Quaternion.identity);
            yield return new WaitForSeconds(Random.Range(6, 10));
        }
    }

    public void OnPlayerDeath()
    {
        _isspawn = true;
    }
}
