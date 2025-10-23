using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class changeScene : MonoBehaviour
{
    public Collider coll;
    public string sceneName;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // coll.enabled = false;
            SceneManager.LoadScene(sceneName);
        }
    }
}
