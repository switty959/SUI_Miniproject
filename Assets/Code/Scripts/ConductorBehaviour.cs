using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Place this on the conductor GameObject inside the train scene.
/// The conductor patrols between spawn points, stops at a comfortable
/// distance from the player to check the ticket, then keeps patrolling.
/// </summary>
public class ConductorBehaviour : MonoBehaviour
{
    [Header("Spawn Points / Patrol")]
    [Tooltip("Positions inside the train the conductor patrols between.")]
    public List<Transform> spawnPoints;
    [Tooltip("Seconds to wait at each patrol point before moving on.")]
    public float waitAtPoint = 2f;

    [Header("Auto Trigger")]
    [Tooltip("Seconds after scene load before the conductor starts patrolling. 0 = disabled.")]
    public float autoTriggerDelay = 5f;

    [Header("Player")]
    [Tooltip("Leave empty — resolved automatically from GameManager.")]
    public Transform playerTarget;

    [Header("Settings")]
    [Tooltip("How far the conductor stops from the player to check the ticket (metres).")]
    public float checkDistance = 2f;
    [Tooltip("How far the conductor keeps from the player while patrolling (metres). Won't walk closer than this.")]
    public float personalSpace = 2.5f;
    [Tooltip("Seconds to face the player and play feedback before resuming patrol.")]
    public float waitAfterCheck = 4f;

    [Header("Feedback")]
    public AudioClip approvedClip;
    public AudioClip rejectedClip;

    private NavMeshAgent _agent;
    private Animator _animator;
    private AudioSource _audio;
    private bool _triggered;
    private bool _hasChecked;
    private int _currentPoint;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
        _audio = GetComponent<AudioSource>();
    }

    private void Start()
    {
        var adjuster = FindFirstObjectByType<DifficultyAdjuster>();
        if (adjuster != null && !adjuster.isTrainCondutorEnabled) return;

        if (autoTriggerDelay > 0f)
            StartCoroutine(AutoTriggerAfterDelay(autoTriggerDelay));
    }

    private IEnumerator AutoTriggerAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        TriggerConductor(spawnPoints);
    }

    public void TriggerConductor(List<Transform> points)
    {
        Debug.Log($"[Conductor] TriggerConductor called. _triggered={_triggered}, points={(points == null ? "null" : points.Count.ToString())}");
        if (_triggered) return;
        if (points == null || points.Count == 0)
        {
            Debug.LogWarning("ConductorBehaviour: No spawn points provided.", this);
            return;
        }

        spawnPoints = points;
        _triggered = true;
        gameObject.SetActive(true);

        // Resolve player
        if (playerTarget == null && GameManager.instance?.playerObject != null)
            playerTarget = GameManager.instance.playerObject.transform;

        // Teleport to first patrol point
        _currentPoint = 0;
        TeleportTo(spawnPoints[0]);
        StartCoroutine(PatrolRoutine());
    }

    private void TeleportTo(Transform t)
    {
        if (_agent != null)
        {
            _agent.enabled = false;
            transform.SetPositionAndRotation(t.position, t.rotation);
            _agent.enabled = true;
        }
        else
        {
            transform.SetPositionAndRotation(t.position, t.rotation);
        }
    }

    private IEnumerator PatrolRoutine()
    {
        yield return null; // wait one frame for agent to register on NavMesh

        while (true)
        {
            Transform target = spawnPoints[_currentPoint];

            // If player is near this waypoint, stop short at personalSpace distance
            Vector3 destination = GetDestinationAvoidingPlayer(target.position);

            MoveTo(destination);

            // Wait until arrived
            yield return new WaitUntil(() =>
                _agent == null || !_agent.isOnNavMesh ||
                (!_agent.pathPending && _agent.remainingDistance < 0.5f));

            StopMoving();

            // Check if player is close enough to verify ticket
            if (!_hasChecked && playerTarget != null &&
                Vector3.Distance(transform.position, playerTarget.position) <= checkDistance)
            {
                yield return StartCoroutine(CheckTicket());
            }
            else
            {
                yield return new WaitForSeconds(waitAtPoint);
            }

            // Advance to next patrol point
            _currentPoint = (_currentPoint + 1) % spawnPoints.Count;
        }
    }

    private Vector3 GetDestinationAvoidingPlayer(Vector3 waypointPos)
    {
        if (playerTarget == null) return waypointPos;

        float distToPlayer = Vector3.Distance(waypointPos, playerTarget.position);
        if (distToPlayer > personalSpace) return waypointPos;

        // Stop short — approach the waypoint only up to personalSpace from the player
        Vector3 dirAwayFromPlayer = (waypointPos - playerTarget.position).normalized;
        return playerTarget.position + dirAwayFromPlayer * personalSpace;
    }

    private IEnumerator CheckTicket()
    {
        _hasChecked = true;

        // Face the player
        if (playerTarget != null)
        {
            Vector3 dir = (playerTarget.position - transform.position).normalized;
            dir.y = 0;
            if (dir != Vector3.zero) transform.rotation = Quaternion.LookRotation(dir);
        }

        // Play feedback
        bool checkedIn = GameManager.instance != null && GameManager.instance.hasCheckedIn;
        if (_audio != null)
        {
            AudioClip clip = checkedIn ? approvedClip : rejectedClip;
            if (clip != null) _audio.PlayOneShot(clip);
        }

        yield return new WaitForSeconds(waitAfterCheck);
    }

    private void MoveTo(Vector3 pos)
    {
        if (_agent != null && _agent.isOnNavMesh)
        {
            _agent.SetDestination(pos);
            if (_animator != null) _animator.SetBool("isWalking", true);
        }
    }

    private void StopMoving()
    {
        if (_agent != null && _agent.isOnNavMesh) _agent.ResetPath();
        if (_animator != null) _animator.SetBool("isWalking", false);
    }

    public void Reset()
    {
        _triggered = false;
        _hasChecked = false;
        StopAllCoroutines();
        gameObject.SetActive(false);
    }
}
