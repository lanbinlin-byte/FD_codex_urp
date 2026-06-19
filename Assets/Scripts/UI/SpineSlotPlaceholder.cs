using UnityEngine;

namespace FlightDreamer.UI
{
    [DisallowMultipleComponent]
    public sealed class SpineSlotPlaceholder : MonoBehaviour
    {
        [SerializeField] private Transform imageSlot;
        [SerializeField] private Transform spineSlot;
        [SerializeField] private Transform effectSlot;

        public Transform ImageSlot => imageSlot;
        public Transform SpineSlot => spineSlot;
        public Transform EffectSlot => effectSlot;

        public void Configure(Transform newImageSlot, Transform newSpineSlot, Transform newEffectSlot)
        {
            imageSlot = newImageSlot;
            spineSlot = newSpineSlot;
            effectSlot = newEffectSlot;
        }

        [ContextMenu("Auto Bind Slot Children")]
        public void AutoBindSlotChildren()
        {
            imageSlot = FindChild("ImageSlot");
            spineSlot = FindChild("SpineSlot");
            effectSlot = FindChild("EffectSlot");
        }

        private void Reset()
        {
            AutoBindMissingChildren();
        }

        private void OnValidate()
        {
            AutoBindMissingChildren();
        }

        private void AutoBindMissingChildren()
        {
            if (imageSlot == null)
            {
                imageSlot = FindChild("ImageSlot");
            }

            if (spineSlot == null)
            {
                spineSlot = FindChild("SpineSlot");
            }

            if (effectSlot == null)
            {
                effectSlot = FindChild("EffectSlot");
            }
        }

        private Transform FindChild(string childName)
        {
            Transform directChild = transform.Find(childName);
            return directChild == null ? null : directChild;
        }
    }
}
