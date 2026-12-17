using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public Animator anim;
    private bool destinationReached = true;
    private NavMeshAgent agent;
    public SpriteRenderer sprite;
	void Awake()
    {
		agent = GetComponent<NavMeshAgent>();
		agent.updateRotation = false;
        agent.updateUpAxis = false;
	}

    // Update is called once per frame
    void Update()
    {
        if(destinationReached){}
        else if(agent.remainingDistance < 0.1f)
        {
            destinationReached = true;
            anim.SetBool("walking", false);
            EventBus.do_PlayerReachedDestination();
        }

        if (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame)
        {
            Vector3 target = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            target.z = 0;
            agent.destination = target;
            destinationReached = false;
            anim.SetBool("walking", true);
            if (agent.transform.position.x - agent.destination.x < 0){ sprite.flipX = true; }
            else sprite.flipX = false;
        }
    }
}
