# ranGO! — Gestão logística para restaurantes

O **ranGO!** é um sistema desktop que centraliza, em um só lugar, toda a cadeia logística de um restaurante:
**estoque, fornecedores, cardápio e pedidos**, com um **dashboard** que se atualiza em tempo real.

## 🎯 Objetivo

Otimizar o fluxo logístico dos restaurantes de forma **organizada e centralizada**, para que o
**consumidor final nunca fique sem o prato que deseja** — nem receba a notícia, de surpresa, de que ele acabou.

Para isso, o ranGO! conecta as pontas da operação:

- o **estoque** mostra o que existe e o quanto falta para o mínimo/máximo de cada dia;
- os **fornecedores** e suas **entregas** ficam registrados, com prazo e produtos fornecidos;
- os **pratos do cardápio** são ligados aos **produtos do estoque** que usam como ingrediente;
- os **pedidos** acompanham o fluxo da cozinha até a mesa;
- o **dashboard** resume tudo isso e se atualiza sozinho a cada alteração.

## ✨ Funcionalidades

### Login e restaurante
- Acesso por e-mail e senha (senhas armazenadas com **BCrypt**).
- Cada usuário pertence a um restaurante: todos os dados exibidos são filtrados pelo restaurante do usuário logado.

### 📊 Dashboard (atualização automática)
- **Estoque**: quantidade de produtos ativos e ocupação do estoque em relação aos limites máximos do dia
  (dias úteis ou fim de semana).
- **Entrega em andamento**: fornecedor com entrega declarada.
- **Pedidos em andamento**: pedidos não fechados e quanto representam do total.
- **Pratos recém-adicionados**: os 3 últimos pratos do cardápio (clique para ver os detalhes).
- Atualiza **na hora** quando algo é incluído, editado ou excluído em qualquer tela, e consulta o banco
  periodicamente (a cada 30 s, enquanto visível) para refletir alterações feitas em outros computadores.

### 📦 Estoque
- Cadastro, edição, busca e exclusão de produtos: GTIN, nome, descrição, preço, unidade de medida,
  validade, quantidade atual e fornecedor.
- **Limites mínimo e máximo** por contexto: dias úteis, fins de semana e eventos.
- **Quitar produto**: dá baixa de uma quantidade do estoque.
- Busca por **código (PR-…)**, **GTIN** ou **nome**.

### 🤝 Fornecedores
- Cadastro com **consulta automática de CNPJ** (ReceitaWS) e **CEP** (ViaCEP).
- Telefone, e-mail, endereço, prazo de entrega e produtos fornecidos.
- **Declaração de entrega**: marca o fornecedor com entrega em andamento (uma por vez) e permite encerrá-la.
- Busca por **código (SP-…)**, **CNPJ** ou **nome**.

### 🍽️ Cardápio
- Pratos com nome, descrição, preço, **categoria**, **foto** e **ingredientes do estoque**.
- Fotos por botão ou arrastar e soltar, **otimizadas automaticamente** (até 1024 px, JPEG, orientação corrigida).
- Prato **indisponível** continua no cardápio, mas não entra em pedidos novos.
- Filtro por categoria e busca por **nome** ou **código (MN-…)**.

### 📋 Pedidos
- Mesa, garçom (usuário do restaurante), pratos com **total calculado na hora** e observações.
- Fluxo de status com um clique: **Novo → Preparando → Em atendimento → Fechado**.
- Abas por status, busca por **mesa** ou **código (PD-…)**.
- Pedido fechado pode ser **visualizado em detalhes** (somente leitura).
- O painel do cardápio abre ao lado dos pedidos, e a grade se reorganiza para ocupar a tela.

### 🔒 Dados preservados
- Todas as exclusões são **lógicas** (*soft delete*): o registro é apenas marcado como excluído.
  Pratos removidos do cardápio continuam no histórico dos pedidos em que já foram usados.
- Mensagens de erro amigáveis na tela; os detalhes técnicos vão para
  `%LOCALAPPDATA%\Rango\logs\rango-errors.log`.

### 🚧 Em breve
- **Backup e restauração dos dados** — a função está desabilitada e será implementada em uma versão futura.

## 🛠️ Tecnologias

