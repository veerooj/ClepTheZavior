using System.Collections;
using System.Collections.Generic;
using SkillTree;
using UnityEngine;
public class DinoBasics : MonoBehaviour
{
   
   
   private SkillManager _skillManager;
   private Rigidbody _rigidbody;
   [SerializeField]private float movingCooldownMin,movingCooldownMax,rotateCooldownMin,rotateCooldownMax,rotatingForce, movingForce;
   [SerializeField] public float value;
   [SerializeField] private Color localColor;
   public bool shouldAssemble = true;
   public Rarities _rarity;
   [HideInInspector]
   public bool launched;
   
   private Coroutine coroutine;
   
   private void Awake()
   {
      _rigidbody = GetComponent<Rigidbody>();
   }
   
   private void Start()
   {
      if (shouldAssemble)
      {
         MeshRenderer rarityTransform = transform.GetChild(0).GetComponent<MeshRenderer>();
         DinoAssembler.Instance.Assemble(this, rarityTransform, transform.GetChild(1));
         rarityTransform.material.color += localColor;
      }

      coroutine=StartCoroutine(Moving());
   }
   private IEnumerator Moving()
   {
      float rand = Random.Range(movingCooldownMin,movingCooldownMax);
      yield return new WaitForSeconds(rand);
      _rigidbody.AddForce(transform.forward * movingForce, ForceMode.Impulse);
      coroutine= StartCoroutine(Rotating());
   }

   private IEnumerator Rotating()
   {
      float rand =  Random.Range(rotateCooldownMin,rotateCooldownMax);
      yield return new WaitForSeconds(rand);
      var randforce = Random.Range(-rotatingForce, rotatingForce);
      _rigidbody.AddTorque(transform.up * randforce, ForceMode.Impulse);
      coroutine=StartCoroutine(Moving());
   }

   public void OnStanding()
   {
      //_rigidbody.excludeLayers = 0;
      launched = false;
      coroutine= StartCoroutine(Moving());
   }

   public void DinoSleep()
   {
      if (coroutine != null)
         StopCoroutine(coroutine);
      _rigidbody.isKinematic = true;
      gameObject.layer = 0;
   }

   public void DinoWake()
   {
      if (coroutine != null) StopCoroutine(coroutine);
      _rigidbody.isKinematic = false;
      gameObject.layer = 7;
      coroutine = StartCoroutine(Moving());
   }
}
