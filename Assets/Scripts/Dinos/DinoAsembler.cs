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
   [SerializeField, Range(0,100)] private int cameoChance;
   public float ordinaryChance;
   public float oddChance;
   public float strangeChance;
   public float insaneChance;
   public float majesticChance;
   public float goldChance;
   public float diamondChance;
   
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

   public void Assemble(DinoBasics  dinoBasics, Transform rarityTransform, Transform outfitTransform)
   {
      RarityAssemble(dinoBasics, rarityTransform); 
      OutfitAssemble(outfitTransform);
   }

   private void RarityAssemble(DinoBasics dinoBasics,Transform rarityTransform )
   {
         int chance = Random.Range(0, 101);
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
         int rarityIndex = (int)rarity;
      rarityTransform.GetComponent<MeshRenderer>().material = m_materials[rarityIndex];
      dinoBasics.value *= m_multipliers[rarityIndex];
   }

   private void OutfitAssemble(Transform outfitTransform)
   {
      int chance = Random.Range(0, 100);
      outfitTransform.gameObject.SetActive(chance <= cameoChance);
   }
}
