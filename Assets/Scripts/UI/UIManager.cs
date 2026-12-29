using System;
using System.Collections.Generic;
using SkillTree;
using UnityEngine;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private ScriptableObjectLibrary skillLibrary;
    [SerializeField] ScriptableSkill selectedSkill;
    
    [SerializeField] private VisualTreeAsset uiSkillButton;
    //private List<UISkillButton> skillButtons;
    
    private SkillManager skillManager;
    public SkillManager SkillManager => skillManager;

    public ScriptableSkill Skill => selectedSkill;
    
    private UIDocument uiDocument;
    public UIDocument UIDocument => uiDocument;

    private List<UISkillButton> _skillButtons = new List<UISkillButton>();

    public Action OnSkillSelected;
    
    
    private void Awake()
    {
        uiDocument = GetComponent<UIDocument>();
        skillManager = SkillManager.Instance;
    }
    
    private void OnEnable()
    {
        if (skillManager == null)
            skillManager = SkillManager.Instance;
        
        UISkillButton.OnSkillButtonClick += SelectSkill;
        if (skillManager != null)
        {
            skillManager.OnDinoCoinsChanged += RefreshAllButtons;
        }
    }
    
    private void OnDisable()
    {
        UISkillButton.OnSkillButtonClick -= SelectSkill;
        if (skillManager != null)
        {
            skillManager.OnDinoCoinsChanged -= RefreshAllButtons;
        }
    }
    
    private void Start()
    {
        BuildSkillTreeUI();
        RefreshAllButtons();
    }

    private void BuildSkillTreeUI()
    {
        if (skillLibrary == null || uiDocument == null) return;

        VisualElement root = uiDocument.rootVisualElement;
        _skillButtons.Clear();

        // 1. DINOS
        PopulateBranch(root, "DinoParty", skillLibrary.GetSkillsByBranch(SkillBranch.DinoParty));
        PopulateBranch(root, "DinCoin", skillLibrary.GetSkillsByBranch(SkillBranch.DinCoin));
        PopulateBranch(root, "Shinysaur", skillLibrary.GetSkillsByBranch(SkillBranch.Shinysaur));

        // 2. CLEP
        PopulateBranch(root, "ZoubleJump", skillLibrary.GetSkillsByBranch(SkillBranch.ZoubleJump));
        PopulateBranch(root, "Zrun", skillLibrary.GetSkillsByBranch(SkillBranch.Zrun));
        PopulateBranch(root, "ClepRezcue", skillLibrary.GetSkillsByBranch(SkillBranch.ClepRezcue));

        // 3. GUN
        PopulateBranch(root, "Capazity", skillLibrary.GetSkillsByBranch(SkillBranch.Capazity));
        PopulateBranch(root, "GunLazer", skillLibrary.GetSkillsByBranch(SkillBranch.GunLazer));
        PopulateBranch(root, "GunView", skillLibrary.GetSkillsByBranch(SkillBranch.GunView));

        // 4. RUN
        PopulateBranch(root, "ZaveThem", skillLibrary.GetSkillsByBranch(SkillBranch.ZaveThem));
        PopulateBranch(root, "Time", skillLibrary.GetSkillsByBranch(SkillBranch.Time));
    }

    private void PopulateBranch(VisualElement root, string containerName, List<ScriptableSkill> skills)
    {
        VisualElement container = root.Q<VisualElement>(containerName);
        if (container == null)
        {
            Debug.LogWarning($"No se encontró el contenedor '{containerName}' en el UXML.");
            return;
        }
        string tiersEncontrados = string.Join(", ", skills.ConvertAll(s => $"{s.skillName}(T{s.skillTier})"));
        Debug.Log($"Rama [{containerName}] -> {skills.Count} skills: {tiersEncontrados}");
        container.Clear();

        foreach (ScriptableSkill skill in skills)
        {
            VisualElement buttonInstance = uiSkillButton.Instantiate();
            buttonInstance.style.flexShrink = 1;
            buttonInstance.style.maxHeight = new Length(100f / Mathf.Max(1, skills.Count), LengthUnit.Percent);
            Button b = buttonInstance.Q<Button>("SkillBtn");

            if (b == null)
            {
                Debug.LogError("No se encontró un Button llamado 'SkillBtn' dentro de SkillButton.uxml");
                return;
            }

            b.text = $"T{skill.skillTier}";

            UISkillButton skillBtn = new UISkillButton(b, skill);
            _skillButtons.Add(skillBtn);

            container.Add(buttonInstance);
        }

    }
    
    public void SelectSkill(ScriptableSkill newSkill)
    {
        selectedSkill = newSkill;
        foreach (UISkillButton btn in _skillButtons)
        {
            btn.SetSelected(btn._skill == selectedSkill);
        }
        OnSkillSelected?.Invoke();
    }

    public void RefreshAllButtons()
    {
        if (skillManager == null)
            skillManager = SkillManager.Instance;

        if (skillManager == null) return;

        foreach (UISkillButton btn in _skillButtons)
        {
            bool unlocked = skillManager.IsSkillUnlocked(btn._skill);
            bool preReqs = skillManager.PreReqsMet(btn._skill);
            btn.VisualState(unlocked, preReqs);
        }
    }
}
