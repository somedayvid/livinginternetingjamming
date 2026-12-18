using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator anim;
    private bool waitingOnAnim = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = transform.Find("Sprite").GetComponent<Animator>();

        EventBus.on_ReadySceneTransition += PlayTeleportAnimation;
    }

    private void Update()
    {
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

    public void PlayTeleportAnimation(int i)
    {
        anim.SetTrigger("teleport");
        waitingOnAnim = true;
    }
}
