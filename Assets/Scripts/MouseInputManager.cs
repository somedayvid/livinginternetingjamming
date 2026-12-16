using System;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.InputSystem;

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

        if(hit != null)
        {
            //atm it will hit eveyrthing which is fine, bc it doesnt overly negatively
            //affect performance

            if(hit.gameObject.tag == "Interactable")
            {
                print(hit.name);

            //change the mouse cursor
                Cursor.SetCursor(hoveringMouseCursor, Vector2.zero, CursorMode.Auto);
                InteractionObject obj = null;
                try
                {
                    obj = hit.GetComponent<InteractionObject>();
                }
                catch(Exception e)
                {
                    print(e);
                }

                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    obj.Interact();
                }
                else if (Mouse.current.rightButton.wasPressedThisFrame)
                {
                    obj.Look();
                }
            }
            else Cursor.SetCursor(defaultMouseCursor, Vector2.zero, CursorMode.Auto);
        }
    }
}
