using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;

public class EnemyManager : MonoBehaviour
{
    private MouseController cursor;
    public List<Enemy> activeEnemies = new List<Enemy>();
    bool activeEnemyTurn = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cursor = GameObject.Find("Cursor").GetComponent<MouseController>();
        foreach(var enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            activeEnemies.Add(enemy.GetComponent<Enemy>());
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!cursor.activeTurn && !activeEnemyTurn)
        {
            activeEnemyTurn = true;
            StartCoroutine(ActivateEnemyTurn());
        }
    }

    IEnumerator ActivateEnemyTurn()
    {
        GetComponent<AudioSource>().Play();
        var i = 0;
        while(i < activeEnemies.Count)
        {
            if (!activeEnemies[i].moving && activeEnemies[i].activeTurn)
            {
                activeEnemies[i].activeTurn = false;
                i++;
            }
            else if (!activeEnemies[i].activeTurn)
            {
                activeEnemies[i].Turn();
            }
            yield return null;
        }
        activeEnemyTurn = false;
        foreach(var e in activeEnemies)
        {
            if (!e.gameObject.activeInHierarchy)
            {
                activeEnemies.Remove(e);
                Destroy(e.gameObject);
            }
        }
        if(activeEnemies.Count == 0)
        {
            SceneManager.LoadScene("Victory");
        }
        cursor.PlayerTurn();
    }
}
