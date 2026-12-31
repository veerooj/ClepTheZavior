using System;
using SkillTree;
using UnityEngine;
using UnityEngine.UIElements;

public class BasketDino : MonoBehaviour
{
    public UIDocument UIDocument;
    private Label _dinoMoneyLabel;
    private void Start()
    {
        
        VisualElement root = UIDocument.rootVisualElement;
        _dinoMoneyLabel = root.Q<Label>("DinoCoins");
    }

    private void OnTriggerEnter(Collider other)
    {

        //other.GetComponent<GravityObject>()?.gameObject.SetActive(false);
        if (other.GetComponent<DinoBasics>())
        {
            SkillManager.Instance.GainDinoCoin(other.GetComponent<DinoBasics>().value);
            if (_dinoMoneyLabel != null)
                _dinoMoneyLabel.text = other.GetComponent<DinoBasics>().value.ToString();
            Destroy(other.gameObject);
        }
        else if (other.GetComponent<GravityObject>())
        {
            SkillManager.Instance.GainDinoCoin(other.GetComponent<GravityObject>().value);
            if (_dinoMoneyLabel != null)
                _dinoMoneyLabel.text = other.GetComponent<DinoBasics>().value.ToString();
            Destroy(other.gameObject);
        }
    }
}
