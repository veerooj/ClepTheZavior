using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SkillTree
{
    [CreateAssetMenu(fileName = "New Skill", menuName = "Skills/New Skill")]
    public class ScriptableSkill : ScriptableObject
    {
        [Header("Category and Type")] public SkillSector sector;
        public SkillBranch branch;
        
        [Header("Data")]
        public List<UpgradeData> UpgradeData =  new List<UpgradeData>();
        public bool IsAbility;
        public string skillName;

        public bool overwriteDescription;
        [TextArea(1,4)] public string skillDescription;
        public Sprite skillIcon;
        public List<ScriptableSkill> SkillPrerequisites =  new List<ScriptableSkill>();
        public int skillTier;
        public int cost;
        
        private void OnValidate()
        {
            if (skillName == "") skillName = name;
            
            if (SkillPrerequisites != null)
                SkillPrerequisites.RemoveAll(p => p == null);

            sector = GetSectorFromBranch(branch);
            if (UpgradeData.Count == 0) return;
            if (overwriteDescription) return;

            GenerateDescription();

        }

        private SkillSector GetSectorFromBranch(SkillBranch skillBranch)
        {
            switch (skillBranch)
            {
                case SkillBranch.DinoParty:
                case SkillBranch.DinCoin:
                case SkillBranch.Shinysaur:
                    return SkillSector.Dinos;

                case SkillBranch.ZoubleJump:
                case SkillBranch.Zrun:
                case SkillBranch.ClepRezcue:
                    return SkillSector.Clep;

                case SkillBranch.Capazity:
                case SkillBranch.GunLazer:
                case SkillBranch.GunView:
                    return SkillSector.Gun;

                case SkillBranch.ZaveThem:
                case SkillBranch.Time:
                    return SkillSector.Run;

                default:
                    return SkillSector.Dinos;
            }
        }

        private void GenerateDescription()
        {
            if (IsAbility)
            {
                switch (UpgradeData[0].StatType)
                {
                    case StateTypes.playerDoubleJump:
                        skillDescription = $"{skillName} grants Clep the ability to jump 2 times on the air";
                        break;
                   
                }
            }
            
            else
            {
                StringBuilder sb = new StringBuilder();
                sb.Append($"{skillName} increases ");
                for (int i =0; i < UpgradeData.Count; i++)
                {
                    sb.Append(UpgradeData[i].StatType.ToString());
                    sb.Append(" by ");
                    sb.Append(UpgradeData[i].skillIncreaseAmount.ToString());
                    if (i == UpgradeData.Count - 2) sb.Append(" and ");
                    sb.Append(i  < UpgradeData.Count - 1 ? ", " : ".");
                }
                
                skillDescription = sb.ToString();
                
            }
        }
    }
    
    public enum SkillSector
    {
        Dinos,
        Clep,
        Gun,
        Run
    }
    
    public enum SkillBranch
    {
        // Dinos
        DinoParty,
        DinCoin,
        Shinysaur,
        // Clep
        ZoubleJump,
        Zrun,
        ClepRezcue,
        // Gun
        Capazity,
        GunLazer,
        GunView,
        // Run
        ZaveThem,
        Time
    }
    
    [System.Serializable]
    public class UpgradeData
    {
        public StateTypes StatType;
        public float skillIncreaseAmount; // <-- CAMBIADO DE int A float para aceptar 1.2, 1.5, 0.2...
        public bool isMultiplier;// <-- true si multiplica (ej. 1.5x), false si es valor plano/booleano (ej. 1)
    }
    }

    public enum StateTypes
    {
        dinosPerNest,
        dinoValue,
        dinoShinyChance,
        playerDoubleJump,
        playerCanRun,
        playerStaminaMultiplier,
        playerDeathLoot,
        gunCapacity,
        gunLazerLength,
        gunViewWidth,
        domeParts,
        roundTimeMultiplier
    }

