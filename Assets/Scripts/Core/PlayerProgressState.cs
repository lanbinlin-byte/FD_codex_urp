using System.Collections.Generic;
using UnityEngine;

namespace FlightDreamer.Core
{
    public static class PlayerProgressState
    {
        private static readonly HashSet<ProgressItemId> OwnedItems = new HashSet<ProgressItemId>();
        private static readonly Dictionary<ProgressItemId, int> ConsumableCounts = new Dictionary<ProgressItemId, int>();
        private static readonly Dictionary<ProgressEquipSlot, ProgressItemId> EquippedCostumeSlots = new Dictionary<ProgressEquipSlot, ProgressItemId>();
        private static readonly HashSet<ProgressItemId> EquippedShopItems = new HashSet<ProgressItemId>();
        private const int MaxEquippedShopItems = 3;

        public static ProgressItemId EquippedCostume { get; private set; } = ProgressItemId.None;
        public static ProgressItemId EquippedLauncher { get; private set; } = ProgressItemId.None;

        public static bool IsOwned(ProgressItemId itemId)
        {
            return itemId != ProgressItemId.None && OwnedItems.Contains(itemId);
        }

        public static void MarkOwned(ProgressItemId itemId)
        {
            if (itemId != ProgressItemId.None)
            {
                OwnedItems.Add(itemId);
            }
        }

        public static void EquipCostume(ProgressItemId itemId)
        {
            if (IsOwned(itemId))
            {
                EquippedCostume = itemId;
            }
        }

        public static void EquipCostume(ProgressEquipSlot slot, ProgressItemId itemId)
        {
            if (!IsOwned(itemId) || !IsCostumeSlot(slot))
            {
                return;
            }

            EquippedCostumeSlots[slot] = itemId;
            EquippedCostume = itemId;
        }

        public static void UnequipCostume(ProgressEquipSlot slot, ProgressItemId itemId)
        {
            if (!IsCostumeSlot(slot))
            {
                return;
            }

            if (EquippedCostumeSlots.TryGetValue(slot, out ProgressItemId equippedItem) && equippedItem == itemId)
            {
                EquippedCostumeSlots.Remove(slot);
            }

            if (EquippedCostume == itemId)
            {
                EquippedCostume = GetLastEquippedCostume();
            }
        }

        public static void EquipLauncher(ProgressItemId itemId)
        {
            if (IsOwned(itemId))
            {
                EquippedLauncher = itemId;
            }
        }

        public static void UnequipLauncher(ProgressItemId itemId)
        {
            if (EquippedLauncher == itemId)
            {
                EquippedLauncher = ProgressItemId.None;
            }
        }

        public static bool TryEquipShopItem(ProgressItemId itemId)
        {
            if (!IsOwned(itemId))
            {
                return false;
            }

            FlightItemGroup group = GetFlightItemGroup(itemId);
            if (group != FlightItemGroup.None)
            {
                UnequipShopItemsInGroup(group);
            }

            if (!EquippedShopItems.Contains(itemId) && EquippedShopItems.Count >= MaxEquippedShopItems)
            {
                return false;
            }

            EquippedShopItems.Add(itemId);
            return true;
        }

        public static void UnequipShopItem(ProgressItemId itemId)
        {
            EquippedShopItems.Remove(itemId);
        }

        public static bool IsEquipped(ProgressEquipSlot slot, ProgressItemId itemId)
        {
            if (itemId == ProgressItemId.None)
            {
                return false;
            }

            if (IsCostumeSlot(slot))
            {
                return EquippedCostumeSlots.TryGetValue(slot, out ProgressItemId equippedItem) && equippedItem == itemId;
            }

            if (slot == ProgressEquipSlot.ShopItem)
            {
                return EquippedShopItems.Contains(itemId);
            }

            if (slot == ProgressEquipSlot.Launcher)
            {
                return EquippedLauncher == itemId;
            }

            return false;
        }

