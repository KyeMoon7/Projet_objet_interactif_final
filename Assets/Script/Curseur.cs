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
    [SerializeField] private GameObject target;

    public override void OnTriggered(Curseur cursor)
    {
        if (target != null) target.SetActive(!target.activeSelf);
    }
}

public class HighlightZone : ZoneCurseur
{
    private SpriteRenderer _renderer;
    private Color _original;

    protected virtual void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        if (_renderer != null) _original = _renderer.color;
    }

    public override void OnCursorEnter(Curseur cursor) => _renderer.color = Color.yellow;
    public override void OnCursorExit(Curseur cursor)  => _renderer.color = _original;
}
*/

[RequireComponent(typeof(Rigidbody2D))]

// CLASSE POUR LE CURSEUR
public class Curseur : MonoBehaviour
{

    Collider2D collider2D;
    

    void Awake()
    {
        collider2D = GetComponent<Collider2D>();
    }

    /// <summary>Move the cursor horizontally by a delta (e.g. from mouse dx or OSC value).</summary>
    public void MoveX(float deltaX)
    {
        Vector3 p = transform.position;
        p.x += deltaX;
        transform.position = p;
    }

    /// <summary>Move the cursor vertically by a delta (e.g. from mouse dy or OSC value).</summary>
    public void MoveY(float deltaY)
    {
        Vector3 p = transform.position;
        p.y += deltaY;
        transform.position = p;
    }

    /// <summary>
    /// Fire the cursor "click": if hovering a ZoneCurseur, trigger it.
    /// Can also be called remotely (OSC, keyboard, etc.).
    /// </summary>
    public void Trigger()
    {
        ContactFilter2D filter = new ContactFilter2D();
        filter.NoFilter();

        Collider2D[] colliders = new Collider2D[16];

        int count = collider2D.OverlapCollider(filter, colliders);

        for (int i = 0; i < count; i++)
        {
            ZoneCurseur zone = colliders[i].GetComponentInParent<ZoneCurseur>();
            if (zone != null)
            {
                zone.OnCurseurTrigger(this);
            }
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        ZoneCurseur zone = other.GetComponentInParent<ZoneCurseur>();
        if (zone != null)
        {
            zone.OnCurseurEnter(this);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        ZoneCurseur zone = other.GetComponentInParent<ZoneCurseur>();
        if (zone != null)
        {
            zone.OnCurseurExit(this);
        }
    }
}