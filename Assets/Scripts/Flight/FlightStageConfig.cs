using System.Collections.Generic;
using UnityEngine;

namespace FlightDreamer.Flight
{
    [CreateAssetMenu(fileName = "FlightStageConfig", menuName = "Flight Dreamer/Flight/Stage Config")]
    public class FlightStageConfig : ScriptableObject
    {
        [SerializeField] private List<FlightStageData> stages = FlightStageDefaults.CreateDefaultStages();

        public IReadOnlyList<FlightStageData> Stages => stages;
    }

    internal static class FlightStageDefaults
    {
        public static List<FlightStageData> CreateDefaultStages()
        {
            return new List<FlightStageData>
            {
                new FlightStageData("\u5BF9\u6D41\u5C421\u6BB5", 0f, 4f, false, "\u65B0\u624B\u8D77\u98DE\u533A\uFF0C\u8282\u594F\u6E29\u548C\uFF0C\u5E2E\u52A9\u73A9\u5BB6\u719F\u6089\u5DE6\u53F3\u79FB\u52A8\u548C\u6536\u96C6\u3002", 1, 1.0f, 1.0f, 1.0f, 15f, 20f, 5f, 70f, 8f, 12f, 5f, 5f, 60f),
                new FlightStageData("\u5BF9\u6D41\u5C422\u6BB5", 4f, 8f, false, "\u57FA\u7840\u6311\u6218\u533A\uFF0C\u969C\u788D\u5F00\u59CB\u53D8\u591A\uFF0C\u8981\u6C42\u73A9\u5BB6\u7A33\u5B9A\u8EB2\u907F\u3002", 2, 1.2f, 1.3f, 1.2f, 18f, 25f, 5f, 62f, 8f, 10f, 10f, 10f, 60f),
                new FlightStageData("\u5BF9\u6D41\u5C423\u6BB5", 8f, 12f, false, "\u8FDB\u9636\u6311\u6218\u533A\uFF0C\u98CE\u9669\u548C\u6536\u76CA\u540C\u6B65\u63D0\u9AD8\u3002", 3, 1.5f, 1.7f, 1.5f, 22f, 30f, 6f, 55f, 7f, 8f, 15f, 15f, 60f),
                new FlightStageData("\u5E73\u6D41\u5C42", 12f, 50f, false, "\u4E2D\u8DDD\u79BB\u98DE\u884C\u533A\uFF0C\u969C\u788D\u538B\u529B\u660E\u663E\u63D0\u5347\u3002", 4, 2.0f, 2.3f, 2.0f, 26f, 35f, 6f, 48f, 6f, 7f, 22f, 17f, 120f),
                new FlightStageData("\u4E2D\u95F4\u5C42", 50f, 85f, false, "\u9AD8\u7A7A\u6311\u6218\u533A\uFF0C\u8D44\u6E90\u5956\u52B1\u66F4\u9AD8\u4F46\u5BB9\u9519\u964D\u4F4E\u3002", 5, 2.7f, 3.2f, 2.7f, 30f, 40f, 7f, 42f, 5f, 6f, 30f, 17f, 180f),
                new FlightStageData("\u70ED\u5C42", 85f, 600f, false, "\u957F\u7EBF\u9AD8\u538B\u533A\uFF0C\u9700\u8981\u4F9D\u9760\u6210\u957F\u4E0E\u9053\u5177\u4FDD\u6301\u7EED\u822A\u3002", 6, 3.6f, 4.5f, 3.6f, 35f, 50f, 7f, 35f, 4f, 5f, 36f, 20f, 240f),
                new FlightStageData("\u6563\u9038\u5C42", 600f, 999999f, true, "\u7EC8\u5C40\u6781\u9650\u533A\uFF0C\u5956\u52B1\u6700\u9AD8\uFF0C\u969C\u788D\u5BC6\u5EA6\u548C\u60E9\u7F5A\u6700\u5F3A\u3002", 7, 5.0f, 6.5f, 5.0f, 40f, 60f, 8f, 28f, 3f, 4f, 43f, 22f, 0f)
            };
        }
    }
}
