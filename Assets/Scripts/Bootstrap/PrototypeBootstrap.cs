using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using RedShift.Core;
using RedShift.Knowledge;
using RedShift.Scanning;
using RedShift.Mining;
using RedShift.Logistics;
using RedShift.World;
using RedShift.AI;
using RedShift.Player;
using RedShift.UI;
using RedShift.Visual;

namespace RedShift.Bootstrap
{
    public class PrototypeBootstrap : MonoBehaviour
    {
        void Start()
        {
            EnsureEventSystem();
            var resources = CreateResources();
            var dataPacks = CreateDataPacks(resources);
            var scene = BuildScene(resources, dataPacks);
            SetupHUD(scene);
            Debug.Log("[Bootstrap] Protótipo Red Shift Explorer pronto. Pressione [B] para iniciar o loop.");
        }

        static void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null) return;
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        (ResourceDefinition common, ResourceDefinition rare) CreateResources()
        {
            var common = ScriptableObject.CreateInstance<ResourceDefinition>();
            common.resourceId = "ferro_regolitico";
            common.displayName = "Ferro Regolítico";
            common.description = "Material comum visível em asteroides.";
            common.type = ResourceType.Solid;
            common.requiredDiscoveryTier = DiscoveryTier.Visible;
            common.requiredKnowledge = KnowledgeTopic.SpectralAnalysis;
            common.requiredKnowledgeLevel = 0;
            common.baseValue = 10f;
            common.purity = 0.6f;
            common.spectralColor = new Color(0.6f, 0.5f, 0.45f);
            common.miningDifficulty = 1f;

            var rare = ScriptableObject.CreateInstance<ResourceDefinition>();
            rare.resourceId = "cristal_prisma";
            rare.displayName = "Cristal Prisma";
            rare.description = "Material raro natural pronto. Invisível sem conhecimento avançado.";
            rare.type = ResourceType.ReadyMaterial;
            rare.requiredDiscoveryTier = DiscoveryTier.DeepScan;
            rare.requiredKnowledge = KnowledgeTopic.RareMaterials;
            rare.requiredKnowledgeLevel = 1;
            rare.baseValue = 500f;
            rare.purity = 0.97f;
            rare.spectralColor = new Color(0.3f, 0.8f, 1f);
            rare.miningDifficulty = 3f;

            return (common, rare);
        }

        (DataPack basic, DataPack advanced) CreateDataPacks((ResourceDefinition, ResourceDefinition) res)
        {
            var basic = ScriptableObject.CreateInstance<DataPack>();
            basic.packName = "Dados Básicos";
            basic.description = "Fundamentos de escaneamento.";
            basic.knowledgeGrants = new[]
            {
                new KnowledgeGrant { topic = KnowledgeTopic.RedShiftScanning, amount = 1 }
            };

            var advanced = ScriptableObject.CreateInstance<DataPack>();
            advanced.packName = "Espectro Avançado";
            advanced.description = "Revela assinaturas ocultas.";
            advanced.knowledgeGrants = new[]
            {
                new KnowledgeGrant { topic = KnowledgeTopic.RedShiftScanning, amount = 2 },
                new KnowledgeGrant { topic = KnowledgeTopic.RareMaterials, amount = 1 },
                new KnowledgeGrant { topic = KnowledgeTopic.SpectralAnalysis, amount = 1 }
            };

            return (basic, advanced);
        }

