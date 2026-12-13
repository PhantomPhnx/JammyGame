using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Linq;
using TMPro;
using System;

public class InventoryManager : MonoBehaviour
{
    public List<GameObject> Eggs;
    public List<GameObject> Bullets;
    public List<GameObject> Helmets;
    public List<GameObject> destroyList;
    public GameObject EggInv;
    public GameObject BulletInv;
    public GameObject HelmetInv;
    public GameObject BulletContent;
    public GameObject HelmetContent;
    public GameObject Inventory;
    public GameObject menu;
    public GameObject Hud;

    public string EquippedBullet1;
    public Image EquippedBullet1Icon;
    public string EquippedBullet2;
    public Image EquippedBullet2Icon;
    public string EquippedHelmet;
    public Image EquippedHelmetIcon;
    public Shotgun shotgun;

    PlayerInput _input;
    InputActionMap Player;
    InputActionMap UI;
    public GameObject subMenuEgg;
    public GameObject subMenuBullet;
    public GameObject bulletStatsMenu;
    
    public GameObject subMenuHelmet;

    public GameObject helmetStatsMenu;
    public Transform eggSpawn;

    #region bulletStats
    public TextMeshProUGUI displayName;
    public TextMeshProUGUI rarityBullet;
    public TextMeshProUGUI damage;
    public TextMeshProUGUI pelletCount;
    public TextMeshProUGUI ammoCount;
    public TextMeshProUGUI bounces;
    public TextMeshProUGUI explodes;
    public TextMeshProUGUI explosionRadius;
    #endregion
    #region helmetStats
    public TextMeshProUGUI displayNameHelmet;
    public TextMeshProUGUI rarityHelmet;
    public TextMeshProUGUI healthBonus;
    public TextMeshProUGUI damageBonus;
    #endregion
    void Start()
    {
        _input = GetComponent<PlayerInput>();
        Player = _input.actions.FindActionMap("Player");
        UI = _input.actions.FindActionMap("UI");
        subMenuBullet.SetActive(false);
        subMenuHelmet.SetActive(false);
        bulletStatsMenu.SetActive(false);
        helmetStatsMenu.SetActive(false);
        subMenuEgg.SetActive(false);
    }
    public void AddItem(GameObject itemObj)
    {
        InventoryItem item = itemObj.GetComponent<InventoryItem>();
        if (item.type == InventoryItem.Type.egg)
        {
            foreach (GameObject Egg in Eggs)
            {
                if (Egg.GetComponent<InventoryItem>().eRarity == item.eRarity)
                {
                    Egg.GetComponent<InventoryItem>().amount += 1;
                }
            }
        }
        else if(item.type == InventoryItem.Type.bullet)
        {
            GameObject itemRealObj = Instantiate(itemObj, BulletContent.transform, false);
            Bullets.Add(itemRealObj);
            WireButton(itemRealObj, InventoryClickBullet);
        }
        else if(item.type == InventoryItem.Type.helmet)
        {
            GameObject itemRealObj = Instantiate(itemObj, HelmetContent.transform, false);
            Helmets.Add(itemRealObj);
            WireButton(itemRealObj, InventoryClickHelmet);
        }
    }
    void SortList(List<GameObject> list, Transform ListParent) // sorts the inventory
    {
        foreach (GameObject item in list)
        {
            foreach(GameObject ID in list)
            {
                if (ID == item)
                {
                    continue;
                }
                if (item.GetComponent<InventoryItem>().id == ID.GetComponent<InventoryItem>().id)
                {
                    ID.GetComponent<InventoryItem>().amount += item.GetComponent<InventoryItem>().amount;
                    item.GetComponent<InventoryItem>().amount = 0;
                }
            }
        }
        foreach (GameObject item in list)
        {
            if(item.GetComponent<InventoryItem>().amount == 0)
            {
                destroyList.Add(item);
            }
        }
        foreach (var item in destroyList)
        {
            list.Remove(item);
        }
        for (int i = 0; i < destroyList.Count; i++)
        {
            Destroy(destroyList[i]);
        }
        list.Sort((a, b) => b.GetComponent<InventoryItem>().rarity.CompareTo(a.GetComponent<InventoryItem>().rarity));
        for (int i = 0; i < list.Count; i++)
        {
            list[i].transform.SetSiblingIndex(i);
        }
    }
    void OnInventory(InputValue value) // open inventory
    {
        if (value.isPressed && !menu.activeInHierarchy)
        {
            Inventory.SetActive(!Inventory.activeInHierarchy);
            if (Inventory.activeInHierarchy)
            {
                UI.Enable();
                Player.Disable();
                Cursor.lockState = CursorLockMode.None;
                Time.timeScale = 0;
                Hud.SetActive(false);
            }
            else
            {
                Player.Enable();
                UI.Disable();
                Cursor.lockState = CursorLockMode.Locked;
                Time.timeScale = 1;
                Hud.SetActive(true);
            }
        }
    }
    
    //all button related things
    public void InventoryClickEgg(Transform pos)
    {
        subMenuEgg.SetActive(true);
        subMenuEgg.transform.position = pos.position;
    }
    public void InventoryClickBullet(Transform pos)
    {
        subMenuBullet.SetActive(true);
        bulletStatsMenu.SetActive(true);
        subMenuBullet.transform.position = pos.position;
    }
    public void InventoryClickHelmet(Transform pos)
    {
        subMenuHelmet.SetActive(true);
        helmetStatsMenu.SetActive(true);
        subMenuHelmet.transform.position = pos.position;
    }

