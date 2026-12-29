using UnityEngine;
using SkillTree;

public class DomePartsController : MonoBehaviour
{
    private void Start()
    {
        UpdateDomeParts();
    }

    public void UpdateDomeParts()
    {
        int activeParts = 0;

        if (SkillManager.Instance != null)
        {
            activeParts = SkillManager.Instance.domeParts;
        }
        
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(i < activeParts);
        }
    }
}
