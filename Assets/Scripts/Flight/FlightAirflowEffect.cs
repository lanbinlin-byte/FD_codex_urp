using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.Flight
{
    [RequireComponent(typeof(CanvasRenderer))]
    public class FlightAirflowEffect : MaskableGraphic
    {
        [Header("Light Column")]
        [SerializeField] private float beamLength = 860f;
        [SerializeField] private float beamTopWidth = 175f;
        [SerializeField] private float beamBottomWidth = 68f;
        [SerializeField] private float beamGlowWidth = 1.75f;
        [SerializeField] private Color beamGlowColor = new Color(0.36f, 0.58f, 1f, 0.22f);
        [SerializeField] private Color beamColor = new Color(0.72f, 0.68f, 1f, 0.62f);
        [SerializeField] private Color beamCoreColor = new Color(1f, 0.92f, 0.98f, 0.9f);

        [Header("Inner Scrolling Lines")]
        [SerializeField, Range(3, 16)] private int innerLineCount = 8;
        [SerializeField] private Vector2 innerLineWidthRange = new Vector2(12f, 28f);
        [SerializeField] private Vector2 innerLineLengthRange = new Vector2(170f, 330f);
        [SerializeField] private Vector2 innerLineSpeedRange = new Vector2(270f, 480f);

        [Header("Outer Speed Lines")]
        [SerializeField, Range(6, 36)] private int outerLineCount = 18;
        [SerializeField] private float outerLineSpread = 250f;
        [SerializeField] private Vector2 outerLineWidthRange = new Vector2(4f, 11f);
        [SerializeField] private Vector2 outerLineLengthRange = new Vector2(130f, 310f);
        [SerializeField] private Vector2 outerLineSpeedRange = new Vector2(430f, 880f);

        [Header("Glow Particles")]
        [SerializeField, Range(8, 48)] private int particleCount = 26;
        [SerializeField] private float particleSpread = 145f;
        [SerializeField] private Vector2 particleSizeRange = new Vector2(5f, 17f);
        [SerializeField] private Vector2 particleSpeedRange = new Vector2(180f, 430f);
        [SerializeField] private Color particleColor = new Color(1f, 0.97f, 1f, 0.9f);

        [Header("Flight Intensity")]
        [SerializeField, Range(0f, 1f)] private float normalIntensity = 0.74f;
        [SerializeField, Range(0f, 1f)] private float boostIntensity = 1f;
        [SerializeField] private float fadeSpeed = 8f;

        private float targetIntensity;
        private float currentIntensity;
        private float boostAmount;

        protected override void Awake()
        {
            base.Awake();
            raycastTarget = false;
            color = Color.white;
        }

        private void Update()
        {
            float previousIntensity = currentIntensity;
            currentIntensity = Mathf.MoveTowards(
                currentIntensity,
                targetIntensity,
                Mathf.Max(0.01f, fadeSpeed) * Time.unscaledDeltaTime);

            if (currentIntensity > 0.001f || previousIntensity > 0.001f)
            {
                SetVerticesDirty();
            }
        }

        public void SetFlightState(bool visible, float newBoostAmount)
        {
            boostAmount = Mathf.Clamp01(newBoostAmount);
            targetIntensity = visible
                ? Mathf.Lerp(normalIntensity, boostIntensity, boostAmount)
                : 0f;
        }

        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            vertexHelper.Clear();
            if (currentIntensity <= 0.001f)
            {
                return;
            }

            float time = Time.unscaledTime;
            float originY = rectTransform.rect.yMax - 10f;
            float lengthScale = Mathf.Lerp(0.88f, 1.22f, boostAmount);
            float widthScale = Mathf.Lerp(0.94f, 1.1f, boostAmount);
            float intensity = currentIntensity * Mathf.Lerp(0.9f, 1f, boostAmount);
            float currentLength = beamLength * lengthScale;
            float currentTopWidth = beamTopWidth * widthScale;
            float currentBottomWidth = beamBottomWidth * widthScale;

            AddBeam(
                vertexHelper,
                originY,
                currentLength,
                currentTopWidth * beamGlowWidth,
                currentBottomWidth * beamGlowWidth,
                MultiplyAlpha(beamGlowColor, intensity),
                0f);
            AddBeam(
                vertexHelper,
                originY,
                currentLength,
                currentTopWidth,
                currentBottomWidth,
                MultiplyAlpha(beamColor, intensity),
                0.82f);
            AddBeam(
                vertexHelper,
                originY,
                currentLength * 0.96f,
                currentTopWidth * 0.48f,
                currentBottomWidth * 0.32f,
                MultiplyAlpha(beamCoreColor, intensity),
                1f);

            AddInnerLines(
                vertexHelper,
                originY,
                currentLength,
                currentTopWidth,
                currentBottomWidth,
                time,
                intensity);
            AddOuterLines(vertexHelper, originY, currentLength, time, intensity);
            AddParticles(
                vertexHelper,
                originY,
                currentLength,
                currentTopWidth,
                currentBottomWidth,
                time,
                intensity);
        }

        private void AddInnerLines(
            VertexHelper vertexHelper,
            float originY,
            float length,
            float topWidth,
            float bottomWidth,
            float time,
            float intensity)
        {
            int count = Mathf.Max(1, innerLineCount);
            for (int index = 0; index < count; index++)
            {
                float seed = Random01(index * 3.71f + 0.39f);
                float speedSeed = Random01(index * 5.83f + 1.17f);
                float sizeSeed = Random01(index * 8.29f + 2.51f);
                float travel = Mathf.Repeat(
                    time
                    * Mathf.Lerp(innerLineSpeedRange.x, innerLineSpeedRange.y, speedSeed)
                    * Mathf.Lerp(1f, 1.4f, boostAmount)
                    + seed * length,
                    length);
                float normalizedTravel = travel / Mathf.Max(1f, length);
                float halfBeamWidth = Mathf.Lerp(topWidth, bottomWidth, normalizedTravel) * 0.5f;
                float x = (Random01(index * 11.41f + 4.2f) - 0.5f) * halfBeamWidth * 1.15f;
                float lineLength = Mathf.Lerp(innerLineLengthRange.x, innerLineLengthRange.y, sizeSeed)
                    * Mathf.Lerp(0.9f, 1.3f, boostAmount);
                float lineWidth = Mathf.Lerp(innerLineWidthRange.x, innerLineWidthRange.y, sizeSeed);
                float fade = LoopFade(normalizedTravel, 0.08f, 0.18f);

                AddSpeedLine(
                    vertexHelper,
                    new Vector2(x, originY - travel),
                    lineWidth,
                    lineLength,
                    MultiplyAlpha(Color.white, intensity * fade * Mathf.Lerp(0.22f, 0.58f, sizeSeed)));
            }
        }

        private void AddOuterLines(
            VertexHelper vertexHelper,
            float originY,
            float length,
            float time,
            float intensity)
        {
            int count = Mathf.Max(1, outerLineCount);
            for (int index = 0; index < count; index++)
            {
                float seed = Random01(index * 4.13f + 0.61f);
                float speedSeed = Random01(index * 6.47f + 1.91f);
                float sizeSeed = Random01(index * 9.31f + 3.17f);
                float side = index % 2 == 0 ? -1f : 1f;
                float travel = Mathf.Repeat(
                    time
                    * Mathf.Lerp(outerLineSpeedRange.x, outerLineSpeedRange.y, speedSeed)
                    * Mathf.Lerp(1f, 1.48f, boostAmount)
                    + seed * length,
                    length);
                float normalizedTravel = travel / Mathf.Max(1f, length);
                float outward = Mathf.Lerp(beamTopWidth * 0.58f, outerLineSpread, seed);
                float x = side * outward + Mathf.Sin(time * 1.7f + index) * 7f;
                float lineLength = Mathf.Lerp(outerLineLengthRange.x, outerLineLengthRange.y, sizeSeed)
                    * Mathf.Lerp(0.9f, 1.38f, boostAmount);
                float lineWidth = Mathf.Lerp(outerLineWidthRange.x, outerLineWidthRange.y, sizeSeed);
                float fade = LoopFade(normalizedTravel, 0.06f, 0.16f);

                AddSpeedLine(
                    vertexHelper,
                    new Vector2(x, originY - travel),
                    lineWidth,
                    lineLength,
                    MultiplyAlpha(Color.white, intensity * fade * Mathf.Lerp(0.38f, 0.9f, sizeSeed)));
            }
        }

        private void AddParticles(
            VertexHelper vertexHelper,
            float originY,
            float length,
            float topWidth,
            float bottomWidth,
            float time,
            float intensity)
        {
            int count = Mathf.Max(1, particleCount);
            for (int index = 0; index < count; index++)
            {
                float seed = Random01(index * 5.27f + 0.93f);
                float speedSeed = Random01(index * 7.19f + 2.07f);
                float sizeSeed = Random01(index * 10.43f + 3.53f);
                float particleTravelRange = length * 0.72f;
                float travel = Mathf.Repeat(
                    time
                    * Mathf.Lerp(particleSpeedRange.x, particleSpeedRange.y, speedSeed)
                    * Mathf.Lerp(1f, 1.35f, boostAmount)
                    + seed * particleTravelRange,
                    particleTravelRange);
                float normalizedTravel = 0.28f + travel / Mathf.Max(1f, length);
                float beamWidth = Mathf.Lerp(topWidth, bottomWidth, normalizedTravel);
                float x = (Random01(index * 12.61f + 5.11f) - 0.5f)
                    * Mathf.Max(beamWidth, particleSpread);
                x += Mathf.Sin(time * 3.2f + index * 1.3f) * 8f;
                float size = Mathf.Lerp(particleSizeRange.x, particleSizeRange.y, sizeSeed)
                    * Mathf.Lerp(0.9f, 1.2f, boostAmount);
                float fade = LoopFade(travel / Mathf.Max(1f, particleTravelRange), 0.12f, 0.22f);
                Vector2 center = new Vector2(x, originY - length * 0.28f - travel);

                AddParticle(
                    vertexHelper,
                    center,
                    size * 2.8f,
                    MultiplyAlpha(particleColor, intensity * fade * 0.22f));
                AddParticle(
                    vertexHelper,
                    center,
                    size,
                    MultiplyAlpha(Color.white, intensity * fade * Mathf.Lerp(0.5f, 1f, sizeSeed)));
            }
        }

        private static void AddBeam(
            VertexHelper vertexHelper,
            float topY,
            float length,
            float topWidth,
            float bottomWidth,
            Color color,
            float innerLineAmount)
        {
            float bottomY = topY - length;
            int startIndex = vertexHelper.currentVertCount;
            AddVertex(vertexHelper, new Vector2(-topWidth * 0.5f, topY), color, new Vector2(0f, 0f), new Vector2(0f, innerLineAmount));
            AddVertex(vertexHelper, new Vector2(topWidth * 0.5f, topY), color, new Vector2(1f, 0f), new Vector2(0f, innerLineAmount));
            AddVertex(vertexHelper, new Vector2(bottomWidth * 0.5f, bottomY), color, new Vector2(1f, 1f), new Vector2(0f, innerLineAmount));
            AddVertex(vertexHelper, new Vector2(-bottomWidth * 0.5f, bottomY), color, new Vector2(0f, 1f), new Vector2(0f, innerLineAmount));
            vertexHelper.AddTriangle(startIndex, startIndex + 1, startIndex + 2);
            vertexHelper.AddTriangle(startIndex, startIndex + 2, startIndex + 3);
        }

        private static void AddSpeedLine(
            VertexHelper vertexHelper,
            Vector2 topCenter,
            float width,
            float length,
            Color color)
        {
            Vector2 halfWidth = Vector2.right * width * 0.5f;
            Vector2 bottomCenter = topCenter + Vector2.down * length;
            int startIndex = vertexHelper.currentVertCount;
            AddVertex(vertexHelper, topCenter - halfWidth, color, new Vector2(0f, 0f), new Vector2(1f, 0f));
            AddVertex(vertexHelper, topCenter + halfWidth, color, new Vector2(1f, 0f), new Vector2(1f, 0f));
            AddVertex(vertexHelper, bottomCenter + halfWidth, color, new Vector2(1f, 1f), new Vector2(1f, 0f));
            AddVertex(vertexHelper, bottomCenter - halfWidth, color, new Vector2(0f, 1f), new Vector2(1f, 0f));
            vertexHelper.AddTriangle(startIndex, startIndex + 1, startIndex + 2);
            vertexHelper.AddTriangle(startIndex, startIndex + 2, startIndex + 3);
        }

        private static void AddParticle(
            VertexHelper vertexHelper,
            Vector2 center,
            float size,
            Color color)
        {
            Vector2 halfSize = Vector2.one * size * 0.5f;
            int startIndex = vertexHelper.currentVertCount;
            AddVertex(vertexHelper, center + new Vector2(-halfSize.x, halfSize.y), color, new Vector2(0f, 1f), new Vector2(2f, 0f));
            AddVertex(vertexHelper, center + halfSize, color, new Vector2(1f, 1f), new Vector2(2f, 0f));
            AddVertex(vertexHelper, center + new Vector2(halfSize.x, -halfSize.y), color, new Vector2(1f, 0f), new Vector2(2f, 0f));
            AddVertex(vertexHelper, center - halfSize, color, new Vector2(0f, 0f), new Vector2(2f, 0f));
            vertexHelper.AddTriangle(startIndex, startIndex + 1, startIndex + 2);
            vertexHelper.AddTriangle(startIndex, startIndex + 2, startIndex + 3);
        }

        private static void AddVertex(
            VertexHelper vertexHelper,
            Vector2 position,
            Color color,
            Vector2 uv0,
            Vector2 uv1)
        {
            UIVertex vertex = UIVertex.simpleVert;
            vertex.position = position;
            vertex.color = color;
            vertex.uv0 = uv0;
            vertex.uv1 = uv1;
            vertexHelper.AddVert(vertex);
        }

        private static float LoopFade(float normalizedTravel, float startFade, float endFade)
        {
            return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(normalizedTravel / Mathf.Max(0.001f, startFade)))
                * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((1f - normalizedTravel) / Mathf.Max(0.001f, endFade)));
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
