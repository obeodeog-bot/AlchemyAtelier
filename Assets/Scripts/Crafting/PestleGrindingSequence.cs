using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PestleGrindingSequence : MonoBehaviour
{
    [Header("Pestle")]
    [SerializeField] private GameObject pestleObj;
    [SerializeField] private Transform pestleUpPos;
    [SerializeField] private Transform pestleDownPos;
    [SerializeField] private float pestleStrikeDuration = 0.25f;

    [Header("Timer Bar UI")]
    [SerializeField] private GameObject timingRoot;
    [SerializeField] private RectTransform barTrack;
    [SerializeField] private RectTransform indicator;
    [SerializeField] private RectTransform successZone;
    [SerializeField] private float moveSpeed = 300f;

    [Header("Grinding Result")]
    [SerializeField] private GameObject commonGrindParticlePrefab;

    [SerializeField] private Transform bowlParticleParent;

    private int requiredCount;
    private int currentCount;
    private bool isMovingUp = true;
    private bool isGrinding;
    private bool isStriking;
    private List<(GameObject obj, IngredientData data)> ingredientsInBowl;

    public event Action OnGrindingComplete;

    public void StartGrinding(int ingredientCount, List<(GameObject obj, IngredientData data)> bowlIngredients)
    {
        requiredCount = ingredientCount;
        currentCount = 0;
        ingredientsInBowl = bowlIngredients;

        pestleObj.SetActive(true);

        pestleObj.transform.position = pestleUpPos.position;

        barTrack.gameObject.SetActive(true);
        indicator.anchoredPosition = new Vector2(0f, GetTrackBottom());

        timingRoot.SetActive(true);
        isMovingUp = true;
        isGrinding = true;
        isStriking = false;
    }

    private void Update()
    {
        if (!isGrinding) return;

        MoveIndicator();

        if(!isStriking && Input.GetKeyDown(KeyCode.Space))
        {
            TryStrike();
        }
    }

    private void MoveIndicator()
    {
        float top = GetTrackTop();
        float bottom = GetTrackBottom();
        float step = moveSpeed * Time.deltaTime;

        Vector2 pos = indicator.anchoredPosition;
        pos.y += isMovingUp ? step : -step;

        if (pos.y >= top) { pos.y = top; isMovingUp = false; }
        if(pos.y <= bottom) { pos.y = bottom; isMovingUp = true; }

        indicator.anchoredPosition = pos;
    }

    private float GetTrackTop() => barTrack.rect.height / 2f;
    private float GetTrackBottom() => -barTrack.rect.height / 2f;

    private void TryStrike()
    {
        bool isInZone = IsIndicatorInZone();

        if (isInZone)
        {
            Debug.Log("Count!");
            currentCount++;
            StartCoroutine(PestleStrike());
        }
        else
        {
            Debug.Log("Fail..");
            StartCoroutine(PestleMissReaction());
        }
    }

    private bool IsIndicatorInZone()
    {
        float indicatorY = indicator.anchoredPosition.y;
        float zoneTop = successZone.anchoredPosition.y + successZone.rect.height / 2f;
        float zoneBottom = successZone.anchoredPosition.y - successZone.rect.height / 2f;
        return indicatorY >= zoneBottom && indicatorY <= zoneTop;
    }

    private IEnumerator PestleStrike()
    {
        isStriking = true;
        yield return MovePestle(pestleUpPos.position, pestleDownPos.position, pestleStrikeDuration);

        SFXManager.Instance.Play(SFXType.GrindSuccess);
        ConvertOneIngredient(currentCount - 1);

        yield return MovePestle(pestleDownPos.position, pestleUpPos.position, pestleStrikeDuration);
        isStriking = false;

        if (currentCount >= requiredCount)
            CompleteGrinding();
    }

    private IEnumerator MovePestle(Vector3 from, Vector3 to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            pestleObj.transform.position = Vector3.Lerp(from, to, t);
            yield return null;
        }
        pestleObj.transform.position = to;
    }

    private IEnumerator PestleMissReaction()
    {

        yield return null;
    }

    private void CompleteGrinding()
    {
        isGrinding = false;
        pestleObj.SetActive(false);
        barTrack.gameObject.SetActive(false);
        timingRoot.SetActive(false);

        OnGrindingComplete?.Invoke();
    }

    private void ConvertOneIngredient(int index)
    {
        if (index < 0 || index >= ingredientsInBowl.Count) return;

        var (obj, data) = ingredientsInBowl[index];
        if (obj == null) return;

        Vector3 pos = obj.transform.position;
        GameObject particle = Instantiate(commonGrindParticlePrefab, pos, Quaternion.identity, bowlParticleParent);

        var renderer = particle.GetComponentsInChildren<Renderer>();
        foreach(var r in renderer)
        {
            if (renderer != null)
            {
                r.material.color = data.groundColor;
            }
        }
        Destroy(obj);
    }

}
