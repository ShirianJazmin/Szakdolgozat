using UnityEngine;
using UnityEngine.AI;

public class EnemyMovment : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent navMeshAgent;

    private Animator animator;

    public float detectionRange = 10f;
    public float attackRange = 3f;

    public float attackCooldown = 1f;
    private float lastAttackTime = 0f;


    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        navMeshAgent.speed = 2f;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogError("Player not found! Make sure the Player has the 'Player' tag.");
        }
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            navMeshAgent.isStopped = true;

            animator.SetBool("isMoving", false);
            animator.SetBool("isAttacking", true);

            Vector3 lookPos = new Vector3(player.position.x, transform.position.y, player.position.z);
            transform.LookAt(lookPos);

            if (Time.time - lastAttackTime >= attackCooldown)
            {
                lastAttackTime = Time.time;

                player.GetComponent<PlayerHealth>().TakeDamage(1);

                if (CameraShake.instance != null)
                {
                    StartCoroutine(CameraShake.instance.Shake(0.15f, 0.07f));
                }
            }

        }
        else if (distance <= detectionRange)
        {
            navMeshAgent.isStopped = false;
            navMeshAgent.SetDestination(player.position);

            animator.SetBool("isMoving", true);
            animator.SetBool("isAttacking", false);
        }
        else
        {
            navMeshAgent.isStopped = true;

            animator.SetBool("isMoving", false);
            animator.SetBool("isAttacking", false);
        }
    }
}
