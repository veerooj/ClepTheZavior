
using System.Collections;
using UnityEngine;

public class DinoTrap : MonoBehaviour
{
    private static readonly int State1 = Animator.StringToHash("state");

    private enum State
    {
        Up,
        Down,
        Stun,
        Ready,
        Waiting
    }

    private State state = State.Ready;
    [SerializeField] private Transform head;
    [SerializeField] private float stunTime = 2f;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private LayerMask m_suckableLayer;

    private Collider headCollider;
    private Vector3 upReference;
    private Vector3 downReference;

    private float desiredHeight;
    private DinoBasics dinoTrapped;
    private Animator animator;

    private Transform originalParent;

    private void Start()
    {
        if (head == null)
        {
            enabled = false;
            return;
        }

        upReference = head.position;
        downReference = transform.position;
        desiredHeight = head.position.y;

        headCollider = head.GetComponent<Collider>();
        animator = head.GetComponent<Animator>();
        animator.GetInteger(State1);

    }

    private void Update()
    {
        if (state == State.Down)
        {
            desiredHeight = Mathf.MoveTowards(desiredHeight, downReference.y, moveSpeed * Time.deltaTime);

            head.position = new Vector3(head.position.x, desiredHeight, head.position.z);

            if (Mathf.Approximately(desiredHeight, downReference.y))
                GoDown();
        }
        else if (state == State.Up)
        {
            desiredHeight = Mathf.MoveTowards(desiredHeight, upReference.y, moveSpeed * Time.deltaTime);

            head.position = new Vector3(head.position.x, desiredHeight, head.position.z);

            if (Mathf.Approximately(desiredHeight, upReference.y))
            {
                state = State.Waiting;

                if (animator != null)
                    animator.SetInteger(State1, 2);
            }
        }
    }

    private IEnumerator Stun()
    {
        state = State.Stun;
        
        animator.SetInteger(State1, 3);

        yield return new WaitForSeconds(stunTime);

        state = State.Ready;
        animator.SetInteger(State1, 0);

    }

    private void OnTriggerEnter(Collider other)
    {
        if (state != State.Ready)
            return;
        DinoBasics dino = other.GetComponentInParent<DinoBasics>();
        if (other.gameObject.layer != m_suckableLayer) return;
        Debug.Log(1);
        if (dino == null)
            return;
        Debug.Log("DinoTrap Enter");
        dinoTrapped = dino;
        originalParent = dino.transform.parent;

        state = State.Down;
        animator.SetInteger(State1, 1);
        if (headCollider != null)
            headCollider.enabled = false;
    }

    private void GoUp()
    {
        state = State.Up;

        if (headCollider != null)
            headCollider.enabled = true;
    }

    private void GoDown()
    {
        if (dinoTrapped == null)
        {
            GoUp();
            return;
        }

        dinoTrapped.DinoSleep();

        dinoTrapped.transform.SetParent(head);
        dinoTrapped.transform.position = head.position;

        GoUp();
    }

    public void Release()
    {
        if (state != State.Waiting)
            return;

        if (dinoTrapped != null)
        {
            dinoTrapped.transform.SetParent(originalParent);
            dinoTrapped.DinoWake();

            dinoTrapped = null;
            originalParent = null;
        }

        if (headCollider != null)
            headCollider.enabled = false;

        StartCoroutine(Stun());
    }
}
