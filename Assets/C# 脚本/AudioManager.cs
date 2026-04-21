using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    private AudioSource audioSource;

    public AudioClip jump;
    public AudioClip die1;
    public AudioClip die2;
    // Start is called before the first frame update
    void Start()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    public void PlayJump()
    {
        audioSource.PlayOneShot(jump);
    }
    public void PlayDie()
    {
        audioSource.Stop();

        audioSource.PlayOneShot(die1);
        Invoke("PlayDie2", 1f);
    }
    void PlayDie2()
    {
        audioSource.PlayOneShot(die2);
    }
}
