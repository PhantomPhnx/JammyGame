using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using Unity.Mathematics;
using System;
using UnityEditor;

public class ItemManager : MonoBehaviour
{
    public static ItemManager instance;
    public GamblingLogic GamblingLogic;     // Refrence to Gambling Logic Script so its functions can be accessed through ItemManager instance

    public List<GameObject> CommonItems;
    public List<GameObject> RareItems;
    public List<GameObject> UltraRareItems;
    public List<GameObject> LegendaryItems;
    public List<GameObject> MythicItems;
    public List<GameObject> CelestialItems;
    public List<GameObject> SpecialItems;
    public List<GameObject> Eggs;
    public LayerMask world;
    public int commonLength;
    public int rareLength;
    public int ultraRareLength;
    public int legendaryLength;
    public int mythicLength;
    public int celestialLength;
    public int specialLength;
    public float eggDiameter;
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        commonLength = CommonItems.Count;
        rareLength = RareItems.Count;
        ultraRareLength = UltraRareItems.Count;
        legendaryLength = LegendaryItems.Count;
        mythicLength = MythicItems.Count;
        celestialLength = CelestialItems.Count;
        specialLength = SpecialItems.Count;
    }

    public void Spawn(List<GameObject> item, Vector3 position, int itemNumber)        // Function for spawning items randomly around a point, ensures items will not spawn within a wall
    {
        int Items = 0;
        while(itemNumber > 0)
        {
            Vector3 randomPos = new Vector3(position.x + UnityEngine.Random.Range(-1f, 1f), 1f, position.z + UnityEngine.Random.Range(-1f, 1f));      // Random position within bounds for item to spawn
            Vector3 displacement = randomPos - position;        // Vector between origin and random point
            if(Items > item.Count - 1)
            {
                Debug.LogError("Spawn failure - item index out of bounds");
                return;
            }
            if(Physics.Raycast(position, displacement, displacement.magnitude + (0.5f * eggDiameter), world))       // Raycast check to ensure item does not spawn inside a wall
            {
                randomPos = displacement.normalized * (eggDiameter * 0.5f) + position;
                RaycastHit hit;
                GameObject egg = Instantiate(item[Items], randomPos, Quaternion.identity);
                if (Physics.Raycast(egg.transform.position, Vector3.down, out hit, Mathf.Infinity, world))
                {
                    egg.transform.position = new Vector3(hit.point.x, hit.point.y + 1, hit.point.z);
                }
            } else
            {
                RaycastHit hit;
                GameObject egg = Instantiate(item[Items], randomPos, Quaternion.identity);
                if (Physics.Raycast(egg.transform.position, Vector3.down, out hit, Mathf.Infinity, world))
                {
                    egg.transform.position = new Vector3(hit.point.x, hit.point.y + 1, hit.point.z);
                }
            }
            --itemNumber;
            ++Items;
        }

    }

}
