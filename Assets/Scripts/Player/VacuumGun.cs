
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using TMPro;
using SkillTree;

public class VacuumGun : MonoBehaviour
{
    [Header("References")]
    public Transform m_raycastSpot;
    public Transform m_suctionPoint;
    public AudioSource m_audioSource;
    [SerializeField] private GameObject m_suction;
    [Header("Vacuum Settings")]
    public float m_suctionRadius = 8f;
    public float m_suctionForce = 30f;
    public float m_suctionMaxSpeed = 15f;
    public float m_collectDistance = 0.5f;
    public float m_suctionAngle = 45f;
    private Coroutine m_fireCoroutine;
    private bool doingSomething = false;
    [Header("Inventory")]
    public int m_maxCapacity = 10;
    private int m_currentCapacity;
    [Header("Cooldown")]
    [SerializeField] private float m_overflowCooldown = 3f;
    private bool m_isOverflowing = false;
    private bool m_isOnCooldown = false;
    [Header("Ejection")]
    public float m_ejectForce = 15f;

    [Header("Text")] 
    [SerializeField] private TextMeshProUGUI m_text;
    [Header("Detection")]
    public LayerMask m_suckableLayer;
    private bool m_isSucking;
    private List<Rigidbody> m_objectsBeingSucked = new List<Rigidbody>();
    private List<Rigidbody> m_storedObjects = new List<Rigidbody>();
    private void Awake()
    {
        if (m_audioSource == null)
            m_audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (m_raycastSpot == null && Camera.main != null)
            m_raycastSpot = Camera.main.transform;
        if (SkillManager.Instance != null)
        {
            m_maxCapacity = Mathf.RoundToInt(m_maxCapacity * SkillManager.Instance.gunCapacityMultiplier);
            m_suctionRadius *= SkillManager.Instance.gunLazerMultiplier;
            m_suctionAngle *= SkillManager.Instance.gunViewMultiplier;
        }
        UIRefresh();
    }

    private void Update()
    {
        if (m_isSucking)
            Vacuum();
    }

    private void FixedUpdate()
    {
        if (m_isSucking)
            AttractObjects();
    }
    
