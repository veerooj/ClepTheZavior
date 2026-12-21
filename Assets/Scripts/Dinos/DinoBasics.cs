using System.Collections;
using System.Collections.Generic;
using SkillTree;
using UnityEngine;

public class DinoBasics : MonoBehaviour
{
   [Header("Refs")]
   private SkillManager _skillManager;
   private Rigidbody _rigidbody;
   [SerializeField]private float movingCooldownMin,movingCooldownMax,rotateCooldownMin,rotateCooldownMax,rotatingForce, movingForce;
   [SerializeField] public int value;
   
   [Header("Golden Dino")]
   [SerializeField] private int goldenMultiplier = 3; 
   private bool _isGolden;
   
   private Coroutine coroutine;
   
   private void Awake()
   {
      _rigidbody = GetComponent<Rigidbody>();
   }
   
   private void Start()
   {
      ApplySkillTreeStats();
      coroutine=StartCoroutine(Moving());
   }

   private void ApplySkillTreeStats()
   {
      if (_skillManager != null)
      {
         value += Mathf.RoundToInt(SkillManager.Instance.dinoValue);
         if (SkillManager.Instance.dinoGoldenChance > 0f)
         {
            float roll = Random.Range(0f, 100f);
            if (roll <= SkillManager.Instance.dinoGoldenChance)
            {
               _isGolden = true;
               value *= goldenMultiplier;
            }
         }
      }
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
      _rigidbody.isKinematic = false;
      gameObject.layer = 7;
      StartCoroutine(Moving());

   }
}
