using UnityEngine;
using RedShift.Core;
using RedShift.Knowledge;
using RedShift.Scanning;
using RedShift.Mining;
using RedShift.Logistics;
using RedShift.World;
using RedShift.AI;

namespace RedShift.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public BaseStation baseStation;
        public ResourceDeposit activeDeposit;
        public RedShiftScanner scanner;
        public MiningBot miningBot;
        public SpectralAnalyzer analyzer;
        public CargoHold cargo;
        public PlayerAIAssistant ai;
        public Transform ship;

        public ResourceDefinition commonResource;
        public ResourceDefinition rareResource;
        public DataPack basicDataPack;
        public DataPack advancedDataPack;

        public bool IsAtBase { get; private set; } = true;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void LeaveBase()
        {
            IsAtBase = false;
            var target = activeDeposit != null ? activeDeposit.transform.position : new Vector3(0f, 1f, 35f);
            ship.position = new Vector3(0f, 1f, 20f);
            var dir = target - ship.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f)
                ship.rotation = Quaternion.LookRotation(dir.normalized);
            Debug.Log("[Loop] Saiu da base. Dirija até o depósito (WASD) e escaneie com [E].");
        }

        public void ReturnToBase()
        {
            IsAtBase = true;
            ship.position = baseStation.spawnPoint != null
                ? baseStation.spawnPoint.position
                : Vector3.zero;
            baseStation.ProcessReturn(cargo);
            Debug.Log("[Loop] Retornou à base. Use [D] para download, [B] para sair novamente.");
        }
    }
}
