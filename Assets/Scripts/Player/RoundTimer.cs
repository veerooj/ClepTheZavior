using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using SkillTree;

public class RoundTimer : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float roundDuration = 120f;
    [SerializeField] private string skillTreeSceneName = "SkillTree";
    
    private float _timeRemaining;
    private bool _isPlayerInBase = false;
    private bool _roundEnded = false;
    
    private int _unbankedRoundCoins = 0;
    
    private void Start()
    {
        _timeRemaining = roundDuration;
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
        _roundEnded = true;

        if (SkillManager.Instance != null)
        {
            if (_isPlayerInBase)
            {
            
                SkillManager.Instance.GainDinoCoin(_unbankedRoundCoins);
            }
            else
            {
                /*float keepPercent = Mathf.Clamp01(SkillManager.Instance.playerDeathLoot / 100f);
                int rescuedCoins = Mathf.RoundToInt(_unbankedRoundCoins * keepPercent);

                if (rescuedCoins > 0)
                    SkillManager.Instance.GainDinoCoin(rescuedCoins);
                    */
            }
        }
        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(skillTreeSceneName);
    }
    
}
