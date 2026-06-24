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
        // Define um cabeçalho para o site não bloquear a requisição simulando um navegador real
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var html = await _httpClient.GetStringAsync(url);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // EXEMPLO: Procura por uma tag que contenha a classe 'preco' ou 'price'
        // Você precisará inspecionar o site desejado para ajustar esse nó.
        var precoNode = doc.DocumentNode.SelectSingleNode("//span[contains(@class, 'preco') or contains(@class, 'price')]");

        if (precoNode == null)
            throw new Exception("Não foi possível encontrar o preço na página.");

        return ExtrairPrecoDecimal(precoNode.InnerText);
    }

    private decimal ExtrairPrecoDecimal(string texto)
    {
        // Remove tudo que não for número, vírgula ou ponto
        string apenasNumeros = Regex.Replace(texto, @"[^\d,.]", "");

        // Ajusta formatos pontuados comuns no Brasil (ex: 1.500,00 -> 1500.00)
        if (apenasNumeros.Contains(',') && apenasNumeros.Contains('.'))
            apenasNumeros = apenasNumeros.Replace(".", "").Replace(",", ".");
        else if (apenasNumeros.Contains(','))
            apenasNumeros = apenasNumeros.Replace(",", ".");

        return decimal.Parse(apenasNumeros, CultureInfo.InvariantCulture);
    }
}