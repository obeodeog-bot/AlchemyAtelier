using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class OwlDelivery : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float flyspeed = 5f;
    [SerializeField] private AnimationCurve easeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Drop")]
    [SerializeField] private float dropScatterRadius = 0.5f;
    [SerializeField] private float dropHeightOffset = -0.5f;
    [SerializeField] private float dropInterval = 0.1f;

    [Header("Audio")]
    [SerializeField] private AudioSource flapLoopSource;
    [SerializeField] private AudioClip dropSfxClip;

    private Vector3 spawnPoint;
    private Vector3 deliveryPoint;

    public void Init(Vector3 pointA, Vector3 pointB, List<PurchaseOrderItem> order)
    {
        spawnPoint = pointA;
        deliveryPoint = pointB;
        transform.position = pointA;

        flapLoopSource.loop = true;
        flapLoopSource.Play();

        StartCoroutine(DeliveryRoutine(order));
    }

    private IEnumerator DeliveryRoutine(List<PurchaseOrderItem> order)
    {
        yield return MoveTo(spawnPoint, deliveryPoint);
        yield return DropItems(order);
        yield return MoveTo(deliveryPoint, spawnPoint);

        flapLoopSource.Stop();
        Destroy(gameObject);
    }

    private IEnumerator MoveTo(Vector3 start, Vector3 goal)
    {
        Vector3 dir = (goal - start).normalized;
        if (dir != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(dir);

        float distance = Vector3.Distance(start, goal);
        float duration = distance / flyspeed;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = easeCurve.Evaluate(Mathf.Clamp01(elapsed / duration));
            transform.position = Vector3.Lerp(start, goal, t);
            yield return null;
        }
        transform.position = goal;
    }

    private IEnumerator DropItems(List<PurchaseOrderItem> order)
    {
        foreach (var item in order)
        {
            for(int i=0; i < item.quantity; i++)
            {
                if (item.data.dropPrefab == null) continue;

                Vector3 offset = new Vector3(Random.Range(-dropScatterRadius, dropScatterRadius), dropHeightOffset, Random.Range(-dropScatterRadius, dropScatterRadius));

                Instantiate(item.data.dropPrefab, deliveryPoint + offset, Quaternion.identity);
                flapLoopSource.PlayOneShot(dropSfxClip);

                if (dropInterval > 0f)
                    yield return new WaitForSeconds(dropInterval);
            }
        }
    }

}
