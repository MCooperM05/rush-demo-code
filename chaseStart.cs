using System.Collections;
using UnityEngine;

public class chaseStart : MonoBehaviour
{
    public GameObject chaserChase, runtext;
    public Collider chaseBegin;
    public float runtexttime;
    public AudioSource chaseMusic;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            chaserChase.SetActive(true);
            runtext.SetActive(true);
            chaseBegin.enabled = false;
            chaseMusic.Play();
            StartCoroutine("SpecialEffects");

        }
    }
    IEnumerator SpecialEffects()
    {
        yield return new WaitForSeconds(runtexttime);
        runtext.SetActive(false);
    }
}