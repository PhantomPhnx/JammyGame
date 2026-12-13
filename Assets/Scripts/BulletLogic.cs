using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BulletLogic : MonoBehaviour
{
    public Rigidbody rb;
    public float speed = 10f;
    public float upwardForce = 0f;
    public float travelTime = 5f;
    public float damage = 10f;
    public float baseDamage = 10f;
    public int bulletCount = 1; // pellet count
    public float spread; // radius of the spread circle
    public int ammoCount = 6;
    public float reloadTime = 2f;
    public float timeBetweenShots = 1f;
    public bool bounce = false;
    public int maxBounces = 0;
    int bounces = 0;
    public float bounceForce;
    public bool explodes;
    public bool explodesOnBounce;
    public AudioClip[] shootSounds;
    public AudioClip[] explosionSounds;
    public int id;
    MovementScript mv;
    public LayerMask ground;
    public LayerMask enemy;
    public float radius;
    public GameObject explosionVisual;
    public float volume = 1;



    void Start()
    {
        Destroy(gameObject, travelTime);
        damage = baseDamage;
        HelmetLogic logic = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>().hL;
        if (logic != null)
        {
            damage *= (logic.damageBonusPercent/100);
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !bounce)
        {
            EnemyScript enemy = collision.gameObject.GetComponent<EnemyScript>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage, id);
                Destroy(gameObject);
            }
        }
        else if (!bounce)
        {
            Destroy(gameObject);
        }
        if (bounce && collision.gameObject.CompareTag("Enemy") || bounce)
        {
            EnemyScript enemy = collision.gameObject.GetComponent<EnemyScript>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage, id);
            }
            bounces++;
            Vector3 point = collision.GetContact(0).point;
            Vector3 LaunchDir = (point - transform.position) * -1;
            rb.AddForce(LaunchDir.normalized * bounceForce, ForceMode.Impulse);
            if (bounces >= maxBounces)
            {
                Destroy(gameObject);
            }
        }
        

        if(explodes && (bounces == 0 || !bounce))
        {
            if (explosionVisual != null)
            {
                GameObject visual = Instantiate(explosionVisual, transform.position, transform.rotation);
                visual.transform.localScale *= radius;
            }
            if (explosionSounds != null)
            {
                SoundManager.instance.PlaySound(explosionSounds[Random.Range(0, explosionSounds.Length)], transform, volume);
            }
            Collider[] Colliders = Physics.OverlapSphere(transform.position, radius, enemy);
            foreach (var hitCollider in Colliders)
            {
                hitCollider.gameObject.GetComponent<EnemyScript>().TakeDamage(damage, id);
            }
        }
        if (explodesOnBounce && (bounces != 0))
        {
            Instantiate(explosionVisual, transform.position, transform.rotation);
            if (explosionSounds != null)
            {
                SoundManager.instance.PlaySound(explosionSounds[Random.Range(0, explosionSounds.Length)], transform, volume);
            }
            Collider[] Colliders = Physics.OverlapSphere(transform.position, radius, enemy);
            foreach (var hitCollider in Colliders)
            {
                hitCollider.gameObject.GetComponent<EnemyScript>().TakeDamage(damage, id);
            }

        }
    }
}
