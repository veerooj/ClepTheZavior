using System;
using UnityEngine;
using UnityEngine.UIElements;
using SkillTree;

public class DoorUnlockStation : MonoBehaviour
{
   [Header("Door")] [SerializeField] private GameObject door;
   [SerializeField] private int unlockCost;

   [Header("Refs")] [SerializeField] private UIDocument doorUIDoc;

   [Header("Interaction")] [SerializeField]
   private KeyCode interactionKey = KeyCode.E;

   private bool _playerInRange = false;
   private bool _isUIOpen = false;
   private bool _doorUnlocked = false;
   
   private VisualElement _root;
   private Label _messageLabel;
   private Label _errorLabel;
   private Button _buyButton;
   private Button _cancelButton;

   private void Start()
   {
      if (doorUIDoc!= null)
      {
         _root = doorUIDoc.rootVisualElement;
         _messageLabel = _root.Q<Label>("MessageLabel");
         _errorLabel = _root.Q<Label>("ErrorLabel");
         _buyButton = _root.Q<Button>("BuyButton");
         _cancelButton = _root.Q<Button>("CancelButton");

         if (_buyButton != null) _buyButton.clicked += OnBuyClicked;
         if (_cancelButton != null) _cancelButton.clicked += CloseUI;
         _root.style.display = DisplayStyle.None;
      }
   }

   private void Update()
   {
      if (_doorUnlocked || !_playerInRange) return;

      if (Input.GetKeyDown(interactionKey))
      {
         if (!_isUIOpen)
            OpenUI();
         else
            CloseUI();
      }
   }
   
   private void OpenUI()
   {
      if (_root == null) return;

      _isUIOpen = true;
      _root.style.display = DisplayStyle.Flex;

      if (_messageLabel != null)
         _messageLabel.text = $"Pay {unlockCost} Dino Coins to unlock this door?";

      if (_errorLabel != null)
         _errorLabel.style.display = DisplayStyle.None;
      
      UnityEngine.Cursor.lockState = CursorLockMode.None;
      UnityEngine.Cursor.visible = true;
   }
   
   public void CloseUI()
   {
      if (_root == null) return;

      _isUIOpen = false;
      _root.style.display = DisplayStyle.None;
      
      UnityEngine.Cursor.lockState = CursorLockMode.Locked;
      UnityEngine.Cursor.visible = false;
   }
   
   private void OnBuyClicked()
   {
      if (SkillManager.Instance == null)
      {
         Debug.LogWarning("DoorUnlockStation: No se encontró SkillManager.Instance.");
         return;
      }
      
      if (SkillManager.Instance.dinoCoins < unlockCost)
      {
         if (_errorLabel != null)
            _errorLabel.style.display = DisplayStyle.Flex;
         return;
      }
      SkillManager.Instance.GainDinoCoin(-unlockCost);
      
      if (door != null)
         Destroy(door);

      _doorUnlocked = true;
      CloseUI();
   }
   
   private void OnTriggerEnter(Collider other)
   {
      if (other.CompareTag("Player"))
         _playerInRange = true;
   }

   private void OnTriggerExit(Collider other)
   {
      if (other.CompareTag("Player"))
      {
         _playerInRange = false;
         if (_isUIOpen)
            CloseUI();
      }
   }
}


