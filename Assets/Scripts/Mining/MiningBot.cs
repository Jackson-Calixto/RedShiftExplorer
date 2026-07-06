using UnityEngine;
using RedShift.Core;
using RedShift.Knowledge;

namespace RedShift.Mining
{
    [System.Serializable]
    public class MiningBotConfig
    {
        [Range(0f, 1f)] public float power = 0.5f;
        [Range(0f, 1f)] public float capacity = 0.5f;
        public ResourceType specialization = ResourceType.Solid;
        [Range(0f, 100f)] public float energy = 100f;
    }

    public class MiningBot : MonoBehaviour
    {
        public MiningBotConfig config = new();

        public float GetMiningEfficiency(ResourceDefinition resource)
        {
            if (config.energy <= 0f) return 0f;

            float knowledgeFactor = 1f + KnowledgeManager.Instance.GetLevel(KnowledgeTopic.MiningCalibration) * 0.2f;
            float powerFactor = config.power * 2f;
            float specBonus = resource.type == config.specialization ? 1.3f : 1f;
            float calibration = knowledgeFactor * powerFactor * specBonus;

            config.energy -= 5f * Time.deltaTime;
            return calibration * config.capacity;
        }

        public void Recharge(float amount) => config.energy = Mathf.Min(100f, config.energy + amount);
    }
}
