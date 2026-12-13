using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryItem : MonoBehaviour
{
    public enum Rarity
    {
        common,
        rare,
        ultraRare,
        legendary,
        mythic,
        celestial,
        special
    }
    public enum Type
    {
        egg,
        bullet,
        helmet
    }
    public Type type;
    public Rarity rarity;
    public GamblingLogic.eggRarity eRarity;
    public string id;
    public string displayName;
    public Sprite icon;
    public GameObject prefab;
    public int amount;
    public bool amountB;
    public Image IconSet;
    public TMP_Text amountText;

    void Start()
    {
        IconSet.GetComponent<Image>().sprite = icon;
    }

    void Update()
    {
        if (amountB)
        {
            amountText.text = amount.ToString();
        }
    }
}
