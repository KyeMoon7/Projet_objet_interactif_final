using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject[] objectsToCheck;

    public Animator animator;

    bool animationPlayed = false;

    public string animationTriggerName = "animate";
    private GameObject MainCamera;


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        bool allEnabled = true;

        foreach (GameObject obj in objectsToCheck)
        {
            if (obj == null || !obj.activeInHierarchy)
            {
                allEnabled = false;

                break;

            }
        }

        if (allEnabled && !animationPlayed)
        {
            Debug.Log("Got to animate!");
            if (animator != null)
            {

                animator.SetTrigger(animationTriggerName);
                Debug.Log("Animating!");
                animationPlayed = true;
            }
            else
            {
                Debug.LogError("l'animation n'est pas assignée");
            }
        }
        //if all keys are enabled -> fade black, enable the circle picture in red -> success
    }




}
