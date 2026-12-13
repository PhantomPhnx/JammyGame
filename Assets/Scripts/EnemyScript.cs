using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class EnemyScript : MonoBehaviour
{
    public NavMeshAgent agent;
    Transform player;
    public float health = 100f;
    public float maxHealth = 100f;
    public float damage = 10f;
    public float attackRange = 2f; //sphere radius for attack
    public float attackDistance = 2f; //distance attack is cast
    public float speed = 3.5f;
    
    PlayerHealth playerHealth;
    MovementScript playerMovement;
    public float attackCooldown = 1f;
    public float attackTimer = 1f;
    bool attacking = false;
    float _attackCooldown;
    public List<GameObject> Egg;
    public spawnManager.EnemyClass enemyClass;
    public bool damaged = false;
    public float iFrames;
    float iframes;
    bool isDead;
    int storedId;
    public EnemyType EnemyAttackType;
    public GameObject enemyProjectile;
    public float ProjectileSpeed;

    public enum EnemyType
    {
        melee,
        ranged
    }
    [Header("Sounds")]
    public AudioClip[] MeleeAttackSounds;
    public AudioClip[] RangedAttackSounds;
    
    [Header("Visuals")]
    public Slider healthSlider;
    public Gradient gradient;
    public Image fill;
    public GameObject popUp;
    public Color bulletColor;
    public GameObject meleeVisual;

    void Start()
    {
        health = maxHealth;
        healthSlider.maxValue = maxHealth;
        healthSlider.value = health;
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerHealth = player.GetComponent<PlayerHealth>();
        playerMovement = player.GetComponent<MovementScript>();
        _attackCooldown = attackCooldown;
        Egg = ItemManager.instance.Eggs;
    }

    // Update is called once per frame
    void Update()
    {
        fill.color = gradient.Evaluate(health / maxHealth);
        healthSlider.value = health;
        if (damaged)
        {
            iframes -= Time.deltaTime;
            if (iframes <=0)
            {
                damaged = false;
            }
        }
        _attackCooldown -= Time.deltaTime;
        agent.speed = speed;
        if (Vector3.Distance(transform.position, player.position) <= attackDistance + attackRange)
        {
            if (_attackCooldown <= 0 && !attacking && EnemyAttackType == EnemyType.melee)
            {
                StartCoroutine(MeleeAttacking());
            } else if (_attackCooldown <= 0 && !attacking && EnemyAttackType == EnemyType.ranged)
            {
                StartCoroutine(RangedAttacking());
            }
        }
        else
        {
            if (!attacking)
            {
                MoveTowardsPlayer();
            }
        }
        if (attacking)
        {
            transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
        }
        if (EnemyAttackType == EnemyType.ranged)
        {
            transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
        }
    }
    void MoveTowardsPlayer()
    {
        agent.SetDestination(player.position);
    }
    public void TakeDamage(float damage, int id)
    {
        GameObject pop = Instantiate(popUp, transform.position + Vector3.up, Quaternion.identity);
        pop.GetComponent<DamagePopup>().Setup(damage, health);
        if (!damaged || id == storedId)
        {
            health -= damage;
            
            iframes = iFrames;
            damaged = true;
            storedId = id;
            if (health <= 0 && !isDead)
            {
                Die();
                isDead = true;
            }
        }
    }
    void MeleeAttackPlayer()
    {
        if (playerHealth != null)
        {
            if (Physics.CheckSphere(transform.position + (transform.forward * attackDistance), attackRange, LayerMask.GetMask("Player")))
            {
                playerHealth.TakeDamage((int)damage);
                SoundManager.instance.PlaySound(MeleeAttackSounds[Random.Range(0, MeleeAttackSounds.Length)], transform, 1f);
                GameObject visual = Instantiate(meleeVisual, transform);
                visual.transform.position += (transform.forward * attackDistance);
                visual.transform.localScale *= attackRange;
            }
        }
    }

    void RangedAttackPlayer()
    {
        if (playerMovement.isActiveAndEnabled)
        {
            Vector3 currentDisplacement = new Vector3(player.position.x - transform.position.x, 0f, player.position.z - transform.position.z);
            Vector3 predictedDisplacement1 = currentDisplacement + new Vector3(playerMovement.move.x, 0f, playerMovement.move.z)* playerMovement._speed;
            float heightDiff = transform.position.y + 2f - player.position.y;
            float launchVelocity1 = Mathf.Sqrt((-Physics.gravity.y * Mathf.Pow(predictedDisplacement1.magnitude, 2)) / ((predictedDisplacement1.magnitude + heightDiff)));
    
            GameObject projectileInstance = Instantiate(enemyProjectile, transform.position + new Vector3(0f, 2f, 0f), Quaternion.identity);
            SoundManager.instance.PlaySound(RangedAttackSounds[Random.Range(0, RangedAttackSounds.Length)], transform, 1f);
            projectileInstance.GetComponent<EnemyBulletLogic>().damage = damage;
            projectileInstance.GetComponent<Renderer>().material.color = bulletColor;
            
            projectileInstance.GetComponent<Rigidbody>().AddForce((predictedDisplacement1.normalized + Vector3.up).normalized * launchVelocity1, ForceMode.Impulse);
            
        }
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + transform.forward * attackDistance, attackRange);
    }
    void Die()
    {
        float dropRng = UnityEngine.Random.Range(0f, 1f);
        switch(enemyClass)
        {
            case spawnManager.EnemyClass.fodder:
            if(dropRng <= .25)
            {
                
                ItemManager.instance.Spawn(GamblingLogic.instance.RandomEggs(enemyClass, 1), transform.position, 1);
            }
            break;
            case spawnManager.EnemyClass.elite:
            if(dropRng <=0.50)
            {
                ItemManager.instance.Spawn(GamblingLogic.instance.RandomEggs(enemyClass, 1), transform.position, 1);
            }
            break;
            case spawnManager.EnemyClass.boss:
            if(dropRng <=0.75)
            {
                ItemManager.instance.Spawn(GamblingLogic.instance.RandomEggs(enemyClass, 3), transform.position, 1);
            } else if(dropRng <=0.90)
            {
                ItemManager.instance.Spawn(GamblingLogic.instance.RandomEggs(enemyClass, 2), transform.position, 1);
            } else
            {
                ItemManager.instance.Spawn(GamblingLogic.instance.RandomEggs(enemyClass, 1), transform.position, 1);
            }
            break;
        }
        --spawnManager.instance.remainingEnemyAmmount;
        Destroy(gameObject);
    }
    IEnumerator MeleeAttacking()
    {
        attacking = true;
        agent.SetDestination(transform.position);
        yield return new WaitForSeconds(attackTimer);
        MeleeAttackPlayer();
        attacking = false;
        _attackCooldown = attackCooldown;
        yield break;
    }

    IEnumerator RangedAttacking()
    {
        attacking = true;
        agent.SetDestination(transform.position);
        yield return new WaitForSeconds(attackTimer);
        RangedAttackPlayer();
        attacking = false;
        _attackCooldown = attackCooldown;
        yield break;
    }
}