    private void Vacuum()
    {
        if (GetCurrentCapacity() >= m_maxCapacity)
            return;

        Collider[] objects = Physics.OverlapSphere(m_suctionPoint.position, m_suctionRadius, m_suckableLayer);

        foreach (Collider col in objects)
        {
            if (GetCurrentCapacity() >= m_maxCapacity)
                break;

            Rigidbody rb = col.attachedRigidbody;
            if (rb == null) continue;
            DinoBasics dino =  rb.GetComponent<DinoBasics>();
            if (!rb.gameObject.activeInHierarchy) continue;
            if (m_objectsBeingSucked.Contains(rb)) continue;
            if (m_storedObjects.Contains(rb)) continue;

            Vector3 direction = rb.position - m_raycastSpot.position;
            float angle = Vector3.Angle(m_raycastSpot.forward, direction);

            if (angle > m_suctionAngle / 2f)
                continue;

            GravityObject gravityObject = rb.GetComponent<GravityObject>();

            if (gravityObject == null) continue;
            m_objectsBeingSucked.Add(rb);
        }
    }
    private void AttractObjects()
    {
        for (int i = m_objectsBeingSucked.Count - 1; i >= 0; i--)
        {
            Rigidbody rb = m_objectsBeingSucked[i];
            if (rb == null)
            {
                m_objectsBeingSucked.RemoveAt(i);
                continue;
            }

            Vector3 direction = m_suctionPoint.position - rb.position;
            float distance = direction.magnitude;

            if (distance <= m_collectDistance)
            {
                GravityObject gravityObject = rb.GetComponent<GravityObject>();

                if (gravityObject == null)
                {
                    m_objectsBeingSucked.RemoveAt(i);
                    continue;
                }

                int cost = gravityObject.capacityCost;

                m_objectsBeingSucked.RemoveAt(i);
                
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;

                    rb.gameObject.SetActive(false);

                    m_currentCapacity += cost;
                    m_storedObjects.Add(rb);
                    if (rb.gameObject.activeInHierarchy)
                    {
                        m_storedObjects.RemoveAt(i);
                        continue;
                    }

                    if (m_currentCapacity > m_maxCapacity && !m_isOverflowing)
                    {
                        m_isOverflowing = true;
                        m_isSucking = false;
                        doingSomething = true;
                        m_suction.SetActive(false);
                        StartCoroutine(WaitBetweenLaunch(m_maxCapacity));
                    }

                UIRefresh();
                continue;
            }

            rb.AddForce(direction.normalized * m_suctionForce, ForceMode.Acceleration);
            if (!rb.isKinematic)
                rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, m_suctionMaxSpeed);
        }
    }

    private void UIRefresh()
    {
        m_text.text = m_currentCapacity+"/"+ m_maxCapacity;
        if (m_isOnCooldown)
        {
            m_text.color = Color.crimson;
            m_text.text = "X-X";
        }
        else if (m_currentCapacity == m_maxCapacity)
        {
            m_text.color = Color.crimson;
            m_text.fontSize = 28;
            m_text.text = "Full!";
        }
        else if (m_currentCapacity > m_maxCapacity)
        {
            m_text.color = Color.red;
            m_text.fontSize = 37;
            m_text.text = ">_<";
        }
        else if (m_currentCapacity < m_maxCapacity && m_text.color != Color.lawnGreen)
        {
            if (!Mathf.Approximately(m_text.fontSize, 28))
                m_text.fontSize = 28;
            m_text.color = Color.lawnGreen;
        }
    }
    
    private void Eject()
    {
        if (m_storedObjects.Count <= 0)
            return;
        int index = m_storedObjects.Count - 1;
        Rigidbody rb = m_storedObjects[index];
        if (rb == null)
        {
            m_storedObjects.RemoveAt(index);
            return;
        }
        rb.gameObject.SetActive(true);
        rb.position = m_suctionPoint.position;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        var basics = rb.gameObject.GetComponent<DinoBasics>();
        if (basics != null) basics.launched = true;
        rb.AddForce(m_raycastSpot.forward * m_ejectForce, ForceMode.Impulse);
        m_currentCapacity -= m_storedObjects[index].GetComponent<GravityObject>().capacityCost;
        m_storedObjects.RemoveAt(index);
        UIRefresh();
    }
    
    private void OnSuckPerformed()
    {
        if (doingSomething || m_isOnCooldown|| m_isOverflowing) return;
        m_isSucking = true;
        doingSomething = true;
        if (m_suction.activeInHierarchy) return;
        m_suction.SetActive(true);
    }

    private void OnSuckCancelled()
    {
        m_isSucking = false;
        for (int i = m_objectsBeingSucked.Count - 1; i >= 0; i--)
        {
            m_objectsBeingSucked.RemoveAt(i);
        }
        doingSomething = false;
        m_suction.SetActive(false);
    }

    private void OnFirePerformed()
    {
        if (doingSomething|| m_isOnCooldown|| m_isOverflowing) return;
        m_fireCoroutine = StartCoroutine(WaitBetweenLaunch(0));
        doingSomething = true;
    }

    private void OnFireCancelled()
    {
        doingSomething = false;
        if (m_fireCoroutine != null)
        {
            StopCoroutine(m_fireCoroutine);
            m_fireCoroutine = null;
        }
        doingSomething = false;
    }

    private void OnEnable()
    {
        InputManager.Instance.SuckPerformed += OnSuckPerformed;
        InputManager.Instance.SuckCancelled += OnSuckCancelled;
        InputManager.Instance.FirePerformed += OnFirePerformed;
        InputManager.Instance.FireCancelled += OnFireCancelled;
    }

    private void OnDisable()
    {
        InputManager.Instance.SuckPerformed -= OnSuckPerformed;
        InputManager.Instance.SuckCancelled -= OnSuckCancelled;
        InputManager.Instance.FirePerformed -= OnFirePerformed;
        InputManager.Instance.FireCancelled -= OnFireCancelled;
    }
    public int GetCurrentCapacity()
    {
        int capacity = m_currentCapacity;

        foreach (Rigidbody rb in m_objectsBeingSucked)
        {
            if (rb == null) continue;

            GravityObject gravityObject = rb.GetComponent<GravityObject>();

            if (gravityObject != null)
                capacity += gravityObject.capacityCost;
        }

        return capacity;
    }
    public int GetStoredObjects()
    {
        return m_storedObjects.Count;
    }

    public bool IsInventoryFull()
    {
        return GetCurrentCapacity() >= m_maxCapacity;
    }
    
    private void OnDrawGizmosSelected()
    {
            if (m_raycastSpot == null)
                return;

            Gizmos.color = Color.cyan;

            Vector3 origin = m_raycastSpot.position;
            Vector3 forward = m_raycastSpot.forward;

            float halfAngle = m_suctionAngle / 2f;

            Vector3 left = Quaternion.Euler(0, -halfAngle, 0)
                           * forward;

            Vector3 right = Quaternion.Euler(0, halfAngle, 0)
                            * forward;

            Gizmos.DrawRay(origin, left * m_suctionRadius);
            Gizmos.DrawRay(origin, right * m_suctionRadius);
            Gizmos.DrawWireSphere(origin, m_suctionRadius);
        
    }

    private IEnumerator WaitBetweenLaunch(int desiredInt)
    {
        if (desiredInt != 0)
        {
            yield return new WaitForSeconds(1);
            m_isOnCooldown = true;
        }

        while (m_currentCapacity > desiredInt)
        {
            Eject();
            yield return new WaitForSeconds(0.1f);
        }

        if (desiredInt != 0)
        {
            UIRefresh();
            yield return new WaitForSeconds(m_overflowCooldown);
            m_isOnCooldown = false;
            m_isOverflowing = false;
            doingSomething = false;
            UIRefresh();

        }
    }
}
