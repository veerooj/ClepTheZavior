using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using SkillTree;

public class RoundTimer : MonoBehaviour
{
    public static RoundTimer Instance { get; private set; }
    
    [Header("Settings")]
    [SerializeField] private float roundDuration = 120f;
    [SerializeField] private string skillTreeSceneName = "SkillTree";
    
    private float _timeRemaining;
    private float _totalDuration;
    private bool _isPlayerInBase = false;
    private bool _roundEnded = false;
    private int _unbankedRoundCoins = 0;
    
    public float TimeRemaining => _timeRemaining;
    public float RoundProgress => _totalDuration > 0f ? 1f - Mathf.Clamp01(_timeRemaining / _totalDuration) : 0f;
    public int UnbankedCoins => _unbankedRoundCoins;
    public bool IsPlayerInBase => _isPlayerInBase;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    
    private void Start()
    {
        _totalDuration = roundDuration;
        if (SkillManager.Instance != null)
            _totalDuration *= SkillManager.Instance.roundTimeMultiplier;

        _timeRemaining = _totalDuration;
    }

    private void Update()
    {
        if (_roundEnded) return;

        _timeRemaining -= Time.deltaTime;

        if (_timeRemaining <= 0f)
        {
            _timeRemaining = 0f;
            FinishRound();
        }
    }
    
    public void AddRoundCoins(int amount)
    {
        _unbankedRoundCoins += amount;
    }
    public void SetPlayerInBase(bool inBase)
    {
        _isPlayerInBase = inBase;
    }
    
    private void FinishRound()
    {
        if (_roundEnded) return;
        _roundEnded = true;

        if (SkillManager.Instance != null)
        {
            if (_isPlayerInBase)
            {
                SkillManager.Instance.GainDinoCoin(_unbankedRoundCoins);
            }
            else
            {
                int rescuedCoins = Mathf.RoundToInt(_unbankedRoundCoins * SkillManager.Instance.playerDeathLootRatio);
                if (rescuedCoins > 0)
                    SkillManager.Instance.GainDinoCoin(rescuedCoins);
            }
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(skillTreeSceneName);
    }
    
}
