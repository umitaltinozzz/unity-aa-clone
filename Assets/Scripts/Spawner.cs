using System;
using UnityEngine;
using UnityEngine.UI;

public class Spawner : MonoBehaviour
{
    public GameObject kucukCember;

    public int atisSayisi = 8;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Instantiate(kucukCember, transform.position, transform.rotation);

            for (int i = 0; i < transform.childCount; i++)
            {
                int sayi = Convert.ToInt32(transform.GetChild(i).GetComponentInChildren<Text>().text);
                sayi--;

                if (sayi > 0)
                {
                    transform.GetChild(i).GetComponentInChildren<Text>().text = sayi.ToString();
                }
                else
                {
                    Destroy(transform.GetChild(i).gameObject);
                }
            }
            atisSayisi--;

            if (atisSayisi == 0)
            {
                Debug.Log("WIN");
                Time.timeScale = 0;
            }
        }
    }
}