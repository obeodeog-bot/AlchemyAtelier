using System;
using System.Collections.Generic;
using UnityEngine;

public enum SFXType
{
    ButtonPlusMinus,
    ShopPurchaseComplete,
    IngredientAppearOnStation,
    IngredientSlotFull,
    CraftingStart,
    IngredientLandOnPlate,
    GrindSuccess,
    IngredientDropIntoPot,
    Heating,
    CraftSuccess,
    CraftFail,
    CodexSelect,
}

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }

    [Serializable]
    public class SFXEntry
    {
        public SFXType type;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
    }

    [SerializeField] private List<SFXEntry> sfxEntries;
    [SerializeField] private AudioSource sfxSource2D;

    private Dictionary<SFXType, SFXEntry> sfxMap;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        sfxMap = new Dictionary<SFXType, SFXEntry>();
        foreach (var entry in sfxEntries)
            sfxMap[entry.type] = entry;
    }

    public void Play(SFXType type)
    {
        if (!sfxMap.TryGetValue(type, out var entry) || entry.clip == null) return;
        sfxSource2D.PlayOneShot(entry.clip, entry.volume);
    }

    public AudioSource PlayLoopable(SFXType type)
    {
        if (!sfxMap.TryGetValue(type, out var entry) || entry.clip == null) return null;

        GameObject temp = new GameObject($"SFX_{type}");
        temp.transform.SetParent(transform);
        AudioSource src = temp.AddComponent<AudioSource>();
        src.clip = entry.clip;
        src.volume = entry.volume;
        src.loop = false;
        src.Play();
        return src;
    }

}
