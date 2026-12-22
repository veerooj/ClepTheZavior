using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DinoTrap : MonoBehaviour
{
   private enum State
   {
      Up,
      Down,
      Stun,
      Waiting
   }
   private State state = State.Waiting;
   //[SerializeField]private Transform trap;
   [SerializeField]private Transform head;
   [SerializeField] private float stunTime;
   private Collider headCollider;
   private Vector3 upReference;
   private Vector3 downReference;
   private bool canCollide;
   private float desiredHeight;
   private DinoBasics dinoTrapped;
   private void Start()
   {
      upReference = head.position;
      downReference = transform.position;
      headCollider = head.GetComponent<Collider>();
   }

   private void Update()
   {
      if (state == State.Down)
      {
         desiredHeight = Mathf.MoveTowards(desiredHeight, downReference.y, Time.deltaTime * 10);
         head.position = new Vector3(head.position.x, desiredHeight, head.position.z);
         if (Math.Abs(desiredHeight - downReference.y) < 1)
            GoDown();
      }
      else if (state == State.Up)
      { 
            desiredHeight = Mathf.Lerp(desiredHeight, upReference.y, Time.deltaTime * 10);
            head.position = new Vector3(head.position.x, desiredHeight, head.position.z);
      }
   }

   private IEnumerator Stun()
   {
      state = State.Stun;
      yield return new WaitForSeconds(stunTime);
      state = State.Waiting;
   }

   private void OnTriggerEnter(Collider other)
   {
      if (other.gameObject.GetComponent<DinoBasics>() && state == State.Waiting)
      {
         dinoTrapped = other.gameObject.GetComponent<DinoBasics>();
         state = State.Down;
      }
   }

   private void GoUp()
   {
      state = State.Up;
     headCollider.enabled = true;
     
   }

   public void Release()
   {
      StartCoroutine(Stun());
      headCollider.enabled = false;
      if (dinoTrapped != null)
         dinoTrapped.DinoWake();
   }

   private void GoDown()
   {
      if (dinoTrapped == null)
      {
         GoUp();
         return;
      }

      dinoTrapped.DinoSleep();
      dinoTrapped.transform.SetParent(head);
      dinoTrapped.transform.position = head.position;

      GoUp();
   }
}