        GameManager BuildScene(
            (ResourceDefinition common, ResourceDefinition rare) resources,
            (DataPack basic, DataPack advanced) packs)
        {
            SpaceVisuals.ApplyEnvironment();
            SpaceVisuals.SetupLighting();

            var systems = new GameObject("Systems");
            systems.AddComponent<KnowledgeManager>();
            var gm = systems.AddComponent<GameManager>();

            var baseGo = SpaceVisuals.BuildBaseStation(Vector3.zero);
            var baseStation = baseGo.AddComponent<BaseStation>();
            baseStation.availableDownloads = new[] { packs.basic, packs.advanced };
            var spawn = new GameObject("SpawnPoint").transform;
            spawn.SetParent(baseGo.transform);
            spawn.localPosition = new Vector3(0, 1.5f, -4f);
            baseStation.spawnPoint = spawn;

            var depositGo = SpaceVisuals.BuildDeposit(new Vector3(0f, 1f, 35f));
            var deposit = depositGo.AddComponent<ResourceDeposit>();
            deposit.resources = new[] { resources.common, resources.rare };
            deposit.requiresAnalysis = true;
            var depositCollider = depositGo.AddComponent<SphereCollider>();
            depositCollider.radius = 3.5f;
            depositCollider.center = Vector3.zero;

            var shipFacing = Quaternion.LookRotation(new Vector3(0f, 0f, 1f));
            var ship = SpaceVisuals.BuildShip(spawn.position, shipFacing);
            ship.AddComponent<ShipController>();
            ship.AddComponent<ShipStability>();

            var scannerObj = new GameObject("RedShiftScanner");
            scannerObj.transform.SetParent(ship.transform);
            scannerObj.transform.localPosition = new Vector3(0, 0, 1f);
            var scanner = scannerObj.AddComponent<RedShiftScanner>();
            scannerObj.AddComponent<ScanBeamVisual>();

            var bot = ship.AddComponent<MiningBot>();
            bot.config.power = 0.5f;
            bot.config.capacity = 0.5f;
            bot.config.specialization = ResourceType.Solid;

            var analyzer = ship.AddComponent<SpectralAnalyzer>();
            var cargo = ship.AddComponent<CargoHold>();
            var ai = ship.AddComponent<PlayerAIAssistant>();

            var input = ship.AddComponent<PrototypeInput>();
            input.Initialize(gm, baseStation, deposit, scanner, bot, analyzer, cargo);

            gm.baseStation = baseStation;
            gm.activeDeposit = deposit;
            gm.scanner = scanner;
            gm.miningBot = bot;
            gm.analyzer = analyzer;
            gm.cargo = cargo;
            gm.ai = ai;
            gm.ship = ship.transform;
            gm.commonResource = resources.common;
            gm.rareResource = resources.rare;
            gm.basicDataPack = packs.basic;
            gm.advancedDataPack = packs.advanced;

            var cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                cam = camGo.AddComponent<Camera>();
                camGo.tag = "MainCamera";
                camGo.AddComponent<AudioListener>();
            }
            cam.clearFlags = RenderSettings.skybox != null
                ? CameraClearFlags.Skybox
                : CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.01f, 0.015f, 0.04f);
            cam.fieldOfView = 58f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 500f;
            var follow = cam.gameObject.AddComponent<CameraFollow>();
            follow.target = ship.transform;
            follow.offset = new Vector3(0, 5f, -10f);

            return gm;
        }

        void SetupHUD(GameManager gm)
        {
            var canvasGo = new GameObject("HUD Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();
            canvasGo.AddComponent<PrototypeHUD>().Initialize(gm, canvas);
        }
    }

    public class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0, 5f, -10f);
        public float smooth = 6f;

        void LateUpdate()
        {
            if (target == null) return;
            var desired = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * smooth);
            var lookAt = target.position + target.forward * 6f;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookAt - transform.position), Time.deltaTime * smooth);
        }
    }

    public class PrototypeInput : MonoBehaviour
    {
        GameManager gm;
        BaseStation baseStation;
        ResourceDeposit deposit;
        RedShiftScanner scanner;
        MiningBot bot;
        SpectralAnalyzer analyzer;
        CargoHold cargo;

        public void Initialize(GameManager gameManager, BaseStation baseStation, ResourceDeposit deposit,
            RedShiftScanner scanner, MiningBot bot, SpectralAnalyzer analyzer, CargoHold cargo)
        {
            gm = gameManager;
            this.baseStation = baseStation;
            this.deposit = deposit;
            this.scanner = scanner;
            this.bot = bot;
            this.analyzer = analyzer;
            this.cargo = cargo;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.B))
            {
                if (gm.IsAtBase) gm.LeaveBase();
                else gm.ReturnToBase();
            }

            if (Input.GetKeyDown(KeyCode.D) && gm.IsAtBase)
                baseStation.DownloadNextDataPack();

            if (Input.GetKeyDown(KeyCode.E) && !gm.IsAtBase)
            {
                if (Vector3.Distance(transform.position, deposit.transform.position) < 12f)
                    scanner.BeginScan(deposit.transform);
                else
                    Debug.Log("[Scan] Aproxime-se do depósito.");
            }

            if (Input.GetKeyDown(KeyCode.A) && !gm.IsAtBase)
            {
                var target = FindBestVisibleResource();
                if (target != null)
                    analyzer.BeginAnalysis(deposit, target);
            }

            if (Input.GetKeyDown(KeyCode.M) && !gm.IsAtBase)
            {
                TryMine();
            }

            if (Input.GetKeyDown(KeyCode.R) && gm.IsAtBase)
            {
                bot.Recharge(100f);
                Debug.Log("[Bot] Energia recarregada na base.");
            }
        }

        ResourceDefinition FindBestVisibleResource()
        {
            var hits = deposit.GetScanResults(scanner);
            return hits.Count > 0 ? hits[0].resource : null;
        }

        void TryMine()
        {
            var hits = deposit.GetScanResults(scanner);
            foreach (var hit in hits)
            {
                if (deposit.TryMine(hit.resource, bot, out float amount))
                {
                    if (cargo.TryAdd(hit.resource, amount))
                        Debug.Log($"[Mineração] +{amount:F2} {hit.resource.displayName}");
                    else
                        Debug.Log("[Mineração] Carga cheia! Retorne à base.");
                    return;
                }
            }
            Debug.Log("[Mineração] Nenhum recurso disponível. Escaneie, analise e adquira conhecimento.");
        }
    }
}
