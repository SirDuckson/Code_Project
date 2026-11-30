using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class loop : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            StartCoroutine(RecoilRoutine());
        }
        
            
        

    }

    IEnumerator  RecoilRoutine()
    {
        for (int i = 0; i < 2; i+=1)
        {
            Debug.Log(i);
            transform.rotation = Quaternion.Euler(transform.rotation.x + -15, transform.rotation.y, transform.rotation.z);
            yield return new WaitForSeconds(0.5f);
            transform.rotation = Quaternion.Euler(transform.rotation.x + 0, transform.rotation.y, transform.rotation.z);
            yield return new WaitForSeconds(1f);
        }
    }
}
