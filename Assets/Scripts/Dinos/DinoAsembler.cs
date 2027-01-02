using System;
using System.Collections.Generic;
using SkillTree;
using UnityEngine;
using Random = UnityEngine.Random;

public enum Rarities
{
   Ordinary,
   Odd,
   Strange,
   Insane,
   Majestic,
   Gold,
   Diamond,
   Galactical,
}


public class DinoAssembler : MonoBehaviour
{
   public static DinoAssembler Instance { get; private set; }
   
   [Header("Rarities")]
   [SerializeField] private List<Material> m_materials;
   [SerializeField, Min(0)] private List<float> m_multipliers;
   [SerializeField] private List<Material> m_outliner;
   [SerializeField, Range(0,100)] private int cameoChance;
   
   public float ordinaryChance = 50f;
   public float oddChance = 70f;
   public float strangeChance = 82f;
   public float insaneChance = 90f;
   public float majesticChance = 95f;
   public float goldChance = 98f;
   public float diamondChance = 99.5f;
   
   [Header("Refs")]
   private SkillManager _skillManager;

   private void Awake()
   {
      if (Instance != null && Instance != this)
      {
         Destroy(gameObject);
         return;
      }

      Instance = this;

      _skillManager = SkillManager.Instance;
   }

   public void Assemble(DinoBasics  dinoBasics, MeshRenderer rarityMesh, Transform outfitTransform)
   {
      RarityAssemble(dinoBasics, rarityMesh); 
      OutfitAssemble(outfitTransform);
   }

   private void RarityAssemble(DinoBasics dinoBasics,MeshRenderer rarityMesh)
   {
      float luckBonus = 0f;
      float valueMult = 1f;

      if (SkillManager.Instance != null)
      {
         luckBonus = SkillManager.Instance.dinoLuckBonus;
         valueMult = SkillManager.Instance.dinoValueMultiplier;
      }
      float chance = Mathf.Min(100f, Random.Range(0f, 100f) + luckBonus);
      
      Rarities rarity;
      if (chance < ordinaryChance)
         rarity = Rarities.Ordinary;
      else if (chance < oddChance)
         rarity = Rarities.Odd;
      else if (chance < strangeChance)
         rarity = Rarities.Strange;
      else if (chance < insaneChance)
         rarity = Rarities.Insane;
      else if (chance < majesticChance)
         rarity = Rarities.Majestic;
      else if (chance < goldChance)
         rarity = Rarities.Gold;
      else if (chance < diamondChance)
         rarity = Rarities.Diamond;
      else
         rarity = Rarities.Galactical;
      dinoBasics._rarity = rarity;
      int rarityIndex = (int)rarity;
      
      rarityMesh.materials = m_outliner[rarityIndex] != null ? new Material[] { m_materials[rarityIndex], m_outliner[rarityIndex] } : new Material[] { m_materials[rarityIndex] };
      float rarityMult = rarityIndex < m_multipliers.Count ? m_multipliers[rarityIndex] : 1f;
      dinoBasics.value = dinoBasics.value * rarityMult * valueMult;
   }
   
   public void AssembleSpecific(DinoBasics dinoBasics, Rarities rarity, MeshRenderer rarityMesh, Transform outfitTransform)
   {
      int rarityIndex = (int)rarity;
      dinoBasics._rarity = rarity;
      rarityMesh.materials = m_outliner[rarityIndex] != null ? new Material[] { m_materials[rarityIndex], m_outliner[rarityIndex] } : new Material[] { m_materials[rarityIndex] };
      float rarityMult = rarityIndex < m_multipliers.Count ? m_multipliers[rarityIndex] : 1f;
      dinoBasics.value *= rarityMult;
      OutfitAssemble(outfitTransform);
   }


   private void OutfitAssemble(Transform outfitTransform)
   {
      int chance = Random.Range(0, 100);
      outfitTransform.gameObject.SetActive(chance <= cameoChance);
   }
}
