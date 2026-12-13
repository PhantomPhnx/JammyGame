using UnityEngine;

public class TestEggOpen : MonoBehaviour
{
    public InventoryItem egg;
    
    public void Clicked()
    {
        GamblingLogic.instance.EggOpen(egg.eRarity);
    }
}
