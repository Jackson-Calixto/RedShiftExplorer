using UnityEngine;
using UnityEngine.UI;
using RedShift.Core;
using RedShift.Knowledge;
using RedShift.Scanning;

namespace RedShift.UI
{
    public class PrototypeHUD : MonoBehaviour
    {
        Text statusText;
        Text aiLogText;
        InputField aiInput;
        GameManager gm;

        public void Initialize(GameManager gameManager, Canvas canvas)
        {
            gm = gameManager;

            var panel = CreatePanel(canvas.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1),
                new Vector2(10, -10), new Vector2(420, 280), new Color(0.04f, 0.07f, 0.12f, 0.82f));

            statusText = CreateText(panel.transform, "Status", 14, TextAnchor.UpperLeft,
                new Vector2(10, -10), new Vector2(400, 200));
            statusText.color = new Color(0.75f, 0.9f, 1f);

            var aiPanel = CreatePanel(canvas.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0),
                new Vector2(-10, 10), new Vector2(400, 200), new Color(0.03f, 0.06f, 0.1f, 0.88f));

            aiLogText = CreateText(aiPanel.transform, "JARVIS aguardando...", 13, TextAnchor.LowerLeft,
                new Vector2(10, 50), new Vector2(380, 100));
            aiLogText.color = new Color(0.6f, 0.85f, 1f);

            aiInput = CreateInput(aiPanel.transform, new Vector2(10, 10), new Vector2(300, 30));
            CreateButton(aiPanel.transform, "Perguntar", new Vector2(320, 10), new Vector2(70, 30), OnAskAI);

            CreateControlsHelp(canvas);
        }

        void CreateControlsHelp(Canvas canvas)
        {
            var help = CreateText(canvas.transform,
                "[B] Sair/Voltar base  |  [E] Scan  |  [A] Analisar  |  [M] Minerar  |  [D] Download  |  [R] Recarregar bot",
                12, TextAnchor.LowerCenter, new Vector2(0, 20), new Vector2(900, 30));
            var rt = help.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0);
            rt.anchorMax = new Vector2(0.5f, 0);
            rt.pivot = new Vector2(0.5f, 0);
        }

        void Update()
        {
            if (gm == null) return;

            var km = KnowledgeManager.Instance;
            string scanState = gm.scanner.IsScanning
                ? $"Escaneando... {gm.scanner.ScanProgress:P0}"
                : "Scanner pronto";

            string analyzeState = gm.analyzer.IsAnalyzing
                ? $"Analisando... {gm.analyzer.Progress:P0}"
                : "Analisador pronto";

            statusText.text =
                $"=== RED SHIFT EXPLORER (MVP) ===\n" +
                $"Local: {(gm.IsAtBase ? "BASE" : "ESPAÇO")}\n" +
                $"Carga: {gm.cargo.CurrentLoad:F1}/{gm.cargo.maxCapacity:F1}\n" +
                $"Energia Bot: {gm.miningBot.config.energy:F0}%\n" +
                $"{scanState} | {analyzeState}\n\n" +
                $"Conhecimento:\n" +
                $"  Red Shift: {km.GetLevel(KnowledgeTopic.RedShiftScanning)}\n" +
                $"  Espectral: {km.GetLevel(KnowledgeTopic.SpectralAnalysis)}\n" +
                $"  Mineração: {km.GetLevel(KnowledgeTopic.MiningCalibration)}\n" +
                $"  Materiais Raros: {km.GetLevel(KnowledgeTopic.RareMaterials)}";
        }

        void OnAskAI()
        {
            string response = gm.ai.Ask(aiInput.text);
            aiLogText.text = response;
        }

        static RectTransform CreatePanel(Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
            Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            go.GetComponent<Image>().color = color;
            return rt;
        }

        static Text CreateText(Transform parent, string content, int fontSize, TextAnchor anchor,
            Vector2 pos, Vector2 size)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = pos;
            rt.offsetMax = new Vector2(pos.x + size.x, pos.y - size.y);
            var text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = anchor;
            text.text = content;
            return text;
        }

        static InputField CreateInput(Transform parent, Vector2 pos, Vector2 size)
        {
            var go = new GameObject("Input", typeof(RectTransform), typeof(Image), typeof(InputField));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.zero;
            rt.pivot = Vector2.zero;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            go.GetComponent<Image>().color = new Color(0.15f, 0.15f, 0.2f);

            var textGo = new GameObject("Text", typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(go.transform, false);
            var textRt = textGo.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(5, 0);
            textRt.offsetMax = new Vector2(-5, 0);
            var text = textGo.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 13;
            text.color = Color.white;
            text.supportRichText = false;

            var input = go.GetComponent<InputField>();
            input.textComponent = text;
            input.placeholder = text;
            return input;
        }

        static void CreateButton(Transform parent, string label, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject("Button", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.zero;
            rt.pivot = Vector2.zero;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            go.GetComponent<Image>().color = new Color(0.1f, 0.35f, 0.55f, 0.95f);
            go.GetComponent<Button>().onClick.AddListener(onClick);

            var textGo = new GameObject("Text", typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(go.transform, false);
            var textRt = textGo.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;
            var text = textGo.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 12;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.text = label;
        }
    }
}
