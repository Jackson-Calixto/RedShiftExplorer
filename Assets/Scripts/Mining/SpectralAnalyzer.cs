using UnityEngine;
using RedShift.Core;
using RedShift.Knowledge;
using RedShift.World;

namespace RedShift.Mining
{
    public class SpectralAnalyzer : MonoBehaviour
    {
        public float analysisDuration = 2f;

        float progress;
        ResourceDeposit currentDeposit;
        ResourceDefinition currentResource;
        bool isAnalyzing;

        public bool IsAnalyzing => isAnalyzing;
        public float Progress => progress;

        public void BeginAnalysis(ResourceDeposit deposit, ResourceDefinition resource)
        {
            if (deposit == null || resource == null) return;
            currentDeposit = deposit;
            currentResource = resource;
            isAnalyzing = true;
            progress = 0f;
        }

        void Update()
        {
            if (!isAnalyzing) return;

            float speed = 1f + KnowledgeManager.Instance.GetLevel(KnowledgeTopic.SpectralAnalysis) * 0.25f;
            progress += Time.deltaTime * speed / analysisDuration;

            if (progress >= 1f)
                CompleteAnalysis();
        }

        void CompleteAnalysis()
        {
            isAnalyzing = false;
            progress = 0f;

            if (currentDeposit != null && currentResource != null)
            {
                currentDeposit.MarkAnalyzed(currentResource.resourceId);
                KnowledgeManager.Instance.AddKnowledge(KnowledgeTopic.SpectralAnalysis);
                Debug.Log($"[Análise] {currentResource.displayName} identificado. Mineração liberada.");
            }

            currentDeposit = null;
            currentResource = null;
        }
    }
}
