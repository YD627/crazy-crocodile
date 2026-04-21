using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelComplete : MonoBehaviour
{
    public GameObject levelCompleteUI;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("πßœ≤£¨ƒ„Õ®πÿ¡À£°");

            if(levelCompleteUI != null)
            {
                levelCompleteUI.SetActive(true);
            }
        }
    }
}
