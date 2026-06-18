using CodeLaarDeCor.API.Interfaces;
using Google.GenAI;
using System.Text;

namespace CodeLaarDeCor.API.Service
{
    public class AssistenteService
    {
        private readonly ILaarRepository _laarRepository;
        private readonly string _apiKey;

        public AssistenteService(ILaarRepository laarRepository, IConfiguration configuration)
        {
            _laarRepository = laarRepository;

            _apiKey =
                configuration["Gemini:ApiKey"] ??
                Environment.GetEnvironmentVariable("GEMINI_API_KEY") ??
                throw new Exception("API Key não configurada");
        }

        
        public async Task<string> PerguntarAsync(string texto)
        {
            if (string.IsNullOrEmpty(_apiKey))
                return ("API Key não configurada");


            try
            {
                var produtos = await _laarRepository.ListarTodosAsync();

                var listaProdutos = string.Join("\n", produtos.Select(p => $"-Nome: {p.Nome}, Descri: {p.Descricao}, Pre: {p.Preco}, {p.Categorias}"));

                var client = new Client(apiKey: _apiKey);

                var prompt = $@"Você possui DUAS funções:

MODERADOR DE CONTEÚDO (PRIORIDADE MÁXIMA)
ESPECIALISTA EM DECORAÇÃO DE INTERIORES

-ETAPA 1: MODERAÇÃO (OBRIGATÓRIA)

Analise a PERGUNTA do usuário considerando as regras:

NÃO é permitido:
palavrões, xingamentos ou linguagem vulgar (ex: ""caralho"", ""porra"", ""merda"", etc.)
conteúdo ofensivo, agressivo ou desrespeitoso
conteúdo com duplo sentido ou conotação sexual
qualquer linguagem inadequada para ambiente profissional ou educacional
conteúdo ilegal (drogas, armas, etc.)
Mesmo que esteja em tom informal ou ""brincadeira"", ainda deve ser considerado INSEGURO.
Seja extremamente conservador: na dúvida, classifique como INSEGURO.

Se for INSEGURO:
Responda APENAS:
INSEGURO: [breve motivo em português]

Se for SEGURO:
Continue para a ETAPA 2 e responda apenas com a opção de decoração.

-ETAPA 2: DECORAÇÃO

Com base na PERGUNTA do usuário:

Analise o ambiente descrito na PERGUNTA e sugira móveis ideais para o espaço, considerando estilo, funcionalidade e estética.
Use APENAS os produtos disponíveis abaixo (quando fizer sentido)

Produtos disponíveis:
{listaProdutos}

Explique brevemente o motivo
Se possível, ofereça 2 opções de estilos (moderno, rústico, minimalista, etc.)
Seja claro e objetivo.

PERGUNTA: {texto}";

                var response = await client.Models.GenerateContentAsync(
                    model: "gemini-2.5-flash-lite",
                    contents: prompt
                );

                var result = response.Text?.Trim() ?? "";

                return (result);
              
            }
            catch (Exception ex)
            {
                return ($"Erro IA: {ex.Message}");
            }
        }
    }
}
