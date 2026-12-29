
using System;
using SkillTree;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform planetCenter;
    private SkillManager _skillManager;

    [Header("Movement")]
    [SerializeField, Range(1f, 10f)]
    private float moveSpeed = 5f;
    [SerializeField, Range(1f, 20f)]
    private float sprintSpeed = 8f;
    private float _speedMultiplier = 1f;
    private bool _isSprinting;
    [Header("Stamina")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrain = 20f;
    [SerializeField] private float staminaRegeneration = 15f;
    [SerializeField] private float staminaRegenDelay = 1f;

    private float _currentStamina;
    private float _staminaRegenTimer;

    [Header("Rotation")]
    [SerializeField, Range(20f, 360f)]
    private float rotationSpeed = 180f;

    [SerializeField] private float rotationAngleLimit = 40f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private int jumpBufferFrames = 10;
    private bool _hasDoubleJump;
    private int _jumpsLeft;

    [Header("Ground Check")]
    [SerializeField] private float groundCheckDistance = 0.2f;
    [SerializeField] private LayerMask groundLayers = ~0;

    [Header("Look Inversion")]
    [SerializeField] private bool isXInverted;
    [SerializeField] private bool isYInverted;

    private Rigidbody _rb;

    private Vector2 _moveInput;
    private Vector2 _lookInput;

    private bool _jumpRequested;
    private int _jumpBufferFrameCount;
    private bool _isGrounded;

    private int _xInversion => isXInverted ? -1 : 1;
    private int _yInversion => isYInverted ? -1 : 1;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();

        _rb.useGravity = false;
        _rb.freezeRotation = true;
        _rb.interpolation = RigidbodyInterpolation.Interpolate;

        if (cameraTransform == null)
        {
            Camera playerCamera = GetComponentInChildren<Camera>();

            if (playerCamera != null)
                cameraTransform = playerCamera.transform;
        }
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Start()
    {
        if (_skillManager != null)
        {
            _hasDoubleJump = SkillManager.Instance.isDoubleJump;
        }
        _currentStamina = maxStamina;
    }

    private void Update()
    {
        _moveInput = InputManager.Instance.GetMoveInput();
        _lookInput = InputManager.Instance.GetLookInput();
        HandleStamina();
        UpdateJumpBuffer();
        ApplyCameraRotation();
    }

    private void FixedUpdate()
    {
        if (planetCenter == null)
            return;

        Vector3 upDirection =
            (transform.position - planetCenter.position).normalized;

        CheckGrounded(upDirection);
        ApplyMovement(upDirection);
        ApplyJump(upDirection);
    }

    private void ApplyCameraRotation()
    {
        if (!cameraTransform)
            return;

        float yaw =
            _lookInput.x * _xInversion * rotationSpeed * Time.deltaTime;

        float pitch =
            -_lookInput.y * _yInversion * rotationSpeed * Time.deltaTime;

        transform.Rotate(Vector3.up, yaw, Space.Self);

        Vector3 angles = cameraTransform.localEulerAngles;

        float currentPitch = angles.x > 180f
            ? angles.x - 360f
            : angles.x;

        currentPitch += pitch;

        currentPitch = Mathf.Clamp(
            currentPitch,
            -rotationAngleLimit,
            rotationAngleLimit
        );

        cameraTransform.localEulerAngles =
            new Vector3(currentPitch, 0f, 0f);
    }

    private void ApplyMovement(Vector3 upDirection)
    {
        Vector3 moveDirection = transform.right * _moveInput.x + transform.forward * _moveInput.y;

        moveDirection = Vector3.ProjectOnPlane(moveDirection, upDirection);

        if (moveDirection.sqrMagnitude > 1f) moveDirection.Normalize();

        Vector3 velocity = _rb.linearVelocity;

        Vector3 radialVelocity = Vector3.Project(velocity, upDirection);

        float currentSpeed = (_isSprinting ? sprintSpeed : moveSpeed) * _speedMultiplier;
        Vector3 tangentVelocity = moveDirection * currentSpeed;

        _rb.linearVelocity = tangentVelocity + radialVelocity;
    }
    private void HandleStamina()
    {
        if (_isSprinting && _currentStamina > 0f)
        {
            _currentStamina -= staminaDrain * Time.deltaTime;
            _staminaRegenTimer = staminaRegenDelay;
            if (_currentStamina <= 0f)
            {
                _currentStamina = 0f;
                _isSprinting = false;
            }
        }
        else
        {
            if (_staminaRegenTimer > 0f)
            {
                _staminaRegenTimer -= Time.deltaTime;
            }
            else
            {
                _currentStamina += staminaRegeneration * Time.deltaTime;
                _currentStamina = Mathf.Clamp(_currentStamina, 0f, maxStamina);
            }
        }
    }
    public void SetSpeedMultiplier(float multiplier)
    {
        _speedMultiplier = multiplier;
    }

    private void ApplyJump(Vector3 upDirection)
    {
        if (!_isGrounded || !_jumpRequested)
            return;

        if (_isGrounded)
        {
            _jumpRequested = false;
            _jumpBufferFrameCount = 0;
            _jumpsLeft = _hasDoubleJump ? 1 : 0;
            _rb.AddForce(upDirection * jumpForce, ForceMode.VelocityChange);
        }
        else if (_jumpsLeft > 0)
        {
            _jumpRequested = false;
            _jumpBufferFrameCount = 0;
            _jumpsLeft--;
            
            Vector3 radialVel = Vector3.Project(_rb.linearVelocity, upDirection);
            _rb.linearVelocity -= radialVel;

            _rb.AddForce(upDirection * jumpForce, ForceMode.VelocityChange);
        }
        
        
    }

    private void UpdateJumpBuffer()
    {
        if (!_jumpRequested)
            return;

        _jumpBufferFrameCount++;

        if (_jumpBufferFrameCount > jumpBufferFrames)
        {
            _jumpRequested = false;
            _jumpBufferFrameCount = 0;
        }
    }

    private void CheckGrounded(Vector3 upDirection)
    {
        Vector3 origin = _rb.position;

        float radius = 0.3f;
        CapsuleCollider capsule = GetComponent<CapsuleCollider>();

        if (capsule)
            radius = capsule.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.z);

        float castRadius = Mathf.Max(0.05f, radius * 0.9f);

        _isGrounded = Physics.SphereCast(origin, castRadius, -upDirection, out _, groundCheckDistance + castRadius, groundLayers, QueryTriggerInteraction.Ignore
        );
    }

    private void OnEnable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.Jump += OnJump;

            InputManager.Instance.SprintPerformed += OnSprint;
            InputManager.Instance.SprintCancelled += OnSprintCancel;
        }
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.Jump -= OnJump;

            InputManager.Instance.SprintPerformed -= OnSprint;
            InputManager.Instance.SprintCancelled -= OnSprintCancel;
        }
    }
    private void OnSprint()
    {
        if (_currentStamina > 0f)
            _isSprinting = true;
    }

    private void OnSprintCancel()
    {
        _isSprinting = false;
    }

    private void OnJump()
    {
        _jumpRequested = true;
        _jumpBufferFrameCount = 0;
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Spore"))
        {
            Debug.Log("Spora!");
        }
    }
}
