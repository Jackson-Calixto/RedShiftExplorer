using System.Collections.Generic;
using UnityEngine;
using RedShift.Core;
using RedShift.Knowledge;
using RedShift.World;

namespace RedShift.Scanning
{
    public struct ScanHit
    {
        public ResourceDefinition resource;
        public float confidence;
        public bool wasHidden;
        public string note;
    }

    public class RedShiftScanner : MonoBehaviour
    {
        [Header("Scanner")]
        public float baseScanDuration = 3f;
        public float aimToleranceDegrees = 15f;
        public float minStability = 0.6f;
        public LayerMask depositLayer;

        [Header("Cooperative")]
        public int activeScanners = 1;

        float scanProgress;
        bool isScanning;
        Transform currentTarget;
        ShipStability shipStability;

        public bool IsScanning => isScanning;
        public float ScanProgress => scanProgress;

        void Awake()
        {
            shipStability = GetComponentInParent<ShipStability>();
        }

        public void BeginScan(Transform deposit)
        {
            if (deposit == null) return;
            currentTarget = deposit;
            isScanning = true;
            scanProgress = 0f;
        }

        public void CancelScan()
        {
            isScanning = false;
            scanProgress = 0f;
            currentTarget = null;
        }

        void Update()
        {
            if (!isScanning || currentTarget == null) return;

            float aimScore = EvaluateAim(currentTarget);
            float stability = shipStability != null ? shipStability.Stability : 1f;

            if (aimScore < 0.5f || stability < minStability)
            {
                scanProgress = Mathf.Max(0f, scanProgress - Time.deltaTime * 0.5f);
                return;
            }

            float knowledgeBonus = 1f + KnowledgeManager.Instance.GetLevel(KnowledgeTopic.RedShiftScanning) * 0.15f;
            float coopBonus = 1f + (activeScanners - 1) * 0.25f;
            float rate = (aimScore * stability * knowledgeBonus * coopBonus) / baseScanDuration;
            scanProgress += rate * Time.deltaTime;

            if (scanProgress >= 1f)
                CompleteScan();
        }

        float EvaluateAim(Transform target)
        {
            Vector3 toTarget = (target.position - transform.position).normalized;
            float angle = Vector3.Angle(transform.forward, toTarget);
            return Mathf.Clamp01(1f - angle / aimToleranceDegrees);
        }

        void CompleteScan()
        {
            isScanning = false;
            scanProgress = 0f;

            var deposit = currentTarget.GetComponent<ResourceDeposit>();
            if (deposit == null) return;

            var hits = deposit.GetScanResults(this);
            foreach (var hit in hits)
            {
                string hidden = hit.wasHidden ? " [DESCOBERTA OCULTA]" : "";
                Debug.Log($"[Red Shift] {hit.resource.displayName} — confiança {hit.confidence:P0}{hidden}. {hit.note}");
            }

            GameEvents.RaiseScanCompleted(hits);
            currentTarget = null;
        }
    }

    public class ShipStability : MonoBehaviour
    {
        public float Stability { get; private set; } = 1f;

        [SerializeField] float driftAmount = 2f;
        Vector3 lastPosition;

        void Start() => lastPosition = transform.position;

        void Update()
        {
            float speed = (transform.position - lastPosition).magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
            lastPosition = transform.position;
            Stability = Mathf.Clamp01(1f - speed / driftAmount);
        }
    }

    public static class GameEvents
    {
        public static event System.Action<IReadOnlyList<ScanHit>> OnScanCompleted;

        public static void RaiseScanCompleted(IReadOnlyList<ScanHit> hits) =>
            OnScanCompleted?.Invoke(hits);
    }
}
