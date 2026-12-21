using UnityEngine;
using SkillTree;

public class DomePartsController : MonoBehaviour
{
    private void Start()
    {
        int unlockedParts = 0;

        if (SkillManager.Instance != null)
        {
            unlockedParts = SkillManager.Instance.domeParts;
        }
        
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(i < unlockedParts);
        }
    }
}
