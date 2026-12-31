
using UnityEngine;
using System.Collections;

public class TriggerDino : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] LayerMask layerDino;
    public Transform referencePoint;

    [Header("Movimiento")]
    public float timerStoper = 0.3f;
    public float velocityofStop = 3f;

    private void OnTriggerEnter(Collider other)
    {
        if ((layerDino.value & (1 << other.gameObject.layer)) == 0)
            return;

        DinoBasics dino = other.GetComponent<DinoBasics>();

        if (dino == null)
            return;

        Rigidbody rb = other.attachedRigidbody;

        if (rb == null || referencePoint == null)
            return;
        rb.excludeLayers = 1 << LayerMask.NameToLayer("Suckable");
        StartCoroutine(StopandGo(rb));
    }

    
    private IEnumerator StopandGo(Rigidbody rb)
    {
        if (rb == null || referencePoint == null)
            yield break;

        Vector3 velocidadInicial = rb.linearVelocity;
        Vector3 velocidadAngularInicial = rb.angularVelocity;

        float tiempo = 0f;

        while (tiempo < timerStoper)
        {
            if (rb == null || referencePoint == null)
                yield break;

            tiempo += Time.deltaTime;

            float factor = 1f - Mathf.Clamp01(tiempo / timerStoper);

            rb.linearVelocity = velocidadInicial * factor;
            rb.angularVelocity = velocidadAngularInicial * factor;

            yield return null;
        }

        if (rb == null || referencePoint == null)
            yield break;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.isKinematic = true;

        while (rb != null && referencePoint != null &&
               Vector3.Distance(rb.position, referencePoint.position) > 0.02f)
        {
            rb.position = Vector3.MoveTowards(
                rb.position,
                referencePoint.position,
                velocityofStop * Time.deltaTime
            );

            yield return null;
        }

        if (rb == null || referencePoint == null)
            yield break;

        rb.position = referencePoint.position;
    }

}
