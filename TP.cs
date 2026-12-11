using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tp: MonoBehaviour
{
   [SerializeField] Transform tp;
   [SerializeField] GameObject player;
//Teleport1
  private void OnTriggerEnter(Collider other) {
      if (other.CompareTag("Teleport1"))
        {
             StartCoroutine(Teleport());
        }
  }

   IEnumerator Teleport()
   {
       yield return new WaitForSeconds(0);
       player.transform.position = new Vector3(
           tp.transform.position.x,
           tp.transform.position.y,
           tp.transform.position.z
       );
   }

 
}