| Camada | Tecnologia |
| --- | --- |
| Linguagem / plataforma | C# 12, [.NET 8](https://dotnet.microsoft.com/) |
| Interface | [Avalonia UI 11.3](https://avaloniaui.net/) (XAML, multiplataforma), Material.Avalonia, Svg.Skia, MessageBox.Avalonia |
| Arquitetura | MVVM com [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/), injeção de dependência (Microsoft.Extensions.DependencyInjection) |
| Acesso a dados | Entity Framework Core 8 + Npgsql |
| Banco de dados | PostgreSQL hospedado no [Supabase](https://supabase.com/) |
| Imagens | SkiaSharp (otimização das fotos); armazenamento local ou Supabase Storage |
| Segurança | BCrypt.Net-Next |
| Integrações | [ViaCEP](https://viacep.com.br/) e [ReceitaWS](https://receitaws.com.br/) |

### Estrutura do projeto

```
rango-avalonia/
├── MarketProject/        # Rango.App — aplicação desktop (Views, ViewModels, Controls, Styles, Assets)
├── Rango.Business/       # Regras de negócio: Models, DTOs, Services, Repositories, mapeamentos EF
├── database/             # schema.sql (estrutura do banco) e seed-demo.sql (usuário de demonstração)
└── rango.sln
```

## 🚀 Como executar

### Opção 1 — Baixar a versão pronta (sem instalar nada)

1. Acesse a página de [Releases](https://github.com/scacchetti07/ranGO-v1.0/releases) e baixe o arquivo do seu sistema:
   - **Windows (64 bits)**: `ranGO-win-x64-teste.zip`
   - **Linux (64 bits)**: `ranGO-linux-x64-teste.zip`

   Os pacotes `-teste` já vêm conectados ao banco de demonstração. Os pacotes `-publico` não trazem conexão:
   use-os com o seu próprio banco (veja [Configuração](#️-configuração)).
2. Extraia o arquivo em uma pasta.
4. Execute:
   - Windows: `Rango.App.exe` (se o SmartScreen avisar, clique em *Mais informações → Executar assim mesmo*;
     o executável não é assinado digitalmente).
   - Linux: `chmod +x Rango.App && ./Rango.App`

A versão publicada já inclui o .NET — não é necessário instalá-lo.

### Opção 2 — Executar pelo código-fonte

Pré-requisitos: [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0) e um banco PostgreSQL
(Supabase ou local).

```bash
git clone https://github.com/scacchetti07/ranGO-v1.0.git
cd ranGO-v1.0
dotnet restore rango.sln
dotnet run --project MarketProject/Rango.App.csproj
```

### Gerar a versão publicável

```bash
# Windows
dotnet publish MarketProject/Rango.App.csproj -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o dist/win-x64

# Linux
dotnet publish MarketProject/Rango.App.csproj -c Release -r linux-x64 --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o dist/linux-x64
```

## ⚙️ Configuração

### 1. Banco de dados

Para usar um banco próprio, crie um projeto no Supabase (ou um PostgreSQL 14+) e execute, no SQL Editor:

1. [`database/schema.sql`](database/schema.sql) — cria as tabelas;
2. [`database/seed-demo.sql`](database/seed-demo.sql) — cria um restaurante e o usuário de demonstração
   **admin@rango.demo / rango123** (troque a senha antes de usar de verdade).

As categorias do cardápio são criadas automaticamente no primeiro uso.

### 2. Conexão

Crie um arquivo **`appsettings.Local.json`** ao lado do executável (ou em `MarketProject/` ao rodar pelo
código). Ele sobrescreve o `appsettings.json` e é ignorado pelo git, mantendo as credenciais fora do repositório:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=SEU_HOST;Port=5432;Database=postgres;Username=SEU_USUARIO;Password=SUA_SENHA;SSL Mode=Require;Trust Server Certificate=true"
  }
}
```

Ao rodar pelo código-fonte, também é possível usar o `MarketProject/appsettings.Development.json`
(ignorado pelo git), carregado quando `DOTNET_ENVIRONMENT=Development` — já definido no perfil de execução
em `Properties/launchSettings.json`.

No Supabase, os dados de conexão ficam em *Project Settings → Database → Connection string*
(use o **Session pooler**, porta 5432).

> ⚠️ Nunca publique a senha do banco no repositório ou em uma release. Para testes por terceiros, prefira um
> usuário do Postgres com permissões restritas.

### 3. Fotos dos pratos (opcional)

Por padrão, as fotos ficam no próprio computador (`%LOCALAPPDATA%\Rango\photos`). Para compartilhá-las
entre computadores via Supabase Storage:

1. Crie o bucket **`rango-photos`** no Supabase (*Storage*);
2. Informe a chave no `appsettings.Local.json`:

```json
{
  "Supabase": {
    "Url": "https://SEU_PROJETO.supabase.co",
    "ServiceKey": "SUA_SERVICE_ROLE_KEY",
    "PhotosBucket": "rango-photos"
  }
}
```

---

Desenvolvido pela equipe **ranGO!**.
