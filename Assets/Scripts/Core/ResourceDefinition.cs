using UnityEngine;
using RedShift.Core;

namespace RedShift.Core
{
    [CreateAssetMenu(fileName = "ResourceDefinition", menuName = "Red Shift/Resource Definition")]
    public class ResourceDefinition : ScriptableObject
    {
        public string resourceId;
        public string displayName;
        [TextArea] public string description;
        public ResourceType type;
        public DiscoveryTier requiredDiscoveryTier;
        public KnowledgeTopic requiredKnowledge;
        public int requiredKnowledgeLevel;
        public float baseValue;
        public float purity = 1f;
        public Color spectralColor = Color.white;
        public float miningDifficulty = 1f;
    }
}
