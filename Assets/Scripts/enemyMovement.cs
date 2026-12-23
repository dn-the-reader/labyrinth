using UnityEngine;
using UnityEngine.AI;


public class enemy_ai : MonoBehaviour
{
    //lotsa variables
    [Header("Movement")]
    public NavMeshAgent agent;

    public Transform player;

    public LayerMask Ground, Player, Walls;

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


    public bool wallInWay;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();

        rigid = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        //checks if its in range with checksphere and makes sure theres no walls in the way with line cast

        wallInWay = Physics.Linecast(transform.position, player.position, Walls);
     
        if (Physics.CheckSphere(transform.position, sight_range, Player) && !wallInWay)
        {
            in_sight = true;
        }else
        {
            in_sight = false;
        }

        if (Physics.CheckSphere(transform.position, attack_range, Player) && !wallInWay)
        {
            in_attack = true;
        }else
        {
            in_attack = false;
        }

        //going through states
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
        else
        {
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
        //makes random points
        float rando_z = Random.Range(-walk_point_range, walk_point_range);
        float rando_x = Random.Range(-walk_point_range, walk_point_range);

        walk_point = new Vector3(transform.position.x + rando_x, transform.position.y, transform.position.z + rando_z);

        //checks walkpoint is on ground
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
        //stopping movement and looking at player
        agent.SetDestination(transform.position);
        
        transform.LookAt(player);

        if (!attacked)
        {
            //just attacking
            attacked = true;
            Invoke(nameof(ResetAttack), 3);

        }
    }

    private void ResetAttack()
    {
        attacked = false;
    }
   
}
