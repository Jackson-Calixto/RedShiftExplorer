using UnityEngine;
using RedShift.Core;
using RedShift.Knowledge;

namespace RedShift.AI
{
    public class PlayerAIAssistant : MonoBehaviour
    {
        public string assistantName = "JARVIS";

        public string Ask(string question)
        {
            var quality = QuestionAnalyzer.Evaluate(question);
            int knowledge = KnowledgeManager.Instance.GetLevel(KnowledgeTopic.RedShiftScanning)
                + KnowledgeManager.Instance.GetLevel(KnowledgeTopic.RareMaterials);

            return quality switch
            {
                QuestionQuality.Vague => BuildVagueResponse(),
                QuestionQuality.Moderate => BuildModerateResponse(question, knowledge),
                QuestionQuality.Specific => BuildSpecificResponse(question, knowledge),
                _ => "Reformule sua pergunta, Comandante."
            };
        }

        string BuildVagueResponse() =>
            $"[{assistantName}] Detecto curiosidade, mas preciso de mais contexto. " +
            "Tente perguntar sobre um sistema específico: scanner Red Shift, análise espectral ou mineração.";

        string BuildModerateResponse(string question, int knowledge)
        {
            string q = question.ToLower();
            if (q.Contains("raro") || q.Contains("oculto"))
            {
                if (knowledge < 2)
                    return $"[{assistantName}] Materiais raros podem existir sem assinatura visível. Eleve seu conhecimento de escaneamento na base.";
                return $"[{assistantName}] Assinaturas ocultas respondem a scans prolongados com nave estável e conhecimento Red Shift nível 2+.";
            }

            if (q.Contains("scan") || q.Contains("red shift"))
                return $"[{assistantName}] Mantenha a nave estável, aponte para o depósito e aguarde o ciclo completo. Conhecimento amplia o alcance espectral.";

            return $"[{assistantName}] Análise parcial concluída. Seja mais específico sobre o subsistema que deseja entender.";
        }

        string BuildSpecificResponse(string question, int knowledge)
        {
            string q = question.ToLower();

            if (q.Contains("ferro") || q.Contains("comum"))
                return $"[{assistantName}] Ferro Regolítico: assinatura visível, dificuldade baixa. Extração direta após scan. Ideal para calibrar seu bot.";

            if (q.Contains("prisma") || q.Contains("raro") || q.Contains("oculto"))
            {
                if (knowledge < 2)
                    return $"[{assistantName}] Detecto referência ao Cristal Prisma. Sem conhecimento avançado, permanece invisível ao Red Shift básico. Baixe o pacote 'Espectro Avançado' na base.";
                return $"[{assistantName}] Cristal Prisma: assinatura Deep Scan, pureza 0.97, valor extremo. Requer análise espectral antes da extração. Calibre potência do bot em 70%+.";
            }

            if (q.Contains("cooper") || q.Contains("dois scanner"))
                return $"[{assistantName}] Scanners cooperativos reduzem tempo em 25% por unidade adicional e elevam confiança. Mesma assinatura de jogador ou link cooperativo necessário.";

            if (q.Contains("calibr") || q.Contains("bot"))
                return $"[{assistantName}] Calibração: potência afeta velocidade, capacidade limita carga, especialização dá +30% no tipo correto. Conhecimento de Mineração multiplica eficiência.";

            return $"[{assistantName}] Consulta processada. Com seu nível atual ({knowledge}), recomendo: scan → análise → calibração → extração → retorno à base.";
        }
    }
}
