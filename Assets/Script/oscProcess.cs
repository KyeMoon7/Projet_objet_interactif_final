using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using extOSC;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using Unity.Collections;

public class OscProcess : MonoBehaviour
{

    public GameManager gameManager;
    public Curseur curseur;
    public OSCReceiver oscReceiver;
    public OSCTransmitter oscTransmitter;

    public Button butV;
    public GameObject keyOne;
    public Camera cam;






    public int betaInMin = 0;
    public int betaInMax = 1023;
    public float betaOutMin = 0.0f;
    public float betaOutMax = 1.0f;



    // Start is called before the first frame update
    void Start()
    {
        oscReceiver.Bind("/enc/rot", TraiterMessagePot);
        oscReceiver.Bind("/valider", TraiterMessageBut0);
        oscReceiver.Bind("/joy/x", TraiterMessageJoystickX);
        oscReceiver.Bind("/joy/y", TraiterMessageJoystickY);
    }

    // Update is called once per frame
    void Update()
    {
        /* if (mouseHover.OnMouseOver()) // if the pointer is over a button, I want the light to turn on
         {
             var oscMessage = new OSCMessage("/lumiere");
             oscMessage.AddValue(OSCValue.Int(1));
             oscTransmitter.Send(oscMessage);
         }
         else
         {
             var oscMessage = new OSCMessage("/lumiere");
             oscMessage.AddValue(OSCValue.Int(0));
             oscTransmitter.Send(oscMessage);
         }*/
    }

    public void OnMouseOver()
    {
        var oscMessage = new OSCMessage("/lumiere");
        oscMessage.AddValue(OSCValue.Int(1));
        oscTransmitter.Send(oscMessage);
        //If your mouse hovers over the GameObject with the script attached, output this message
        Debug.Log("Mouse is over GameObject.");
    }

    public void OnMouseExit()
    {
        var oscMessage = new OSCMessage("/lumiere");
        oscMessage.AddValue(OSCValue.Int(0));
        oscTransmitter.Send(oscMessage);
        //The mouse is no longer hovering over the GameObject so output this message each frame
        Debug.Log("Mouse is no longer on GameObject.");
    }

    void TraiterMessagePot(OSCMessage message)
    {

        /// Validez qu’il y a bien le nombre attendu d’arguments (1 dans l’exemple) :
        if (message.Values.Count != 1)
        {
            Debug.Log("Le message " + message.Address + " n’a pas le bon nombre d’arguments");
            return; // Quitte la fonction sans exécuter la suite
        }
        // Vérifiez que l’argument est du type attendu (`int` dans l’exemple) :
        if (message.Values[0].Type != OSCValueType.Int)
        {
            Debug.Log("Le premier argument du message " + message.Address + "n’est pas un entier");
            return; // Quitte la fonction sans exécuter la suite
        }


        int valeur = message.Values[0].IntValue;
        float ajustee = (
           ((float)valeur - betaInMin) / (betaInMax - betaInMin) * (betaOutMax - betaOutMin) + betaOutMin
        );

        if (ajustee < 0)
        {
            Debug.Log("Position Négative");
        }

        if (ajustee > 0)
        {
            Debug.Log("Position Positive");
        }
    }

    void TraiterMessageBut0(OSCMessage message)
    {

        /* if (butV.isActiveAndEnabled)
         {
             Debug.Log("You have clicked the button!");
         }*/
        // Validez qu’il y a bien le nombre attendu d’arguments (1 dans l’exemple) :
        if (message.Values.Count != 1)
        {
            Debug.Log("Le message " + message.Address + " n’a pas le bon nombre d’arguments");
            return; // Quitte la fonction sans exécuter la suite
        }

        // Vérifiez que l’argument est du type attendu (`int` dans l’exemple) :
        if (message.Values[0].Type != OSCValueType.Int)
        {
            Debug.Log("Le premier argument du message " + message.Address + "n’est pas un entier");
            return; // Quitte la fonction sans exécuter la suite
        }

        // Récupérer la valeur de l’argument :
        int valeur = message.Values[0].IntValue;

        // Deboguer
        // Debug.Log("Reçu : " + message.Address + " " + valeur);

        // TRAITER LA VALEUR ICI !
        if (valeur == 1)
        {
            Debug.Log("You have clicked the button!");
        }
    }
    void TraiterMessageJoystickX(OSCMessage message)
    {

         if (message.Values.Count != 1)
        {
            Debug.Log("Le message " + message.Address + " n’a pas le bon nombre d’arguments");
            return; // Quitte la fonction sans exécuter la suite
        }

        // Vérifiez que l’argument est du type attendu (`int` dans l’exemple) :
        if (message.Values[0].Type != OSCValueType.Int)
        {
            Debug.Log("Le premier argument du message " + message.Address + "n’est pas un entier");
            return; // Quitte la fonction sans exécuter la suite
        }

        int valeur = message.Values[0].IntValue;
        float ajustee = (
            ((float)valeur - betaInMin) / (betaInMax - betaInMin) * (betaOutMax - betaOutMin) + betaOutMin
        );


        curseur.MoveX(ajustee);


        
    }

