using UnityEngine;

public class fire : MonoBehaviour
{
    public ParticleSystem firePlay;
    void Start()
    {
        firePlay.Play();
    }
}
