using FlightDreamer.Core;
using UnityEngine;

namespace FlightDreamer.ResourceSystem
{
    public class ResourceDebugHotkeys : MonoBehaviour
    {
        [SerializeField] private ResourceWallet wallet;
        [SerializeField] private bool enableHotkeys = true;
        [SerializeField] private long addAmount = 100;
        [SerializeField] private long spendAmount = 25;

        private void Awake()
        {
            if (wallet == null)
            {
                wallet = GetComponent<ResourceWallet>();
            }

            if (wallet == null)
            {
                wallet = ResourceWallet.Instance;
            }
        }

        private void Update()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (!enableHotkeys || wallet == null)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                wallet.Add(ResourceType.Stars, addAmount);
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                wallet.Add(ResourceType.Coins, addAmount);
            }

            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                wallet.Add(ResourceType.IronOre, addAmount);
            }

            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                wallet.Add(ResourceType.Crystals, addAmount);
            }

            if (Input.GetKeyDown(KeyCode.Q))
            {
                wallet.Spend(ResourceType.Stars, spendAmount);
            }

            if (Input.GetKeyDown(KeyCode.W))
            {
                wallet.Spend(ResourceType.Coins, spendAmount);
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                wallet.Spend(ResourceType.IronOre, spendAmount);
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                wallet.Spend(ResourceType.Crystals, spendAmount);
            }
#endif
        }
    }
}
