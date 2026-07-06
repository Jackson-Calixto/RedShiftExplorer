using System.Collections.Generic;
using UnityEngine;
using RedShift.Core;
using RedShift.Knowledge;
using RedShift.Scanning;

namespace RedShift.World
{
    public class ResourceDeposit : MonoBehaviour
    {
        public ResourceDefinition[] resources;
        public bool requiresAnalysis;

        readonly HashSet<string> analyzedIds = new();

        public List<ScanHit> GetScanResults(RedShiftScanner scanner)
        {
            var results = new List<ScanHit>();
            int scanLevel = KnowledgeManager.Instance.GetLevel(KnowledgeTopic.RedShiftScanning);

            foreach (var resource in resources)
            {
                if (resource == null) continue;

                bool canDetect = CanDetect(resource, scanLevel, out bool wasHidden);
                if (!canDetect) continue;

                float confidence = CalculateConfidence(resource, scanLevel, scanner);
                results.Add(new ScanHit
                {
                    resource = resource,
                    confidence = confidence,
                    wasHidden = wasHidden,
                    note = wasHidden
                        ? "Assinatura espectral fraca — conhecimento avançado revelou este depósito."
                        : "Depósito identificado no espectro Red Shift."
                });
            }

            return results;
        }

        bool CanDetect(ResourceDefinition resource, int scanLevel, out bool wasHidden)
        {
            wasHidden = resource.requiredDiscoveryTier != DiscoveryTier.Visible;

            if (resource.requiredDiscoveryTier == DiscoveryTier.Visible)
                return true;

            if (resource.requiredDiscoveryTier == DiscoveryTier.BasicScan)
                return scanLevel >= 1;

            if (resource.requiredDiscoveryTier == DiscoveryTier.AdvancedScan)
                return scanLevel >= 2;

            if (resource.requiredDiscoveryTier == DiscoveryTier.DeepScan)
                return scanLevel >= 3;

            return false;
        }

        float CalculateConfidence(ResourceDefinition resource, int scanLevel, RedShiftScanner scanner)
        {
            float baseConfidence = 0.4f + scanLevel * 0.15f;
            if (KnowledgeManager.Instance.HasLevel(resource.requiredKnowledge, resource.requiredKnowledgeLevel))
                baseConfidence += 0.2f;

            return Mathf.Clamp01(baseConfidence);
        }

        public bool TryMine(ResourceDefinition resource, Mining.MiningBot bot, out float extractedAmount)
        {
            extractedAmount = 0f;
            if (resource == null || bot == null) return false;

            if (requiresAnalysis && !analyzedIds.Contains(resource.resourceId))
            {
                Debug.Log("[Mineração] Análise espectral necessária antes da extração.");
                return false;
            }

            if (!KnowledgeManager.Instance.HasLevel(resource.requiredKnowledge, resource.requiredKnowledgeLevel))
            {
                Debug.Log("[Mineração] Conhecimento insuficiente para extrair este material.");
                return false;
            }

            float efficiency = bot.GetMiningEfficiency(resource);
            if (efficiency <= 0f) return false;

            extractedAmount = efficiency / resource.miningDifficulty;
            return extractedAmount > 0f;
        }

        public void MarkAnalyzed(string resourceId) => analyzedIds.Add(resourceId);
    }
}
