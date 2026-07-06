using UnityEngine;
using RedShift.Core;
using RedShift.Knowledge;

namespace RedShift.World
{
    public class BaseStation : MonoBehaviour
    {
        public DataPack[] availableDownloads;
        public Transform spawnPoint;

        int downloadedIndex;

        public void DownloadNextDataPack()
        {
            if (availableDownloads == null || availableDownloads.Length == 0) return;

            var pack = availableDownloads[downloadedIndex % availableDownloads.Length];
            KnowledgeManager.Instance.DownloadDataPack(pack);
            Debug.Log($"[Base] Download concluído: {pack.packName}");
            downloadedIndex++;
        }

        public void ProcessReturn(Logistics.CargoHold cargo)
        {
            cargo.UnloadAll();
            KnowledgeManager.Instance.AddKnowledge(KnowledgeTopic.Navigation);
            Debug.Log("[Base] Retorno processado. Conhecimento de navegação +1.");
        }
    }
}
