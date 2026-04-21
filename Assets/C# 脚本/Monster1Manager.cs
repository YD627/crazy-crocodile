using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monster1Manager : MonoBehaviour
{
    public GameObject monster;

    //º‰∏Ù ±º‰
    private float cd = 5f;

    private PlayerControl pc;
    // Start is called before the first frame update
    void Start()
    {
        pc = GameObject.FindWithTag("Player").GetComponent<PlayerControl>();
    }

    // Update is called once per frame
    void Update()
    {
        if(pc.hp < 1)
        {
            return;
        }
        cd -= Time.deltaTime;
        if(cd <=0 )
        {
            Instantiate(monster,transform.position,Quaternion.identity);
            cd = 4f + Random.Range(-1.5f, 2.5f);
        }
    }
}
