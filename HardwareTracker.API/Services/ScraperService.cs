using HtmlAgilityPack;
using System.Globalization;
using System.Text.RegularExpressions;

namespace HardwareTracker.API.Services;

public class ScraperService
{
    private readonly HttpClient _httpClient;

    public ScraperService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<decimal> ObterPrecoAtualAsync(string url)
    {
        // Define cabeçalhos completos para simular uma requisição orgânica de um navegador moderno
        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
        _httpClient.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8");
        _httpClient.DefaultRequestHeaders.Add("Accept-Language", "pt-BR,pt;q=0.9,en-US;q=0.8,en;q=0.7");

        var html = await _httpClient.GetStringAsync(url);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // 1. Estratégia dos Dados Estruturados (JSON-LD) - Altamente estável e imune a mudanças de CSS visual
        var jsonLdNodes = doc.DocumentNode.SelectNodes("//script[@type='application/ld+json']");
        if (jsonLdNodes != null)
        {
            foreach (var node in jsonLdNodes)
            {
                var jsonTexto = node.InnerText;
                if (jsonTexto.Contains("\"price\"") || jsonTexto.Contains("price"))
                {
                    // Encontra o valor associado à chave "price" usando Regex no JSON bruto
                    var match = Regex.Match(jsonTexto, @"""price""\s*:\s*""?([\d.,]+)""?");
                    if (match.Success)
                    {
                        string precoTexto = match.Groups[1].Value;

                        // Tratamento corretivo: Remove caracteres residuais do JSON como vírgulas ou pontos no final
                        precoTexto = precoTexto.TrimEnd(',', '.').Trim();

                        // Trata se o JSON vier formatado em padrão BR (ex: 1629,99) transformando em americano (1629.99)
                        if (precoTexto.Contains(',') && !precoTexto.Contains('.'))
                        {
                            precoTexto = precoTexto.Replace(",", ".");
                        }
                        else if (precoTexto.Contains(',') && precoTexto.Contains('.'))
                        {
                            precoTexto = precoTexto.Replace(".", "").Replace(",", ".");
                        }

                        if (decimal.TryParse(precoTexto, CultureInfo.InvariantCulture, out decimal precoJson))
                        {
                            return precoJson;
                        }
                    }
                }
            }
        }

        // 2. Estratégia de Fallback caso o JSON-LD mude de local
        var precoNode = doc.DocumentNode.SelectSingleNode("//h4[contains(@class, 'finalPrice')]")
                     ?? doc.DocumentNode.SelectSingleNode("//b[contains(@class, 'regularPrice')]")
                     ?? doc.DocumentNode.SelectSingleNode("//meta[@property='product:price:amount']");

        if (precoNode == null)
        {
            throw new Exception("Não foi possível encontrar o preço estruturado ou visual na página do KaBuM!");
        }

        // Se encontrou via meta tag
        if (precoNode.Name == "meta")
        {
            var precoMeta = precoNode.GetAttributeValue("content", "0");
            precoMeta = precoMeta.TrimEnd(',', '.').Replace(",", ".").Trim();
            return decimal.Parse(precoMeta, CultureInfo.InvariantCulture);
        }

        return ExtrairPrecoDecimal(precoNode.InnerText);
    }

    private decimal ExtrairPrecoDecimal(string texto)
    {
        // Remove tudo que não for número, vírgula ou ponto
        string apenasNumeros = Regex.Replace(texto, @"[^\d,.]", "");

        // Remove pontuações órfãs do início ou fim da string limpa
        apenasNumeros = apenasNumeros.TrimEnd(',', '.').TrimStart(',', '.').Trim();

        // Ajusta formatos pontuados comuns no Brasil (ex: 1.500,00 -> 1500.00)
        if (apenasNumeros.Contains(',') && apenasNumeros.Contains('.'))
            apenasNumeros = apenasNumeros.Replace(".", "").Replace(",", ".");
        else if (apenasNumeros.Contains(','))
            apenasNumeros = apenasNumeros.Replace(",", ".");

        return decimal.Parse(apenasNumeros, CultureInfo.InvariantCulture);
    }
}