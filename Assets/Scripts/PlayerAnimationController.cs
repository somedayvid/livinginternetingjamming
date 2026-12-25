using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator anim;
    private SpriteRenderer sr;
    
    // private float zPlaneScaler = 0.0f;
 
    //a larger number makes sprite smaller faster
    [SerializeField] private float perspectiveScaler = 20.0f;
    //TODO in some cases this number could be different because the screen follows the player and shows more stuff
    //be wary, this currently does not affect anything
    private const float zPlaneOffset = 5.0f;
    private bool waitingOnAnim = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void OnEnable()
    {
        EventBus.on_ReadySceneTransition += PlayExitAnimation;
        //EventBus.on_play
    }

    void Start()
    {
        Transform t = transform.Find("Sprite");
        anim = t.GetComponent<Animator>();
        sr = t.GetComponent<SpriteRenderer>();        
    }

    private void Update()
    {
        //the closer the number is to 0, the larger the sprite should be
        //we will have a 1 scale be our baseline for now
        float zPlaneScaler = Mathf.Clamp(1.0f - (zPlaneOffset + transform.position.y)/perspectiveScaler, 0.25f, 1.0f);

        transform.localScale = new Vector2(zPlaneScaler,zPlaneScaler);

        if (waitingOnAnim)
        {
            //TODO currently only works with teleport, expadn to any additional animations that transitions wait on!
            if(anim.GetCurrentAnimatorStateInfo(0).IsName("Teleporting") && anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
            {
                waitingOnAnim = false;
                EventBus.do_TriggerSceneTransition();
                anim.ResetTrigger("teleport");
            }
        }
    }

    public void ParameterTrigger(string name, bool type )
    {
        anim.SetBool(name, type);
    }

    public void PlayExitAnimation(int i, EventFlag ef)
    {
        if (ef == EventFlag.TO_COMPUTER)
        {
            anim.SetTrigger("teleport");
            waitingOnAnim = true;
        }
        else
        {
            EventBus.do_TriggerSceneTransition();
        }
    }

    private void OnDisable()
    {
        EventBus.on_ReadySceneTransition -= PlayExitAnimation;
    }
}
