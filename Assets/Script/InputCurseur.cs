using UnityEngine;
using UnityEngine.InputSystem;

public class InputCurseur : MonoBehaviour
{

    public float moveSpeed = 0.1f;


    [SerializeField]
    Curseur curseur;


    protected virtual void FixedUpdate()
    {
        var kb = Keyboard.current;
        if (kb == null) return;   // no keyboard connected

        if (kb[Key.RightArrow].isPressed) curseur.MoveX(1 * moveSpeed);
        if (kb[Key.LeftArrow].isPressed) curseur.MoveX(-1 * moveSpeed);
        if (kb[Key.UpArrow].isPressed) curseur.MoveY(1 * moveSpeed);
        if (kb[Key.DownArrow].isPressed) curseur.MoveY(-1 * moveSpeed);
    }

    protected virtual void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;   // no keyboard connected

        if (kb[Key.Space].wasPressedThisFrame)
        {
            curseur.Trigger();
        }
    }


}