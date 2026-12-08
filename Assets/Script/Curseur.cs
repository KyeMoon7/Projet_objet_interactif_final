using UnityEngine;


[RequireComponent(typeof(Collider2D))]


// CLASSE POUR DES ZONES DÉTECTABLES DU CURSEUR
public class ZoneCurseur : MonoBehaviour
{
    /// <summary>Called by the Curseur when its position enters one of this zone's colliders.</summary>
    public virtual void OnCurseurEnter(Curseur cursor) { }

    /// <summary>Called by the Curseur when its position leaves this zone.</summary>
    public virtual void OnCurseurExit(Curseur cursor) { }

    /// <summary>Called by the Curseur when Trigger() fires while hovering this zone.</summary>
    public virtual void OnCurseurTrigger(Curseur cursor) { }
}

// EXEMPLE DE SOUS-CLASSE DE ZONE
/*
using UnityEngine;



public class ZoneCurseurExemple : ZoneCurseur
{
    private SpriteRenderer _renderer;
    private Color _original;

    protected virtual void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        if (_renderer != null) _original = _renderer.color;
    }

    public override void OnCurseurEnter(Curseur cursor)
    {
         _renderer.color = Color.yellow;
    }
    public override void OnCurseurExit(Curseur cursor)  {
         _renderer.color = _original;
    } 

    public override void OnCurseurTrigger(Curseur cursor)
    {
        gameObject.SetActive(false);
    }
}
*/

[RequireComponent(typeof(Rigidbody2D))]

// CLASSE POUR LE CURSEUR
public class Curseur : MonoBehaviour
{
   
    Collider2D col;

    void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    /// <summary>Move the cursor horizontally by a delta (e.g. from mouse dx or OSC value).</summary>
    public void MoveX(float deltaX)
    {
        Vector3 p = transform.position;
        p.x += deltaX ;
        transform.position = p;
    }

    /// <summary>Move the cursor vertically by a delta (e.g. from mouse dy or OSC value).</summary>
    public void MoveY(float deltaY)
    {
        Vector3 p = transform.position;
        p.y += deltaY ;
        transform.position = p;
    }

    /// <summary>
    /// Fire the cursor "click": if hovering a ZoneCurseur, trigger it.
    /// Can also be called remotely (OSC, keyboard, etc.).
    /// </summary>
    public void Trigger()
    {
        Collider2D[] colliders = new Collider2D[16];
        int count = col.OverlapCollider(new ContactFilter2D().NoFilter(), colliders);
        
         for (int i = 0; i < count; i++)
        {
            ZoneCurseur zone = colliders[i].GetComponentInParent<ZoneCurseur>();
            if (zone != null) {
                zone.OnCurseurTrigger(this);   // newly entered
            }
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        ZoneCurseur zone = other.GetComponentInParent<ZoneCurseur>();
        if (zone != null )
        {
            zone.OnCurseurEnter(this);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        ZoneCurseur zone = other.GetComponentInParent<ZoneCurseur>();
        if (zone != null )
        {
            zone.OnCurseurExit(this);
        }
    }

    
}