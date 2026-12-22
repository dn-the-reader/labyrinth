using UnityEngine;
using UnityEngine.AI;


public class enemy_ai : MonoBehaviour
{
    [Header("Movement")]
    public NavMeshAgent agent;

    public Transform player;

    public LayerMask Ground, Player;

    public float gravity = -9.8f;

    public Rigidbody rigid;

    [Header("Agent walking")]
    public Vector3 walk_point;
    bool walk_point_set;
    public float walk_point_range;
    public float sight_range;
    public bool in_sight;

    [Header("Attacking")]
    public Transform spear;
    public float attack_range;
    public bool in_attack;
    bool attacked;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();

        rigid = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        in_sight = Physics.CheckSphere(transform.position, sight_range, Player);
        in_attack = Physics.CheckSphere(transform.position, attack_range, Player);

        if (!in_attack)
        {
            if (!in_sight)
            {
                searching();
            }
            else if (in_sight)
            {
                chasing();
            }
        }
        else {
            attacking();        
        }

    }

    private void searching()
    {
        if (!walk_point_set) { 
            search_walk_point(); 
        }


        if (walk_point_set)
        {
            agent.SetDestination(walk_point);

        }

        Vector3 distance_to_walk = transform.position - walk_point;

        if (distance_to_walk.magnitude < 1f)
        {
            walk_point_set = false;
        }
    }


    private void search_walk_point()
    {
        float rando_z = Random.Range(-walk_point_range, walk_point_range);
        float rando_x = Random.Range(-walk_point_range, walk_point_range);

        walk_point = new Vector3(transform.position.x + rando_x, transform.position.y, transform.position.z + rando_z);


        if (Physics.Raycast(walk_point, -transform.up, 2f, Ground))
        {
            walk_point_set = true;
        }
    }


    private void chasing()
    {
        agent.SetDestination(player.position);
    }

    private void attacking()
    {
        agent.SetDestination(transform.position);
        
        transform.LookAt(player);

        if (!attacked)
        {
            spear.GetComponent<Attack>().enabled = true;

            attacked = true;

            Invoke(nameof(DisableAttack), 3);
            Invoke(nameof(ResetAttack), 3);

        }
    }

    private void ResetAttack()
    {
        attacked = false;
    }
    private void DisableAttack()
    {
        spear.GetComponent<Attack>().enabled = false;
        
    }
}
