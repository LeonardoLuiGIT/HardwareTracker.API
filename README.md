# HardwareTracker.API 🚀

Trata-se de um serviço em segundo plano (Worker Service) desenvolvido em **.NET** focado no monitoramento estratégico e automatizado de preços de hardware no e-commerce brasileiro (com foco inicial na plataforma KaBuM!).

## 🛠️ Tecnologias e Conceitos Utilizados
- **.NET 8+** (Worker Services / Background Tasks)
- **Entity Framework Core** para persistência e mapeamento de dados.
- **SQL Server** como banco de dados relacional para tracking de histórico.
- **HtmlAgilityPack & Regex** para técnicas avançadas de Web Scraping e extração de dados estruturados (JSON-LD).
- **HttpClient** customizado simulando requisições orgânicas (User-Agents).
- **Discord Webhooks** para sistema de alertas e notificações em tempo real.

## 🎯 Desafios Solucionados no Projeto
- **Tratamento de Dados Voláteis:** Implementação de regras regex e manipulação de `CultureInfo` para normalização de strings monetárias dinâmicas em valores `decimal` limpos.
- **Resiliência de Banco de Dados:** Modelagem e correção de chaves estrangeiras (`FK`) explícitas via scripts estruturados e gerenciamento de concorrência com o EF Core.
- **Fallback de Scraping:** Arquitetura lógica que lê os dados estruturados em JSON invisíveis na página e, em caso de falha, chaveia automaticamente para seletores visuais do HTML.
