using UnityEngine;


public class InputCurseur : MonoBehaviour
{

    public float moveSpeed = 0.1f;


    [SerializeField]
    Curseur curseur;


    protected virtual void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.RightArrow)) curseur.MoveX(1 * moveSpeed);
        if (Input.GetKey(KeyCode.LeftArrow)) curseur.MoveX(-1 * moveSpeed);
        if (Input.GetKey(KeyCode.UpArrow)) curseur.MoveY(1 * moveSpeed);
        if (Input.GetKey(KeyCode.DownArrow)) curseur.MoveY(-1 * moveSpeed);
    }

    protected virtual void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space))
        {
            curseur.Trigger();
        }
    }


}