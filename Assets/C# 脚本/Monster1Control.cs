using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monster1Control : MonoBehaviour
{
    private PlayerControl pc;
    // Start is called before the first frame update
    void Start()
    {
        pc = GameObject.FindWithTag("Player").GetComponent<PlayerControl>();
    }

    // Update is called once per frame
    void Update()
    {
        //如果玩家死亡保持静止
        if (pc.hp < 1)
        {
            return;
        }
        if (transform.position.x < -12f)
        {
            Destroy(gameObject);
        }
        transform.Translate(Vector3.left * Time.deltaTime * 4f);
    }
}
