using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public GameObject item;
    
    GameObject Player;

    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        if (Vector3.Distance(transform.position, Player.transform.position) < 5)
        {
            InventoryManager invman = Player.GetComponent<InventoryManager>();
            invman.AddItem(item);
            Destroy(gameObject);
        }
    }
}
