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