    void UpdateBulletStats()
    {
        if (tempItem.type == InventoryItem.Type.bullet)
        {
            BulletLogic tempBullet = tempItem.prefab.GetComponent<BulletLogic>();
            displayName.text = tempItem.displayName;
            rarityBullet.text = tempItem.rarity.ToString();
            damage.text = "Damage: " + tempBullet.damage;
            pelletCount.text = "Pellet Count: " + tempBullet.bulletCount;
            ammoCount.text = "Ammo Count: " + tempBullet.ammoCount;
            bounces.text = "Bounces: " + tempBullet.maxBounces;
            explodes.text = explodes ? "Explodes: Yes": "Explodes: No";
            if (tempBullet.explodes)
            {
                explosionRadius.enabled = true;
                explosionRadius.text = "Radius :" + tempBullet.radius;
            }
            else
            {
                explosionRadius.enabled = false;
            }
        }
    }
    void UpdateHelmetStats()
    {
        if (tempItem.type == InventoryItem.Type.helmet)
        {
            HelmetLogic tempHelm = tempItem.prefab.GetComponent<HelmetLogic>();
            displayNameHelmet.text = tempItem.displayName;
            rarityHelmet.text = tempItem.rarity.ToString();
            healthBonus.text = "Health Bonus:" + tempHelm.healthBonusPercent;
            damageBonus.text = "Damage Bonus:" + tempHelm.damageBonusPercent;
        }
    }

    InventoryItem tempItem;
    public void SetItem(InventoryItem item)
    {
        tempItem = item;
        UpdateBulletStats();
        UpdateHelmetStats();
    }

    public void OpenEggAmount(int amount)
    {
        InventoryItem eggInv = tempItem;
        if (eggInv.amount > 0)
        {
            if (amount >= eggInv.amount)
            {
                amount = eggInv.amount;
            }
            for (int i = 0; i < amount; i++)
            {
                GameObject obj = GamblingLogic.instance.EggOpen(eggInv.eRarity);
                AddItem(obj);
                eggInv.amount --;
            }

            GameObject Obj = Instantiate(eggInv.prefab, eggSpawn, false);
            destroyList.Clear();
            SortList(Helmets, HelmetContent.transform);
            SortList(Bullets, BulletContent.transform);
            StartCoroutine(destroyEgg(3f, Obj));
        }
        subMenuEgg.SetActive(false);
    }
    void WireButton(GameObject obj, System.Action<Transform> openMenu)
    {
        InventoryItem inv = obj.GetComponent<InventoryItem>();
        Button btn = obj.GetComponentInChildren<Button>();
        btn.onClick.AddListener(() =>
        {
            SetItem(inv);
            openMenu(btn.transform);
        });
    }
    public void EquipBullet(int side)
    {
        bulletStatsMenu.SetActive(false);
        if (tempItem.amount > 0)
        {
            if (side == 1)
            {
                if (tempItem.id != EquippedBullet1 && tempItem.id != EquippedBullet2)
                {
                    EquippedBullet1 = tempItem.id;
                    shotgun.bulletPrefab = tempItem.prefab;
                    EquippedBullet1Icon.sprite = tempItem.icon;
                }
                else if (tempItem.id != EquippedBullet1 && tempItem.id == EquippedBullet2 && tempItem.amount > 1)
                {
                    EquippedBullet1 = tempItem.id;
                    shotgun.bulletPrefab = tempItem.prefab;
                    EquippedBullet1Icon.sprite = tempItem.icon;
                }
            }
            if (side == 2)
            {
                if (tempItem.id != EquippedBullet2 && tempItem.id != EquippedBullet1)
                {
                    EquippedBullet2 = tempItem.id;
                    shotgun.bulletPrefab2 = tempItem.prefab;
                    EquippedBullet2Icon.sprite = tempItem.icon;
                }
                else if (tempItem.id != EquippedBullet2 && tempItem.id == EquippedBullet1 && tempItem.amount > 1)
                {
                    EquippedBullet2 = tempItem.id;
                    shotgun.bulletPrefab2 = tempItem.prefab;
                    EquippedBullet2Icon.sprite = tempItem.icon;
                }
            }
        }
        subMenuBullet.SetActive(false);
    }
    public void EquipHelmet()
    {
        helmetStatsMenu.SetActive(false);
        PlayerHealth ph = GetComponent<PlayerHealth>();
        ph.EquipHelmet(tempItem.prefab.GetComponent<HelmetLogic>());
        EquippedHelmet = tempItem.id;
        EquippedHelmetIcon.sprite = tempItem.icon;
        subMenuHelmet.SetActive(false);
    }

    public void eggInvVisibility()
    {
        EggInv.SetActive(true);
        BulletInv.SetActive(false);
        HelmetInv.SetActive(false);
        subMenuEgg.SetActive(false);
        subMenuBullet.SetActive(false);
        subMenuHelmet.SetActive(false);
        bulletStatsMenu.SetActive(false);
        helmetStatsMenu.SetActive(false);
    }
    public void bulletInvVisibility()
    {
        BulletInv.SetActive(true);
        EggInv.SetActive(false);
        HelmetInv.SetActive(false);
        subMenuEgg.SetActive(false);
        subMenuBullet.SetActive(false);
        subMenuHelmet.SetActive(false);
        bulletStatsMenu.SetActive(false);
        helmetStatsMenu.SetActive(false);
    }
    public void helmetInvVisibility()
    {
        HelmetInv.SetActive(true);
        BulletInv.SetActive(false);
        EggInv.SetActive(false);
        subMenuEgg.SetActive(false);
        subMenuBullet.SetActive(false);
        subMenuHelmet.SetActive(false);
        bulletStatsMenu.SetActive(false);
        helmetStatsMenu.SetActive(false);
    }

    IEnumerator destroyEgg(float time, GameObject obj)
    {
        float timeElapsed = 0f;
        while (timeElapsed < time)
        {
            timeElapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        if (obj!=null)
        {
            Destroy(obj);
        }

        yield break;
    }
}
