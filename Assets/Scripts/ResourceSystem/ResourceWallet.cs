using System;
using FlightDreamer.Core;
using UnityEngine;

namespace FlightDreamer.ResourceSystem
{
    public class ResourceWallet : MonoBehaviour
    {
        public static ResourceWallet Instance { get; private set; }

        public event Action<ResourceType, long> ResourceChanged;

        [Header("Starting Resources")]
        [SerializeField] private long startingStars;
        [SerializeField] private long startingCoins;
        [SerializeField] private long startingIronOre;
        [SerializeField] private long startingCrystals;

        private readonly long[] amounts = new long[4];
        private bool initialized;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeIfNeeded();
        }

        private void Start()
        {
            NotifyAllResources();
        }

        public long GetAmount(ResourceType type)
        {
            InitializeIfNeeded();
            return amounts[(int)type];
        }

        public void Add(ResourceType type, long amount)
        {
            if (amount <= 0)
            {
                return;
            }

            long current = GetAmount(type);
            long next = long.MaxValue - current < amount ? long.MaxValue : current + amount;
            SetAmount(type, next);
        }

        public bool CanSpend(ResourceType type, long amount)
        {
            if (amount < 0)
            {
                return false;
            }

            return GetAmount(type) >= amount;
        }

        public bool Spend(ResourceType type, long amount)
        {
            if (!CanSpend(type, amount))
            {
                return false;
            }

            SetAmount(type, GetAmount(type) - amount);
            return true;
        }

        public void SetAmount(ResourceType type, long amount)
        {
            InitializeIfNeeded();

            int index = (int)type;
            long next = Math.Max(0, amount);
            if (amounts[index] == next)
            {
                return;
            }

            amounts[index] = next;
            ResourceChanged?.Invoke(type, next);
        }

        public void NotifyAllResources()
        {
            InitializeIfNeeded();

            ResourceChanged?.Invoke(ResourceType.Stars, amounts[(int)ResourceType.Stars]);
            ResourceChanged?.Invoke(ResourceType.Coins, amounts[(int)ResourceType.Coins]);
            ResourceChanged?.Invoke(ResourceType.IronOre, amounts[(int)ResourceType.IronOre]);
            ResourceChanged?.Invoke(ResourceType.Crystals, amounts[(int)ResourceType.Crystals]);
        }

        [ContextMenu("Debug/Add Test Resources")]
        private void DebugAddTestResources()
        {
            Add(ResourceType.Stars, 100);
            Add(ResourceType.Coins, 100);
            Add(ResourceType.IronOre, 100);
            Add(ResourceType.Crystals, 100);
        }

        [ContextMenu("Debug/Spend Test Resources")]
        private void DebugSpendTestResources()
        {
            Spend(ResourceType.Stars, 25);
            Spend(ResourceType.Coins, 25);
            Spend(ResourceType.IronOre, 25);
            Spend(ResourceType.Crystals, 25);
        }

        private void InitializeIfNeeded()
        {
            if (initialized)
            {
                return;
            }

            amounts[(int)ResourceType.Stars] = Math.Max(0, startingStars);
            amounts[(int)ResourceType.Coins] = Math.Max(0, startingCoins);
            amounts[(int)ResourceType.IronOre] = Math.Max(0, startingIronOre);
            amounts[(int)ResourceType.Crystals] = Math.Max(0, startingCrystals);
            initialized = true;
        }
    }
}
