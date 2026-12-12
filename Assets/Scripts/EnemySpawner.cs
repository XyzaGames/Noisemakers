using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    int spawntimer=0;
    public int spawncap=0;
    public String[] enemies = {
        "enemy_baton"
    };
    public List<GameObject> tracked = new List<GameObject>{};
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void FixedUpdate()
    {
        Vector3 target = GameObject.Find("Player").transform.position;
        float dist = Vector3.Distance(target,transform.position);
        spawntimer++;
        if (dist<100) {
            if (dist<60 && dist>15 && tracked.Count<spawncap && spawntimer>500 && EnemyTracker.enemycount<100) {
                GameObject obj = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Objects/"+enemies[UnityEngine.Random.Range(0,enemies.Length)]), 
                transform.position, Quaternion.identity);
                tracked.Add(obj);
                spawntimer=0;
            }
        };
        tracked.RemoveAll(e => {
            return e==null;
        });
    }
}
