using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

public class spawnManager : MonoBehaviour
{
    public static spawnManager instance;
    GameObject player;
    private int fodderSpawnAmount; //fodder
    private int eliteSpawnAmount; //elite
    private int bossSpawnAmount; //boss
    private int enemyAmmount;
    public int remainingEnemyAmmount;
    public GameObject[] fodder;
    public GameObject[] elites;
    public GameObject[] bosses;
    public int wave;
    public int round;
    public float spawnRadius;
    public LayerMask world;
    public LayerMask bounds;
    public List<Vector3> enemySpawnPos;

    public enum EnemyClass
    {
        fodder,
        elite ,
        boss
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        wave = 0;
        round = 0;
        remainingEnemyAmmount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(remainingEnemyAmmount == 0)
        {
            SpawnWave();
        }
    }
    
    public void SpawnWave()
    {
        enemyAmmount = (int)MathF.Floor(0.12f*MathF.Pow((float)(wave+10.5f), 2f)) + 10;     // Equation for total enenmy number
        fodderSpawnAmount = (int)(MathF.Floor(MathF.Pow(1.08f, -wave + 60.2f)) / 100f * (float)enemyAmmount);   // Equation for the percent fodder ammount * total enemies for fodder count
        eliteSpawnAmount = enemyAmmount - fodderSpawnAmount;        // remaining enemies are elite
        if(wave % 10 == 0)
        {
            bossSpawnAmount = wave/10;
            enemyAmmount += bossSpawnAmount;        // Every 10 waves round bosses are spawned and is seperate to the normal enemy count
            ++round;
            SpawnEnemyOfType(bosses, bossSpawnAmount);
            bossSpawnAmount = 0;
        }
        SpawnEnemyOfType(fodder, fodderSpawnAmount);
        SpawnEnemyOfType(elites, eliteSpawnAmount);
        remainingEnemyAmmount = enemyAmmount;
        ++wave;
    }

    public void SpawnEnemyOfType(GameObject[] enemy, int enemyNumber)
    {
        SpawnLocations(enemyNumber, new Vector2(player.transform.position.x, player.transform.position.z), spawnRadius);
        RaycastHit hit;
        Vector3 enemyDisplacement;

        for(int i = 0; i < enemySpawnPos.Count(); i++)
            {
                Physics.Raycast(enemySpawnPos[i], Vector3.down, out hit,  Mathf.Infinity, world);       // Ensures enemies spawn on ground
                enemySpawnPos[i] = hit.point;
                enemyDisplacement = (enemySpawnPos[i] - player.transform.position).normalized;
                if(Physics.Raycast(player.transform.position, enemyDisplacement, out hit, spawnRadius, bounds))     // Checks if they are trying to spawn behind or in a wall and spawns them infront instead
                {
                    enemySpawnPos[i] = hit.point;
                }
            } 

        for (int i = 0; i < enemyNumber; i++)
            {
                Instantiate(enemy[UnityEngine.Random.Range(0, enemy.Length)], enemySpawnPos[i], Quaternion.identity);
            }
        enemySpawnPos.Clear();
    }

    public void SpawnLocations(int enemyNumber, Vector2 playerPos, float spawnDist)     // Calculates enemy spawns in 2d and then spawns them at a set Y value to later be grounded when they are actually spawned
    {
        Vector2 direction;
        Vector2 enemyPos;
        for (int i = 1; i  <= enemyNumber; i++)
        {
            direction = UnityEngine.Random.onUnitCircle.normalized * (UnityEngine.Random.Range(0.9f, 1f)*spawnDist);
            enemyPos = direction + playerPos;
            Vector3 listPos = new Vector3(enemyPos.x, 50f, enemyPos.y);
            enemySpawnPos.Add(listPos);
        }
    }
}