        public static int EquippedShopItemCount
        {
            get { return EquippedShopItems.Count; }
        }

        public static ProgressItemId GetEquippedRocketBooster()
        {
            return GetEquippedShopItemInGroup(FlightItemGroup.RocketBooster);
        }

        public static ProgressItemId GetEquippedMagnetShield()
        {
            return GetEquippedShopItemInGroup(FlightItemGroup.MagnetShield);
        }

        public static ProgressItemId GetEquippedObstacleShield()
        {
            return GetEquippedShopItemInGroup(FlightItemGroup.ObstacleShield);
        }

        public static int GetItemLevel(ProgressItemId itemId)
        {
            switch (itemId)
            {
                case ProgressItemId.RocketBoosterLv1:
                case ProgressItemId.MagnetShieldLv1:
                case ProgressItemId.ObstacleShieldLv1:
                case ProgressItemId.CannonLv1:
                    return 1;
                case ProgressItemId.RocketBoosterLv2:
                case ProgressItemId.MagnetShieldLv2:
                case ProgressItemId.ObstacleShieldLv2:
                case ProgressItemId.RocketLauncher:
                    return 2;
                case ProgressItemId.RocketBoosterLv3:
                case ProgressItemId.MagnetShieldLv3:
                case ProgressItemId.ObstacleShieldLv3:
                case ProgressItemId.MiniShuttle:
                    return 3;
                case ProgressItemId.Transmitter4:
                    return 4;
                case ProgressItemId.Transmitter5:
                    return 5;
                case ProgressItemId.Transmitter6:
                    return 6;
                case ProgressItemId.Transmitter7:
                    return 7;
                case ProgressItemId.Transmitter8:
                    return 8;
                case ProgressItemId.Transmitter9:
                    return 9;
                default:
                    return 0;
            }
        }

        public static float GetRocketBoosterSpeedMultiplier()
        {
            switch (GetEquippedRocketBooster())
            {
                case ProgressItemId.RocketBoosterLv1:
                    return 1.08f;
                case ProgressItemId.RocketBoosterLv2:
                    return 1.15f;
                case ProgressItemId.RocketBoosterLv3:
                    return 1.25f;
                default:
                    return 1f;
            }
        }

        public static float GetRocketBoosterSpeedPercent()
        {
            return (GetRocketBoosterSpeedMultiplier() - 1f) * 100f;
        }

        public static float GetMagnetExtraMeters()
        {
            switch (GetEquippedMagnetShield())
            {
                case ProgressItemId.MagnetShieldLv1:
                    return 1.5f;
                case ProgressItemId.MagnetShieldLv2:
                    return 2.8f;
                case ProgressItemId.MagnetShieldLv3:
                    return 4.5f;
                default:
                    return 0f;
            }
        }

        public static int GetShieldBlocksPerRun()
        {
            switch (GetEquippedObstacleShield())
            {
                case ProgressItemId.ObstacleShieldLv1:
                    return 1;
                case ProgressItemId.ObstacleShieldLv2:
                    return 2;
                case ProgressItemId.ObstacleShieldLv3:
                    return 3;
                default:
                    return 0;
            }
        }

        public static void AddConsumable(ProgressItemId itemId, int amount)
        {
            if (itemId == ProgressItemId.None || amount <= 0)
            {
                return;
            }

            ConsumableCounts[itemId] = GetConsumableCount(itemId) + amount;
        }

        public static int GetConsumableCount(ProgressItemId itemId)
        {
            return ConsumableCounts.TryGetValue(itemId, out int count) ? count : 0;
        }

        public static bool TryConsumeConsumable(ProgressItemId itemId)
        {
            int count = GetConsumableCount(itemId);
            if (count <= 0)
            {
                return false;
            }

            ConsumableCounts[itemId] = count - 1;
            return true;
        }

