using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public Transform Player;
    public GameManager manager;

    [Header("Movement")]
    public float speed = 3.5f;
    public float attackDistance = 10f;
    public float fleeDistance = 15f;

    [Header("Health")]
    public float maxHealth = 100f;
    public float fleeHealthThreshold = 30f; // sotto questa vita scappa

    public GameObject deathBlast;

    private float currentHealth;
    private NavMeshAgent agent;

    public AudioSource playerOuch;
    public AudioSource deathSound;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;

        currentHealth = maxHealth;
    }

    void Update()
    {
        if (Player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, Player.position);

        //se ha poca vita scappa
        if (currentHealth <= fleeHealthThreshold )
        {
            Flee();
        }
        //se ha abbastanza vita attacca/insegue
        else if (distanceToPlayer <= attackDistance)
        {
            ChasePlayer();
        }



    }

    void ChasePlayer()
    {
        agent.SetDestination(Player.position);
    }

    void Flee()
    {
        Vector3 dirToPlayer = transform.position - Player.position;
        Vector3 newPos = transform.position + dirToPlayer.normalized * fleeDistance;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(newPos, out hit, 5f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    //metodo per far prendere danno al nemico
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            GameObject impact = Instantiate(deathBlast, transform.position, transform.rotation);

            deathSound.PlayOneShot(deathSound.clip);

            manager.zombieCount -= 1;
            Destroy(gameObject);
            
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            manager.lives -= 1;

            playerOuch.PlayOneShot(playerOuch.clip);

        }
    }


}

