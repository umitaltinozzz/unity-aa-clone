using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    GameObject spawner;
    GameObject AnaCember;
    public Animator animator;
    void Start()
    {
        spawner = GameObject.FindGameObjectWithTag("Spawner");
        AnaCember = GameObject.FindGameObjectWithTag("AnaCember");
    }

    public void OyunBitti()
    {
        spawner.GetComponent<Spawner>().enabled = false;
        AnaCember.GetComponent<DonenCember>().enabled = false;
        animator.SetTrigger("oyunBitti");
    }
}