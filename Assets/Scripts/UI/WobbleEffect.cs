using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class WobbleEffect : MonoBehaviour
{
    //PARA MARCO:
    //CUANDO QUIERAS Q EL EFECTO SE META EN EL JUGADOR, SOLO PON ESTA LINEA
    // WobbleEffect.Instance.TriggerDizzyForSeconds(3f);
    //SI LO QUIERES Q SEA DESDE QUE ESTA EN EL SITIO PON OTRA
    
    
    
    public static WobbleEffect Instance { get; private set; }

    [Header("Material")]
    public Material dizzyEffectMat;

    [Header("Wobble Settings")]
    [SerializeField] private float frequency = 4f;
    [SerializeField] private float maxAmplitude = 0.03f;
    [SerializeField] private float shiftSpeed = 6f;

    private bool _dizzyActive = false;
    private float _shift = 0f;
    private Coroutine _wobbleCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        ResetMaterial();
    }
    
    //esto es para testeo, quitar en la alpha
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
        {
            TriggerDizzyForSeconds(3f);
        }
    }
    
    private void OnDestroy()
    {
        ResetMaterial();
    }

    private void ResetMaterial()
    {
        if (dizzyEffectMat == null) return;
        dizzyEffectMat.SetFloat("frequency", frequency);
        dizzyEffectMat.SetFloat("amplitude", 0f);
        dizzyEffectMat.SetFloat("shift", 0f);
    }

    public void StartWobble()
    {
        if (dizzyEffectMat == null) return;

        _dizzyActive = true;
        if (_wobbleCoroutine != null) StopCoroutine(_wobbleCoroutine);
        _wobbleCoroutine = StartCoroutine(Wobble());
    }

    public void StopWobble()
    {
        _dizzyActive = false;
    }


    public void TriggerDizzyForSeconds(float duration)
    {
        StartWobble();
        CancelInvoke(nameof(StopWobble));
        Invoke(nameof(StopWobble), duration);
    }

    private IEnumerator Wobble()
    {
        dizzyEffectMat.SetFloat("frequency", frequency);
        float currentAmp = 0f;

        while (_dizzyActive)
        {
    
            currentAmp = Mathf.MoveTowards(currentAmp, maxAmplitude, Time.deltaTime * 0.1f);
            _shift += shiftSpeed * Time.deltaTime;

            dizzyEffectMat.SetFloat("amplitude", currentAmp);
            dizzyEffectMat.SetFloat("shift", _shift);
            yield return null;
        }

       
        while (currentAmp > 0.0001f)
        {
            currentAmp = Mathf.MoveTowards(currentAmp, 0f, Time.deltaTime * 0.1f);
            _shift += shiftSpeed * Time.deltaTime;

            dizzyEffectMat.SetFloat("amplitude", currentAmp);
            dizzyEffectMat.SetFloat("shift", _shift);
            yield return null;
        }

        ResetMaterial();
        _wobbleCoroutine = null;
    }
}