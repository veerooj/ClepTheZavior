using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;


namespace SkillTree
{
    public class SkillManager : MonoBehaviour
    {
        public static SkillManager Instance { get; private set; }
   
        [SerializeField] private float startingDinoCoins = 50f;
        private float _dinoCoins;
        
        // DINOS (multiplicadores empiezan en 1f)
        private float _dinosPerNestMultiplier = 1f;
        private float _dinoValueMultiplier = 1f;
        private float _dinoShinyMultiplier = 1f;

        // CLEP
        private int _playerDoubleJump = 0;
        private int _playerCanRun = 0;
        private float _playerStaminaMultiplier = 1f;
        private float _playerDeathLootRatio = 0f; // 0.2, 0.4, 0.6

        // GUN (multiplicadores empiezan en 1f)
        private float _gunCapacityMultiplier = 1f;
        private float _gunLazerMultiplier = 1f;
        private float _gunViewMultiplier = 1f;

        // RUN
        private int _domeParts = 0; // 1, 2, 3, 4, 5
        private float _roundTimeMultiplier = 1f; // 1.5, 1.75, 2.0, 2.5

        public float dinosPerNestMultiplier => _dinosPerNestMultiplier;
        public float dinoValueMultiplier => _dinoValueMultiplier;
        public float dinoShinyMultiplier => _dinoShinyMultiplier;

        public float dinoLuckBonus
        {
            get
            {
                if (_dinoShinyMultiplier <= 1f) return 0f;
                // Tier 1 (1.5x) -> +4 pts | Tier 3 (2.5x) -> +9 pts | Tier 6 (5.0x) -> +16 pts
                return (_dinoShinyMultiplier - 1f) * 4f;
            }
        }

        public bool isDoubleJump => _playerDoubleJump > 0;
        public bool canRun => _playerCanRun > 0;
        public float playerStaminaMultiplier => _playerStaminaMultiplier;
        public float playerDeathLootRatio => _playerDeathLootRatio;

        public float gunCapacityMultiplier => _gunCapacityMultiplier;
        public float gunLazerMultiplier => _gunLazerMultiplier;
        public float gunViewMultiplier => _gunViewMultiplier;

        public int domeParts => _domeParts;
        public float roundTimeMultiplier => _roundTimeMultiplier;

        public float dinoCoins => _dinoCoins;
        public UnityAction OnDinoCoinsChanged;
        
        private List<ScriptableSkill> _unlockedSkills = new List<ScriptableSkill>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            _dinoCoins = startingDinoCoins;
        }

        public void GainDinoCoin(float value) //this is placeholder until we get the dinos thingy 
        {
            _dinoCoins += value;
            OnDinoCoinsChanged?.Invoke();
        }

        public bool canAffordSkill(ScriptableSkill skill) => _dinoCoins >= skill.cost;
        public bool IsSkillUnlocked(ScriptableSkill skill) => _unlockedSkills.Contains(skill);
        
        public bool PreReqsMet(ScriptableSkill skill)
        {
            if (skill == null) return false;
            if (skill.SkillPrerequisites == null || skill.SkillPrerequisites.Count == 0) return true;
            foreach (ScriptableSkill prereq in skill.SkillPrerequisites)
            {
                if (prereq != null && !_unlockedSkills.Contains(prereq)) return false;
            }
            return true;
        }

        public void UnlockSkill(ScriptableSkill skill)
        {
            if (skill == null || IsSkillUnlocked(skill) || !canAffordSkill(skill) || !PreReqsMet(skill)) return;

            ModifyStats(skill);
            _unlockedSkills.Add(skill);
            _dinoCoins -= skill.cost;
            OnDinoCoinsChanged?.Invoke();
            
        }

        private void ModifyStats(ScriptableSkill skill)
        {
            foreach (UpgradeData data in skill.UpgradeData)
            {
                switch (data.StatType)
                {
                    case StateTypes.dinosPerNest:
                        _dinosPerNestMultiplier = data.skillIncreaseAmount;
                        break;
                    case StateTypes.dinoValue:
                        _dinoValueMultiplier = data.skillIncreaseAmount;
                        break;
                    case StateTypes.dinoShinyChance:
                        _dinoShinyMultiplier = data.skillIncreaseAmount;
                        break;
                    case StateTypes.playerDoubleJump:
                        _playerDoubleJump = Mathf.RoundToInt(data.skillIncreaseAmount);
                        break;
                    case StateTypes.playerCanRun:
                        _playerCanRun = Mathf.RoundToInt(data.skillIncreaseAmount);
                        break;
                    case StateTypes.playerStaminaMultiplier:
                        _playerStaminaMultiplier = data.skillIncreaseAmount;
                        break;
                    case StateTypes.playerDeathLoot:
                        _playerDeathLootRatio = data.skillIncreaseAmount;
                        break;
                    case StateTypes.gunCapacity:
                        _gunCapacityMultiplier = data.skillIncreaseAmount;
                        break;
                    case StateTypes.gunLazerLength:
                        _gunLazerMultiplier = data.skillIncreaseAmount;
                        break;
                    case StateTypes.gunViewWidth:
                        _gunViewMultiplier = data.skillIncreaseAmount;
                        break;
                    case StateTypes.domeParts:
                        _domeParts = Mathf.RoundToInt(data.skillIncreaseAmount);
                        break;
                    case StateTypes.roundTimeMultiplier:
                        _roundTimeMultiplier = data.skillIncreaseAmount;
                        break;
                }
            }
        }
        
        
    
    }
}

