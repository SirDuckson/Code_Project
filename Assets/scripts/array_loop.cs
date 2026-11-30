using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class array_loop : MonoBehaviour
{
    [SerializeField] private GameObject[] targets;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.P)) 
        {
            affectAll();
        }

        if(Input.GetKeyUp(KeyCode.O)) 
        {
            ResetAll();
        }

        if (Input.GetKeyUp(KeyCode.I))
        {
            RandomTarget();
        }
    }


   void affectAll()
    {
        for (int i = 0; i < targets.Length; i++)
        {
           targets[i].gameObject.SetActive(false);
        }
    }

    void ResetAll()
    {
        for (int i = 0; i < targets.Length; i++)
        {
            targets[i].gameObject.SetActive(true);
        }
    }

    void RandomTarget()
    {
        int ramdomindex = Random.Range(0, 5);
        GameObject randomTarget = targets[ramdomindex];
        randomTarget.SetActive(false);           
    }

}

