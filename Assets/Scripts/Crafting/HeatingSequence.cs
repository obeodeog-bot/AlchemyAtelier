using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeatingSequence : MonoBehaviour
{
    [Header("Pot Visuals")]
    [SerializeField] private GameObject potIngredientsVisual;
    [SerializeField] private GameObject liquidCylinderObj;
    [SerializeField] private Renderer liquidRenderer;

    [Header("Heat Button UI")]
    [SerializeField] private UnityEngine.UI.Button heatButton;

    [Header("Color Transition")]
    [SerializeField] private Color startColor = new Color(0.4f, 0.8f, 1f); // 하늘색
    [SerializeField] private Color failColor = new Color(0.3f, 0.3f, 0.3f);
    [SerializeField] private float colorChangeDuration = 2.5f;

    [Header("Complete")]
    [SerializeField] private Transform craftingStationPotionSpawnPoint; // 완성된 물약이 놓일 제조대 위치
    [SerializeField] private ParticleSystem successEffect;
    [SerializeField] private ParticleSystem failEffect;

    [Header("Recipe Data")]
    [SerializeField] private List<PotionRecipe> allRecipes;

    public event Action<PotionRecipe> OnHeatingComplete;
    private List<IngredientData> originalIngredients;

    public void StartSequence(List<IngredientData> placedIngredients)
    {
        originalIngredients = placedIngredients;
        heatButton.gameObject.SetActive(true);
        heatButton.onClick.AddListener(OnHeatButtonClicked);
    }

    private void OnHeatButtonClicked()
    {
        heatButton.onClick.RemoveListener(OnHeatButtonClicked);
        heatButton.gameObject.SetActive(false);

        StartCoroutine(HeatingRoutine());
    }

    private IEnumerator HeatingRoutine()
    {
        if (potIngredientsVisual != null)
            potIngredientsVisual.SetActive(false);

        liquidCylinderObj.SetActive(true);
        liquidRenderer.material.color = startColor;

        AudioSource heatingAudio = SFXManager.Instance.PlayLoopable(SFXType.Heating);

        PotionRecipe matchedRecipe = PotionRecipeMatcher.FindMatch(originalIngredients, allRecipes);
        bool isSuccess = matchedRecipe != null;
        Color targetColor = isSuccess ? matchedRecipe.potionColor : failColor;

        float elapsed = 0f;
        while (elapsed < colorChangeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / colorChangeDuration;
            liquidRenderer.material.color = Color.Lerp(startColor, targetColor, t);

            if (t >= 0.9f && heatingAudio != null && heatingAudio.isPlaying)
            {
                heatingAudio.Stop();
                Destroy(heatingAudio.gameObject);
            }

            yield return null;
        }
        liquidRenderer.material.color = targetColor;

        if (heatingAudio != null) Destroy(heatingAudio.gameObject);

        // 완료 이펙트
        ParticleSystem effectToPlay = isSuccess ? successEffect : failEffect;
        SFXManager.Instance.Play(isSuccess ? SFXType.CraftSuccess : SFXType.CraftFail);

        if (effectToPlay != null)
        {
            effectToPlay.transform.position = liquidCylinderObj.transform.position;
            effectToPlay.Play();
            yield return new WaitForSeconds(effectToPlay.main.duration);
        }

        liquidCylinderObj.SetActive(false);

        OnHeatingComplete?.Invoke(matchedRecipe);
    }

#if UNITY_EDITOR
    [Header("Debug Test")]
    [SerializeField] private List<IngredientData> debugIngredients = new List<IngredientData>();

    [ContextMenu("Debug Start Heating With Test Ingredients")]
    private void DebugStartHeating()
    {
        StartSequence(new List<IngredientData>(debugIngredients));
    }
#endif

}
