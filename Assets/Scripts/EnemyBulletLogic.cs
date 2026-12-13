using UnityEngine;

public class EnemyBulletLogic : MonoBehaviour
{

    public float damage;


    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerHealth>().TakeDamage(damage);
        }
        Destroy(gameObject);
    }

}
