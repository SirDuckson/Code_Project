using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class arrat : MonoBehaviour
{
    [SerializeField] private GameObject[] targets;
    [SerializeField] private int index;

    // Update is called once per frame
    private void Start()
    {
        index= 0;
    }
    void Update()
    {
       if(Input.GetKeyDown(KeyCode.Space))
        {
            byecubes();
        }
    }

    void byecubes()
    {
        //for (int i = 0; i < targets.Length; i++)
        //{
        //    targets[i].gameObject.SetActive(false);
        //}
;
        targets[index].SetActive(false);
        index++;
    }
}