        private static bool IsCostumeSlot(ProgressEquipSlot slot)
        {
            return slot == ProgressEquipSlot.CostumeClothes
                || slot == ProgressEquipSlot.CostumeHat
                || slot == ProgressEquipSlot.CostumeGlasses
                || slot == ProgressEquipSlot.CostumePants;
        }

        private static ProgressItemId GetLastEquippedCostume()
        {
            foreach (KeyValuePair<ProgressEquipSlot, ProgressItemId> pair in EquippedCostumeSlots)
            {
                return pair.Value;
            }

            return ProgressItemId.None;
        }

        public static Color GetEquippedCostumeColor()
        {
            switch (EquippedCostume)
            {
                case ProgressItemId.BeachJacket:
                    return new Color(1f, 0.52f, 0.32f, 1f);
                case ProgressItemId.PilotHelmet:
                    return new Color(0.95f, 0.83f, 0.42f, 1f);
                case ProgressItemId.CitypopShades:
                    return new Color(0.28f, 0.38f, 0.55f, 1f);
                default:
                    return new Color(1f, 0.92f, 0.38f, 1f);
            }
        }

        public static float GetLauncherStaminaBonus()
        {
            return 0f;
        }

        public static float GetLauncherSpeedMultiplier()
        {
            return 1f;
        }

        public static float GetLauncherLaunchBurstBonusSeconds()
        {
            switch (EquippedLauncher)
            {
                case ProgressItemId.CannonLv1:
                    return 0.3f;
                case ProgressItemId.RocketLauncher:
                    return 0.6f;
                case ProgressItemId.MiniShuttle:
                    return 1.0f;
                case ProgressItemId.Transmitter4:
                    return 1.5f;
                case ProgressItemId.Transmitter5:
                    return 2.1f;
                case ProgressItemId.Transmitter6:
                    return 2.8f;
                case ProgressItemId.Transmitter7:
                    return 3.6f;
                case ProgressItemId.Transmitter8:
                    return 4.5f;
                case ProgressItemId.Transmitter9:
                    return 5.5f;
                default:
                    return 0f;
            }
        }

        private static ProgressItemId GetEquippedShopItemInGroup(FlightItemGroup group)
        {
            foreach (ProgressItemId itemId in EquippedShopItems)
            {
                if (GetFlightItemGroup(itemId) == group)
                {
                    return itemId;
                }
            }

            return ProgressItemId.None;
        }

        private static void UnequipShopItemsInGroup(FlightItemGroup group)
        {
            if (group == FlightItemGroup.None)
            {
                return;
            }

            List<ProgressItemId> itemsToRemove = new List<ProgressItemId>();
            foreach (ProgressItemId itemId in EquippedShopItems)
            {
                if (GetFlightItemGroup(itemId) == group)
                {
                    itemsToRemove.Add(itemId);
                }
            }

            for (int i = 0; i < itemsToRemove.Count; i++)
            {
                EquippedShopItems.Remove(itemsToRemove[i]);
            }
        }

        private static FlightItemGroup GetFlightItemGroup(ProgressItemId itemId)
        {
            switch (itemId)
            {
                case ProgressItemId.RocketBoosterLv1:
                case ProgressItemId.RocketBoosterLv2:
                case ProgressItemId.RocketBoosterLv3:
                    return FlightItemGroup.RocketBooster;
                case ProgressItemId.MagnetShieldLv1:
                case ProgressItemId.MagnetShieldLv2:
                case ProgressItemId.MagnetShieldLv3:
                    return FlightItemGroup.MagnetShield;
                case ProgressItemId.ObstacleShieldLv1:
                case ProgressItemId.ObstacleShieldLv2:
                case ProgressItemId.ObstacleShieldLv3:
                    return FlightItemGroup.ObstacleShield;
                default:
                    return FlightItemGroup.None;
            }
        }

        private enum FlightItemGroup
        {
            None = 0,
            RocketBooster = 1,
            MagnetShield = 2,
            ObstacleShield = 3
        }
    }
}
