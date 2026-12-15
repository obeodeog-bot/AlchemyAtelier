using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;   // 다른 스크립트에서 GameManager.Instance로 접근

    public int gold = 100;
    public int reputation = 50;   // 명성 (높을수록 선, 낮을수록 악)
    public int day = 1;          // 현재 일차

    public event Action OnStatsChanged;   // 값이 바뀌면 UI가 이 신호를 받아 갱신

    void Awake() { Instance = this; }

    public void ApplyChange(int g, int rep)
    {
        gold += g;
        reputation += rep;
        NotifyChanged();
    }

    public void NotifyChanged() { OnStatsChanged?.Invoke(); }
}
