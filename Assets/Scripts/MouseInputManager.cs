using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.U2D;

//TODO i need to also make sure that one action is being taken at a time? or like it will start it and then override it?
//whatever sam and max does is probably fine, so ill take a look at it again td.
public class MouseInputManager : MonoBehaviour
{
    private enum CursorState
    {
        DEFAULT,
        HOVERING,
        LOOKING,    
    }

    [SerializeField] private Texture2D hoveringMouseCursor;
    [SerializeField] private Texture2D defaultMouseCursor;

    // Update is called once per frame
    //do the hit currently hovering thing alter
    void Update()
    {            
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D hit = Physics2D.OverlapPoint(mousePos);
        
        if (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame)
        {
            if (hit != null && hit?.gameObject.tag == "Interactable")
            {
                InteractionObject obj = hit.GetComponent<InteractionObject>();

                if (Mouse.current.rightButton.wasPressedThisFrame)
                {
                    EventBus.do_MoveToPosition(
                      Camera.main.ScreenToWorldPoint(
                          Mouse.current.position.ReadValue()),
                      obj,
                      true);
                }
                else if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    EventBus.do_MoveToPosition(
                      Camera.main.ScreenToWorldPoint(
                          Mouse.current.position.ReadValue()),
                      obj,
                      false);
                }
            }
            else
            {
                EventBus.do_MoveToPosition(
                    Camera.main.ScreenToWorldPoint(
                        Mouse.current.position.ReadValue()),
                    null,
                    false);
            }
        }

        if (hit != null)
        {
            //atm it will hit eveyrthing which is fine, bc it doesnt overly negatively
            //affect performance

            if(hit.gameObject.tag == "Interactable")
            {
                Cursor.SetCursor(hoveringMouseCursor, Vector2.zero, CursorMode.Auto);
            }
            else Cursor.SetCursor(defaultMouseCursor, Vector2.zero, CursorMode.Auto);
        }
    }

    private void ChangeMouse()
    {

    }
}
