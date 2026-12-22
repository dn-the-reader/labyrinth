
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.XR;

public class enemy_ai : MonoBehaviour
{
    public NavMeshAgent agent;

    public Transform player;

    public LayerMask Ground, Player;

    public float gravity = -9.8f;

    public Rigidbody rigid;

    public Transform spear;
    //searching
    public Vector3 walk_point;
    bool walk_point_set;
    public float walk_point_range;

    //states
    public float sight_range;
    public bool in_sight;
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

            spear.transform.LookAt(player);

            Vector3 force = player.transform.position - spear.position;

            spear.GetComponent<Rigidbody>().AddForce(force, ForceMode.Impulse);

            spear.GetComponent<Attack>().enabled = false;

            attacked = true;

            Invoke(nameof(ResetAttack), 1);
            spear.GetComponent<Rigidbody>().AddForce(-force, ForceMode.Force);
        }
    }

    private void ResetAttack()
    {
        attacked = false;
    }
}