    void TraiterMessageJoystickY(OSCMessage message)
    {

         if (message.Values.Count != 1)
        {
            Debug.Log("Le message " + message.Address + " n’a pas le bon nombre d’arguments");
            return; // Quitte la fonction sans exécuter la suite
        }

        // Vérifiez que l’argument est du type attendu (`int` dans l’exemple) :
        if (message.Values[0].Type != OSCValueType.Int)
        {
            Debug.Log("Le premier argument du message " + message.Address + "n’est pas un entier");
            return; // Quitte la fonction sans exécuter la suite
        }

        int valeur = message.Values[0].IntValue;
        float ajustee = (
            ((float)valeur - betaInMin) / (betaInMax - betaInMin) * (betaOutMax - betaOutMin) + betaOutMin
        );


        curseur.MoveY(ajustee);


        
    }
}

//code Yasser
/*using UnityEngine;
using UnityEngine.UI;
using extOSC;

public class OscProcess : MonoBehaviour
{
    public OSCReceiver oscReceiver;
    public OSCTransmitter oscTransmitter;

    public RectTransform loupe;
    public RectTransform salle;
    public RectTransform canvas;
    public Button[] boutons;

    public float vitesse = 300f;
    public float zoom = 1f;

    int valeurX = 128;
    int valeurY = 128;
    int ancienneLumiere = -1;
    Button boutonSurvole;

    void Start()
    {
        oscReceiver.Bind("/joystick/x", TraiterX);
        oscReceiver.Bind("/joystick/y", TraiterY);
        oscReceiver.Bind("/enc/rot", TraiterZoom);
        oscReceiver.Bind("/valider", TraiterBouton);
    }

    void TraiterX(OSCMessage message)
    {
        valeurX = message.Values[0].IntValue;
    }

    void TraiterY(OSCMessage message)
    {
        valeurY = message.Values[0].IntValue;
    }

    void TraiterZoom(OSCMessage message)
    {
        // Modifier le zoom de la salle
        int valeur = message.Values[0].IntValue;
        zoom = Mathf.Clamp(zoom + valeur * 0.05f, 1f, 3f);
        salle.localScale = new Vector3(zoom, zoom, 1f);
    }

    void TraiterBouton(OSCMessage message)
    {
        // Valider le symbole sous la loupe
        if (message.Values[0].IntValue == 1)
        {
            ChercherSymbole();
            if (boutonSurvole != null)
            {
                boutonSurvole.onClick.Invoke();
                ChercherSymbole();
            }
        }
    }

    void Update()
    {
        // Calculer la direction du joystick
        float x = (valeurX - 128f) / 128f;
        float y = (valeurY - 128f) / 128f;

        if (Mathf.Abs(x) < 0.15f) x = 0;
        if (Mathf.Abs(y) < 0.15f) y = 0;

        // Déplacer la loupe sans sortir de l'écran
        Vector2 position = loupe.anchoredPosition;
        position += new Vector2(x, -y) * vitesse * Time.deltaTime;
        position.x = Mathf.Clamp(position.x, -canvas.rect.width / 2, canvas.rect.width / 2);
        position.y = Mathf.Clamp(position.y, -canvas.rect.height / 2, canvas.rect.height / 2);
        loupe.anchoredPosition = position;

        ChercherSymbole();
        if (System.Array.TrueForAll(boutons, b => !b.gameObject.activeInHierarchy))
            loupe.gameObject.SetActive(false);
    }

    void ChercherSymbole()
    {
        // Vérifier si le centre de la loupe touche un bouton
        boutonSurvole = null;
        Vector2 position = RectTransformUtility.WorldToScreenPoint(null, loupe.position);

        foreach (Button bouton in boutons)
        {
            if (bouton == null || !bouton.isActiveAndEnabled || !bouton.interactable)
                continue;

            if (RectTransformUtility.RectangleContainsScreenPoint(
                (RectTransform)bouton.transform, position, null))
            {
                boutonSurvole = bouton;
                break;
            }
        }

        // Allumer la DEL si un symbole est détecté
        int lumiere = 0;
        if (boutonSurvole != null) lumiere = 1;

        if (lumiere != ancienneLumiere)
        {
            var oscMessage = new OSCMessage("/lumiere");
            oscMessage.AddValue(OSCValue.Int(lumiere));
            oscTransmitter.Send(oscMessage);
            ancienneLumiere = lumiere;
        }
    }
}
*/