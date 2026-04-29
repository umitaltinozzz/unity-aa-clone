using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KucukCember : MonoBehaviour
{
    Rigidbody2D rigidbody_;
    public int hiz;
    bool carptiMi = false;
    GameObject GameManager;

    void Start()
    {
        rigidbody_ = GetComponent<Rigidbody2D>();
        GameManager = GameObject.FindGameObjectWithTag("GameManager");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!carptiMi)
        {
            rigidbody_.MovePosition(rigidbody_.position + Vector2.up * hiz * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
        if (collision.gameObject.CompareTag("AnaCember"))
        {
            carptiMi = true;
            transform.SetParent(collision.transform);
        }

        if (collision.gameObject.CompareTag("KucukCember"))
        {
            GameManager.GetComponent<GameManager>().OyunBitti();
        }
    }
}