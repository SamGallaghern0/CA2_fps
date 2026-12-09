using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class EnemyBehaviourAlt : MonoBehaviour
{
    public Transform PatrolRoute;
    public List<Transform> Locations;

    private int _locationIndex = 0;
    private NavMeshAgent _agent;

    public Transform Player;

    public GameObject Bullet2;
    public float BulletSpeed = 100f;
    public Vector3 BulletOffset = new Vector3(1f, 0f, 0f);
    private bool _isShooting;
    public Transform FirePoint;

    private int _lives = 2;

    public int EnemyLives
    {
        get { return _lives; }
        private set
        {
            _lives = value;
            if (_lives <= 0)
            {
                Destroy(this.gameObject);
                Debug.Log("Goon killed");
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            _agent.destination = Player.position;
            Debug.Log("Player detected - attack!");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Bullet(Clone)")
            EnemyLives -= 1;
        Debug.Log("hit");
    }
    void OnTriggerExit(Collider other)
    {
        if (other.name == "Player")
        {
            MoveToNextPatrolLocation();
            Debug.Log("Player out of range, resume patrol");
        }
    }
    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        InitializePatrolRoute();
        MoveToNextPatrolLocation();
        Player = GameObject.Find("Player").transform;
    }
    void InitializePatrolRoute()
    {
        foreach (Transform child in PatrolRoute)
        {
            Locations.Add(child);
        }
    }

    void FixedUpdate()
    {
        if (_isShooting)
        {
            Debug.Log("shooting");

            //GameObject newBullet = Instantiate(Bullet,
            //this.transform.position +  BulletOffset,
            //this.transform.rotation);
            GameObject newBullet = Instantiate(Bullet2, FirePoint.position, FirePoint.rotation);
            Rigidbody BulletRB = newBullet.GetComponent<Rigidbody>();
            BulletRB.linearVelocity = this.transform.forward * BulletSpeed;
            _isShooting = false;
        }
    }
    void Update()
    {
        if (_agent.remainingDistance < 0.2f && !_agent.pathPending)
        {
            MoveToNextPatrolLocation();
        }
        _isShooting |= Mouse.current.leftButton.wasPressedThisFrame;
    }
    void MoveToNextPatrolLocation()
    {
        _agent.destination = Locations[_locationIndex].position;
        if (Locations.Count == 0)
            return;
        _agent.destination = Locations[_locationIndex].position;
        _locationIndex = (_locationIndex + 1) % Locations.Count;
    }
}
