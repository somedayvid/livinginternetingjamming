using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private PlayerAnimationController pac;
    private bool destinationReached = true;
    private NavMeshAgent agent;
    public SpriteRenderer sprite;

    public RectTransform textboxRect;
    public Transform textBoxAnchor;

    private bool hasInteraction = false;
    private bool actionInProgress = false;

    private void OnEnable()
    {
        EventBus.on_MoveToPosition += PlayerMove;
    }

    void Start()
    {
        pac = GetComponent<PlayerAnimationController>();
		agent = GetComponent<NavMeshAgent>();
		agent.updateRotation = false;
        agent.updateUpAxis = false;
	}

    // Update is called once per frame
    void Update()
    {
        //textboxRect.position = Camera.main.WorldToScreenPoint(textBoxAnchor.position);

        if (destinationReached){}
        else if(!agent.pathPending &&
             agent.hasPath &&
             agent.remainingDistance < 0.1f)
        {
            destinationReached = true;

            pac.ParameterTrigger("walking", false);
            if (hasInteraction) { EventBus.do_PlayerReachedDestination(); }
        }
    }

    private void PlayerMove(Vector3 seekPos, bool hasInteraction)
    {
        if (!destinationReached && this.hasInteraction) { EventBus.do_InProgressActionCancelled(); }
        this.hasInteraction = hasInteraction;
        seekPos.z = 0;
        agent.destination = seekPos;
        destinationReached = false;
        pac.ParameterTrigger("walking", true);
        if (agent.transform.position.x - agent.destination.x < 0) { sprite.flipX = true; }
        else sprite.flipX = false;
        actionInProgress = true;
    }

    private void OnDisable()
    {
        EventBus.on_MoveToPosition -= PlayerMove;
    }
}
