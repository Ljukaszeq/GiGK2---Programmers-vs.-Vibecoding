using System;
using System.Collections.Generic;
using UnityEngine;

public enum RoomUpgradeId
{
    CoffeeMachine, // Ekspres "Java 3000" (+10% szybkości ataku)
    ServerRack,    // Szafa serwerowa (+20% HP repo)
    KanbanBoard,   // Tablica "Kanban Wall" (+15% GC za poziom)
    CoolingUnit    // Chłodzenie "CoolStack" (+startowe PI_Tokeny)
}

public enum TurretId
{
    Basic,   // Odblokowana od początku
    Turret2,
    Turret3
}

public class GameProgressManager : MonoBehaviour
{
    private static GameProgressManager _instance;
    public static bool HasInstance => _instance != null;

    public static GameProgressManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<GameProgressManager>();
                if (_instance == null)
                {
                    var go = new GameObject("GameProgressManager");
                    _instance = go.AddComponent<GameProgressManager>();
                }
            }
            return _instance;
        }
    }

    [Header("Stan progresu (RAM)")]
    [SerializeField] private int gitCoins = 0;
    [SerializeField] private int unlockedLevel = 1;
    [SerializeField] private bool hasUnreadBossMessage = true;
    [SerializeField] private List<RoomUpgradeId> purchasedUpgrades = new();
    [SerializeField] private List<TurretId> unlockedTurrets = new() { TurretId.Basic };

    public event Action<int> OnGitCoinsChanged;
    public event Action<RoomUpgradeId> OnRoomUpgradePurchased;
    public event Action<TurretId> OnTurretUnlocked;

    public int GitCoins => gitCoins;
    public int UnlockedLevel => unlockedLevel;
    public bool HasUnreadBossMessage => hasUnreadBossMessage;

    // Gotowe mnożniki pod scenę poziomu
    public float AttackSpeedMultiplier => HasRoomUpgrade(RoomUpgradeId.CoffeeMachine) ? 1.10f : 1f;
    public float BaseHpMultiplier => HasRoomUpgrade(RoomUpgradeId.ServerRack) ? 1.20f : 1f;
    public float GitCoinRewardMultiplier => HasRoomUpgrade(RoomUpgradeId.KanbanBoard) ? 1.15f : 1f;
    public int BonusStartPiTokens => HasRoomUpgrade(RoomUpgradeId.CoolingUnit) ? 100 : 0;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        if (!unlockedTurrets.Contains(TurretId.Basic))
            unlockedTurrets.Add(TurretId.Basic);
    }

    // --- WALUTA ---
    public void AddGitCoins(int amount)
    {
        if (amount <= 0) return;
        gitCoins += amount;
        OnGitCoinsChanged?.Invoke(gitCoins);
    }

    public bool TrySpendGitCoins(int amount)
    {
        if (amount < 0 || gitCoins < amount) return false;
        gitCoins -= amount;
        OnGitCoinsChanged?.Invoke(gitCoins);
        return true;
    }

    // --- SKLEP DEVLEGRO (POKÓJ) ---
    public bool HasRoomUpgrade(RoomUpgradeId id) => purchasedUpgrades.Contains(id);

    public bool TryBuyRoomUpgrade(RoomUpgradeId id, int cost)
    {
        if (HasRoomUpgrade(id)) return false;
        if (!TrySpendGitCoins(cost)) return false;

        purchasedUpgrades.Add(id);
        OnRoomUpgradePurchased?.Invoke(id);
        return true;
    }

    // --- STÓŁ Z WIEŻYCZKAMI ---
    public bool HasTurret(TurretId id) => unlockedTurrets.Contains(id);

    public bool TryUnlockTurret(TurretId id, int cost)
    {
        if (HasTurret(id)) return false;
        if (!TrySpendGitCoins(cost)) return false;

        unlockedTurrets.Add(id);
        OnTurretUnlocked?.Invoke(id);
        return true;
    }

    // --- POZIOMY I CORPCHAT ---
    public void MarkBossMessageRead() => hasUnreadBossMessage = false;

    public void CompleteLevel(int levelNumber, int baseGitCoinReward)
    {
        int finalReward = Mathf.RoundToInt(baseGitCoinReward * GitCoinRewardMultiplier);
        AddGitCoins(finalReward);

        if (levelNumber >= unlockedLevel)
        {
            unlockedLevel = levelNumber + 1;
            hasUnreadBossMessage = true;
        }
    }

    // --- TEST W INSPECTORZE (PPM na nazwie skryptu w Play Mode) ---
    [ContextMenu("Debug: Dodaj +500 GitCoinów")]
    private void DebugAddCoins() => AddGitCoins(500);

    private void OnValidate()
    {
        if (Application.isPlaying && _instance == this)
            OnGitCoinsChanged?.Invoke(gitCoins);
    }
}