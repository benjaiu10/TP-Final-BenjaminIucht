using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class AgentScript : MonoBehaviour
{
    public enum NPCState { Patrolling, Chasing }
    public NPCState currentState = NPCState.Patrolling;

    private NavMeshAgent agent;
    private Animator anim;

    [Header("Patrol Settings")]
    [SerializeField] private List<Transform> waypoints;
    [SerializeField] private float idleTime = 3f;

    [Header("Deteccion y el chase ")]
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 20f;
    [SerializeField] private float fieldOfViewAngle = 90f;
    [SerializeField] private float catchRange = 2f;
    [SerializeField] private float loseSightDuration = 2f; // Tiempo para dejar de perseguir.

    [Header("Game Over Settings")]
    [SerializeField] private string gameOverSceneName = "GameOverScene"; 
    [SerializeField] private GameObject gameOverUI;

    private int currentWaypointIndex = 0;
    private float idleTimer = 0f;
    private float loseSightTimer = 0f;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
        }
        
        
        if(gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }
    }

    void Start()
    {
        GoToNextWaypoint();
    }

    void Update()
    {
        switch (currentState)
        {
            case NPCState.Patrolling:
                Patrol();
                LookForPlayer();
                break;

            case NPCState.Chasing:
                Chase();
                break;
        }

        anim.SetFloat("Speed", agent.velocity.magnitude);
    }

    private void Patrol()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            idleTimer += Time.deltaTime;
            if (idleTimer >= idleTime)
            {
                GoToNextWaypoint();
                idleTimer = 0f;
            }
        }
    }

    private void Chase()
    {
        
        agent.SetDestination(player.position);

        
        if (Vector3.Distance(transform.position, player.position) < catchRange)
        {
            CatchPlayer();
        }

        
        if (IsPlayerInSight())
        {
            
            loseSightTimer = 0f;
        }
        else
        {
            
            loseSightTimer += Time.deltaTime;

            
            if (loseSightTimer >= loseSightDuration)
            {
               
                ReturnToPatrol();
            }
        }
    }
    
    
    private void CatchPlayer()
    {
        Debug.Log("¡Jugador atrapado!");
        
       
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }
        
       
        SceneManager.LoadScene(gameOverSceneName);
    }
    
    
    private void ReturnToPatrol()
    {
        currentState = NPCState.Patrolling;
        
        
        currentWaypointIndex = Random.Range(0, waypoints.Count);
        GoToNextWaypoint();
    }
    
    private void GoToNextWaypoint()
    {
        if (waypoints.Count == 0) return;
        
       
        currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Count;
        agent.SetDestination(waypoints[currentWaypointIndex].position);
    }
    
    
    private void LookForPlayer()
    {
        if (IsPlayerInSight())
        {
            currentState = NPCState.Chasing;
        }
    }

    
    private bool IsPlayerInSight()
    {
        if (Vector3.Distance(transform.position, player.position) > detectionRange)
        {
            return false; 
        }

        Vector3 directionToPlayer = (player.position - transform.position).normalized;
        if (Vector3.Angle(transform.forward, directionToPlayer) > fieldOfViewAngle / 2)
        {
            return false; 
        }

        RaycastHit hit;
        if (Physics.Raycast(transform.position, directionToPlayer, out hit, detectionRange))
        {
            if (hit.transform == player)
            {
                return true; 
            }
        }

        return false; 
    }
}