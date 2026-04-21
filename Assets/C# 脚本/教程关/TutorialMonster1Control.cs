using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialMonster1Contorol : MonoBehaviour
{
    public float floatSpeed = 1f;
    public float floatHeight = 0.5f;

    private Vector3 startPos;
    private Vector3 targetPos;
    private float progress = 0f;
    private bool movingUp = true;

    private newPlayerControl pc;

    void Start()
    {
        pc = GameObject.FindWithTag("Player").GetComponent<newPlayerControl>();
        startPos = transform.position;
        targetPos = startPos + Vector3.up * floatHeight;
    }

    void Update()
    {
        if(pc.hp < 1)
        {
            return;
        }
        if (movingUp)
        {
            progress += Time.deltaTime * floatSpeed;
            if (progress >= 1f)
            {
                progress = 1f;
                movingUp = false;
            }
        }
        else
        {
            progress -= Time.deltaTime * floatSpeed;
            if (progress <= 0f)
            {
                progress = 0f;
                movingUp = true;
            }
        }

        transform.position = Vector3.Lerp(startPos, targetPos, progress);
    }
}
