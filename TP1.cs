using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tp1: MonoBehaviour
{
   [SerializeField] Transform tp;
   [SerializeField] GameObject player;
//Teleportfinal
   private void OnTriggerEnter(Collider other) {
      if (other.CompareTag("Teleportfinal"))
        {
             StartCoroutine(Teleport2());
        }
       
   }

   IEnumerator Teleport2()
   {
       yield return new WaitForSeconds(0);
       player.transform.position = new Vector3(
           tp.transform.position.x,
           tp.transform.position.y,
           tp.transform.position.z
       );
   }

 
}