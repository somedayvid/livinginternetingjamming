using System.Collections;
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
    private bool doLock = false;
    private bool locked = false;
    private Vector3 seekPos;

    private InteractionObject pendingInteraction;
    private bool pendingIsLook;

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

        if (destinationReached){}
        else if(!agent.pathPending &&
             agent.hasPath &&
             agent.remainingDistance < 0.1f)
        {
            DestinationArrived();
        }
           
    }

    private void DestinationArrived()
    {
        destinationReached = true;

        pac.ParameterTrigger("walking", false);
        if (pendingInteraction != null)
        {
            if (agent.transform.position.x - seekPos.x < 0) { sprite.flipX = true; }
            else sprite.flipX = false;
            
            if(doLock)
            {
                if (agent.transform.position.x - pendingInteraction.transform.position.x < 0) { sprite.flipX = true; }
                else sprite.flipX = false;
            }

            if (pendingIsLook)
            {
                pendingInteraction.Look();
            }
            else 
            {
                pendingInteraction.Interact();
                pac.ParameterTrigger("interact", true);
                StartCoroutine("Interact");
            }
            pendingInteraction = null;
            AudioManager.Get().StopWalk();
            EventBus.do_PlayerReachedDestination();
        }

        seekPos = Vector3.zero;

        if (doLock)
        {
            EventBus.do_PlayerLock(true);
        }
    }

    private IEnumerator Interact()
    {
        yield return new WaitForSeconds(0.5f);
        pac.ParameterTrigger("interact", false);
    }

    private void PlayerMove(Vector3 seekPos, InteractionObject interactionObj, bool isLook, bool doLock)
    {
        pendingInteraction = interactionObj;
        pendingIsLook = isLook;

        seekPos.z = 0;
        agent.destination = seekPos;
        destinationReached = false;
        if(Vector2.Distance(transform.position, seekPos) <= 0.001f)
        {
            DestinationArrived();
            return;
        }
        pac.ParameterTrigger("walking", true);
        if (agent.transform.position.x - agent.destination.x < 0) { sprite.flipX = true; }
        else sprite.flipX = false;

        this.doLock = doLock;
        this.seekPos = seekPos;

        AudioManager.Get().PlayWalk();
    }

    private void OnDisable()
    {
        EventBus.on_MoveToPosition -= PlayerMove;
    }
}
