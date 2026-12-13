using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

public class GamblingLogic : MonoBehaviour
{    
    public static GamblingLogic instance;
    public enum eggRarity
    {
        bronze,
        silver,
        gold,
        platinum,
        rainbow,
        prismatic
    }

    public enum lootRarity
    {
        common,
        rare,
        ultraRare,
        legendary,
        mythic,
        celestial,
        special
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public GameObject EggOpen(eggRarity rarity)  // Function which returns an item gameobject of a random rarity based on given egg rarity
    {
        lootRarity itemRarity = lootRarity.common;

        switch(rarity)      //uses EggRarityGamble function to determine item rarity based on input egg rarity
        {
            case eggRarity.bronze:
            itemRarity = EggRarityGamble(rarity, -1f, -1f, -1f, 0.08f, 0.35f, 1f, -1f);
            break;
            case eggRarity.silver:
            itemRarity = EggRarityGamble(rarity, -1f, -1f, 0.07f, 0.16f, 0.6f, 1f, -1f);
            break;
            case eggRarity.gold:
            itemRarity = EggRarityGamble(rarity, -1f, 0.08f, 0.2f, 0.47f, 0.85f, 1f, -1f);
            break;
            case eggRarity.platinum:
            itemRarity = EggRarityGamble(rarity, 0.08f, 0.28f, 0.53f, 0.9f, 1f, -1f, -1f);
            break;
            case eggRarity.rainbow:
            itemRarity = EggRarityGamble(rarity, 0.2f, 0.45f, 0.75f, 1f, -1f, -1f, 0.05f);
            break;
            case eggRarity.prismatic:
            itemRarity = EggRarityGamble(rarity, 0.2f, 0.45f, 0.75f, 1f, -1f, -1f, 0.05f);
            break;
            default:
            Debug.LogError("Error - Invalid egg rarity");
            break;
        }

        int item;
        switch(itemRarity)
        {
            case lootRarity.common:
            item = Random.Range(0,ItemManager.instance.commonLength);
            return ItemManager.instance.CommonItems[item];
            case lootRarity.rare:
            item = Random.Range(0,ItemManager.instance.rareLength);
            return ItemManager.instance.RareItems[item];
            case lootRarity.ultraRare:
            item = Random.Range(0,ItemManager.instance.ultraRareLength);
            return ItemManager.instance.UltraRareItems[item];
            case lootRarity.legendary:
            item = Random.Range(0,ItemManager.instance.legendaryLength);
            return ItemManager.instance.LegendaryItems[item];
            case lootRarity.mythic:
            item = Random.Range(0,ItemManager.instance.mythicLength);
            return ItemManager.instance.MythicItems[item];
            case lootRarity.celestial:
            item = Random.Range(0,ItemManager.instance.celestialLength);
            return ItemManager.instance.CelestialItems[item];
            case lootRarity.special:
            item = Random.Range(0,ItemManager.instance.specialLength);
            return ItemManager.instance.SpecialItems[item];
        }
        
        return null;
    }

    // Function to preform the chances for each item rarity repeatedly
    private lootRarity EggRarityGamble(eggRarity EggRarity, float celestialChance, float mythicChance, float legendaryChance, float ultraRareChance, float rareChance, float commonChance, float specialChance)  // chances are not exact as the order is smallest --> largest so  the chance must be subtracted by the previous chance to get the actual chance of each rarity(decimal percents), any values <0 will disable that rarity as its outside the rng bounds, any value >1 will be the same as 1 essentially
    {
            lootRarity rarity = lootRarity.common;
            float number = Random.Range(0f, 1f);
            if(number <= celestialChance)
            {
                rarity = lootRarity.celestial;
            } else if(number <= mythicChance)
            {
                rarity = lootRarity.mythic;
            } else if(number <= legendaryChance)
            {
                rarity = lootRarity.legendary;
            } else if(number <= ultraRareChance)
            {
                rarity = lootRarity.ultraRare;
            } else if(number <= rareChance)
            {
                rarity = lootRarity.rare;
            } else if(number <= commonChance)
            {
                rarity = lootRarity.common;
            }
            else
            {
                Debug.LogError("Error - eggRarity Rng out of bounds"); 
            }
            if(EggRarity == eggRarity.rainbow ^ EggRarity == eggRarity.prismatic)
            {
                if(number <= specialChance)
                {
                    rarity = lootRarity.special;
                }
            }
            return rarity;
    }

    public List<GameObject> RandomEggs(spawnManager.EnemyClass enemyClass, int dropAmmount)      // Function to return a random egg list from an input enemy class   
    {
        List<GameObject> eggList = new List<GameObject>();
        float eggRng = Random.Range(0f, 1f);
        while(dropAmmount > 0)
        {
            switch(enemyClass)
            {
                case spawnManager.EnemyClass.fodder:
                    if (eggRng <= 0.80f)
                    {
                        eggList.Add(ItemManager.instance.Eggs[0]);
                    } else if (eggRng <= 0.95f)
                    {
                        eggList.Add(ItemManager.instance.Eggs[1]);
                    }
                    else
                    {
                        eggList.Add(ItemManager.instance.Eggs[3]);
                    }
                break;
                case spawnManager.EnemyClass.elite:
                    if(eggRng <= 0.40f)
                    {
                        eggList.Add(ItemManager.instance.Eggs[0]);
                    } else if(eggRng <= 0.60f)
                    {
                        eggList.Add(ItemManager.instance.Eggs[1]);
                    } else if(eggRng <= 0.75f)
                    {
                        eggList.Add(ItemManager.instance.Eggs[2]);
                    } else if(eggRng <= 0.94f)
                    {
                        eggList.Add(ItemManager.instance.Eggs[3]);
                    } else if(eggRng <= 0.97f)
                    {
                        eggList.Add(ItemManager.instance.Eggs[4]);
                    } else
                    {
                        eggList.Add(ItemManager.instance.Eggs[5]);
                    }
                break;
                case spawnManager.EnemyClass.boss:
                    if(eggRng <= 0.15)
                    {
                        eggList.Add(ItemManager.instance.Eggs[1]);
                    } else if (eggRng <= 0.50)
                    {
                        eggList.Add(ItemManager.instance.Eggs[2]);
                    } else if(eggRng <= 0.80)
                    {
                        eggList.Add(ItemManager.instance.Eggs[3]);
                    } else if(eggRng <= 0.90)
                    {
                        eggList.Add(ItemManager.instance.Eggs[4]);
                    } else
                    {
                        eggList.Add(ItemManager.instance.Eggs[5]);
                    }
                break;
            }
            --dropAmmount;
        }
        return eggList;
    }
}