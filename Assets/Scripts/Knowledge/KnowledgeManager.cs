using System.Collections.Generic;
using UnityEngine;
using RedShift.Core;

namespace RedShift.Knowledge
{
    public class KnowledgeManager : MonoBehaviour
    {
        public static KnowledgeManager Instance { get; private set; }

        readonly Dictionary<KnowledgeTopic, int> levels = new();

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            foreach (KnowledgeTopic topic in System.Enum.GetValues(typeof(KnowledgeTopic)))
                levels[topic] = 0;
        }

        public int GetLevel(KnowledgeTopic topic) => levels.TryGetValue(topic, out int level) ? level : 0;

        public bool HasLevel(KnowledgeTopic topic, int required) => GetLevel(topic) >= required;

        public void AddKnowledge(KnowledgeTopic topic, int amount = 1)
        {
            if (!levels.ContainsKey(topic))
                levels[topic] = 0;

            levels[topic] += amount;
            Debug.Log($"[Conhecimento] {topic} +{amount} → nível {levels[topic]}");
        }

        public void DownloadDataPack(DataPack pack)
        {
            if (pack == null) return;

            foreach (var entry in pack.knowledgeGrants)
                AddKnowledge(entry.topic, entry.amount);
        }
    }

    [System.Serializable]
    public struct KnowledgeGrant
    {
        public KnowledgeTopic topic;
        public int amount;
    }

    [CreateAssetMenu(fileName = "DataPack", menuName = "Red Shift/Data Pack")]
    public class DataPack : ScriptableObject
    {
        public string packName;
        [TextArea] public string description;
        public KnowledgeGrant[] knowledgeGrants;
    }
}
