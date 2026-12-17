using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DevlegroShopUI : MonoBehaviour
{
    [Serializable]
    public class ShopOffer
    {
        public RoomUpgradeId upgradeId;
        public int cost;
        public Button buyButton;
        public TextMeshProUGUI buyLabel;
        public TextMeshProUGUI priceText;
    }

    [Header("Oferty w sklepie")]
    [SerializeField] private ShopOffer[] offers;

    [Header("Teksty na przycisku")]
    [SerializeField] private string buyText = "Kup";
    [SerializeField] private string ownedText = "Kupiono";

    private void Awake()
    {
        foreach (var offer in offers)
        {
            if (offer.buyButton == null) continue;
            var currentOffer = offer;
            offer.buyButton.onClick.AddListener(() => OnBuyClicked(currentOffer));
        }
    }

    private void OnEnable()
    {
        if (GameProgressManager.HasInstance)
        {
            GameProgressManager.Instance.OnGitCoinsChanged += HandleCoinsChanged;
            GameProgressManager.Instance.OnRoomUpgradePurchased += HandleUpgradePurchased;
        }

        RefreshAll();
    }

    private void OnDisable()
    {
        if (GameProgressManager.HasInstance)
        {
            GameProgressManager.Instance.OnGitCoinsChanged -= HandleCoinsChanged;
            GameProgressManager.Instance.OnRoomUpgradePurchased -= HandleUpgradePurchased;
        }
    }

    private void HandleCoinsChanged(int _) => RefreshAll();
    private void HandleUpgradePurchased(RoomUpgradeId _) => RefreshAll();

    private void OnBuyClicked(ShopOffer offer)
    {
        if (!GameProgressManager.HasInstance) return;

        if (GameProgressManager.Instance.TryBuyRoomUpgrade(offer.upgradeId, offer.cost))
        {
            RefreshAll();
        }
    }

    public void RefreshAll()
    {
        if (!GameProgressManager.HasInstance) return;

        int currentCoins = GameProgressManager.Instance.GitCoins;

        foreach (var offer in offers)
        {
            if (offer.priceText != null)
                offer.priceText.text = $"{offer.cost} GC";

            bool isOwned = GameProgressManager.Instance.HasRoomUpgrade(offer.upgradeId);
            bool canAfford = currentCoins >= offer.cost;

            if (offer.buyButton != null)
                offer.buyButton.interactable = !isOwned && canAfford;

            if (offer.buyLabel != null)
                offer.buyLabel.text = isOwned ? ownedText : buyText;
        }
    }
}