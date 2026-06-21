using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.Flight
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class FlightCollisionBurstEffect : MaskableGraphic
    {
        [Header("Star Burst")]
        [SerializeField] private Color starColor = new Color(1f, 0.72f, 0.08f, 1f);
        [SerializeField] private Color starCoreColor = new Color(1f, 0.96f, 0.55f, 1f);
        [SerializeField] private int starParticleCount = 18;
        [SerializeField] private Vector2 starParticleSize = new Vector2(7f, 18f);
        [SerializeField] private Vector2 starParticleDistance = new Vector2(75f, 180f);
        [SerializeField] private float starDuration = 0.48f;

        [Header("Cloud Burst")]
        [SerializeField] private Color cloudColor = new Color(1f, 1f, 1f, 0.92f);
        [SerializeField] private Color cloudShadowColor = new Color(0.76f, 0.72f, 0.92f, 0.42f);
        [SerializeField] private int cloudParticleCount = 16;
        [SerializeField] private Vector2 cloudParticleSize = new Vector2(24f, 58f);
        [SerializeField] private Vector2 cloudParticleDistance = new Vector2(65f, 210f);
        [SerializeField] private float cloudDuration = 0.7f;

        private readonly List<Burst> bursts = new List<Burst>();

        private struct Burst
        {
            public Vector2 Position;
            public float StartTime;
            public int Seed;
            public bool IsCloud;
        }

        protected override void Awake()
        {
            base.Awake();
            raycastTarget = false;
            color = Color.white;
        }

        private void Update()
        {
            float now = Time.unscaledTime;
            for (int i = bursts.Count - 1; i >= 0; i--)
            {
                float duration = bursts[i].IsCloud ? cloudDuration : starDuration;
                if (now - bursts[i].StartTime >= Mathf.Max(0.01f, duration))
                {
                    bursts.RemoveAt(i);
                }
            }

            if (bursts.Count > 0)
            {
                SetVerticesDirty();
            }
        }

        public void PlayStarBurst(Vector2 localPosition)
        {
            AddBurst(localPosition, false);
        }

        public void PlayCloudBurst(Vector2 localPosition)
        {
            AddBurst(localPosition, true);
        }

        public void Clear()
        {
            bursts.Clear();
            SetVerticesDirty();
        }

        private void AddBurst(Vector2 localPosition, bool isCloud)
        {
            bursts.Add(new Burst
            {
                Position = localPosition,
                StartTime = Time.unscaledTime,
                Seed = Random.Range(1, 100000),
                IsCloud = isCloud
            });
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            vertexHelper.Clear();
            float now = Time.unscaledTime;
            for (int i = 0; i < bursts.Count; i++)
            {
                Burst burst = bursts[i];
                if (burst.IsCloud)
                {
                    DrawCloudBurst(vertexHelper, burst, now);
                }
                else
                {
                    DrawStarBurst(vertexHelper, burst, now);
                }
            }
        }

        private void DrawStarBurst(VertexHelper vertexHelper, Burst burst, float now)
        {
            float progress = Mathf.Clamp01((now - burst.StartTime) / Mathf.Max(0.01f, starDuration));
            float expansion = 1f - Mathf.Pow(1f - progress, 3f);
            float alpha = 1f - Mathf.SmoothStep(0.35f, 1f, progress);
            int count = Mathf.Max(6, starParticleCount);

            AddRing(vertexHelper, burst.Position, Mathf.Lerp(18f, 110f, expansion), 7f * (1f - progress), MultiplyAlpha(starCoreColor, alpha * 0.75f));
            for (int i = 0; i < count; i++)
            {
                float random = Random01(burst.Seed + i * 9.17f);
                float angle = (i + random * 0.65f) * Mathf.PI * 2f / count;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                float distance = Mathf.Lerp(starParticleDistance.x, starParticleDistance.y, random) * expansion;
                float size = Mathf.Lerp(starParticleSize.x, starParticleSize.y, Random01(burst.Seed + i * 3.73f));
                Vector2 center = burst.Position + direction * distance;
                AddDiamond(vertexHelper, center, size * (1f - progress * 0.45f), angle, MultiplyAlpha(i % 3 == 0 ? starCoreColor : starColor, alpha));
            }
        }

        private void DrawCloudBurst(VertexHelper vertexHelper, Burst burst, float now)
        {
            float progress = Mathf.Clamp01((now - burst.StartTime) / Mathf.Max(0.01f, cloudDuration));
            float expansion = 1f - Mathf.Pow(1f - progress, 2.4f);
            float alpha = 1f - Mathf.SmoothStep(0.25f, 1f, progress);
            int count = Mathf.Max(8, cloudParticleCount);

            for (int i = 0; i < count; i++)
            {
                float random = Random01(burst.Seed + i * 7.43f);
                float angle = (i + random * 0.8f) * Mathf.PI * 2f / count;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                direction.y *= 0.72f;
                float distance = Mathf.Lerp(cloudParticleDistance.x, cloudParticleDistance.y, random) * expansion;
                float size = Mathf.Lerp(cloudParticleSize.x, cloudParticleSize.y, Random01(burst.Seed + i * 4.31f));
                Vector2 center = burst.Position + direction * distance;
                Color particleColor = i % 4 == 0 ? cloudShadowColor : cloudColor;
                AddSoftCircle(vertexHelper, center, size * Mathf.Lerp(0.65f, 1.25f, expansion), MultiplyAlpha(particleColor, alpha), 10);
            }
        }

        private static void AddRing(VertexHelper vertexHelper, Vector2 center, float radius, float width, Color color)
        {
            if (width <= 0.01f)
            {
                return;
            }

            const int Segments = 24;
            int start = vertexHelper.currentVertCount;
            float innerRadius = Mathf.Max(0f, radius - width);
            for (int i = 0; i < Segments; i++)
            {
                float angle = i * Mathf.PI * 2f / Segments;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                AddVertex(vertexHelper, center + direction * innerRadius, MultiplyAlpha(color, 0.15f));
                AddVertex(vertexHelper, center + direction * radius, color);
            }

            for (int i = 0; i < Segments; i++)
            {
                int next = (i + 1) % Segments;
                int inner = start + i * 2;
                int outer = inner + 1;
                int nextInner = start + next * 2;
                int nextOuter = nextInner + 1;
                vertexHelper.AddTriangle(inner, outer, nextOuter);
                vertexHelper.AddTriangle(inner, nextOuter, nextInner);
            }
        }

        private static void AddDiamond(VertexHelper vertexHelper, Vector2 center, float size, float angle, Color color)
        {
            Vector2 forward = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * size;
            Vector2 side = new Vector2(-forward.y, forward.x) * 0.32f;
            int start = vertexHelper.currentVertCount;
            AddVertex(vertexHelper, center + forward, MultiplyAlpha(color, 0.2f));
            AddVertex(vertexHelper, center + side, color);
            AddVertex(vertexHelper, center - forward, MultiplyAlpha(color, 0.08f));
            AddVertex(vertexHelper, center - side, color);
            vertexHelper.AddTriangle(start, start + 1, start + 2);
            vertexHelper.AddTriangle(start, start + 2, start + 3);
        }

        private static void AddSoftCircle(VertexHelper vertexHelper, Vector2 center, float radius, Color color, int segments)
        {
            int start = vertexHelper.currentVertCount;
            AddVertex(vertexHelper, center, color);
            for (int i = 0; i < segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                AddVertex(vertexHelper, center + direction * radius, MultiplyAlpha(color, 0f));
            }

            for (int i = 0; i < segments; i++)
            {
                vertexHelper.AddTriangle(start, start + 1 + i, start + 1 + (i + 1) % segments);
            }
        }

        private static void AddVertex(VertexHelper vertexHelper, Vector2 position, Color color)
        {
            UIVertex vertex = UIVertex.simpleVert;
            vertex.position = position;
            vertex.color = color;
            vertexHelper.AddVert(vertex);
        }

        private static Color MultiplyAlpha(Color color, float alpha)
        {
            color.a *= Mathf.Clamp01(alpha);
            return color;
        }

        private static float Random01(float seed)
        {
            return Mathf.Repeat(Mathf.Sin(seed * 12.9898f) * 43758.5453f, 1f);
        }
    }
}
