# CrankoShot — Captura de Tela & Inteligência Visual para Windows

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4.svg?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/8.0)
[![Plataforma](https://img.shields.io/badge/Plataforma-Windows%2010%20%7C%2011%20(x64)-0078D6.svg?logo=windows&logoColor=white)](https://www.microsoft.com/windows)
[![WPF](https://img.shields.io/badge/UI-WPF%20Glassmorphism-8B5CF6.svg)](https://learn.microsoft.com/dotnet/desktop/wpf/)
[![Release](https://img.shields.io/github/v/release/CrankosEnterprise/cranko-shot?label=Vers%C3%A3o&color=22D3EE)](https://github.com/CrankosEnterprise/cranko-shot/releases/latest)
[![CrankosEnterprise](https://img.shields.io/badge/CrankosEnterprise-CrankoShot-0F172A.svg)](https://github.com/CrankosEnterprise/cranko-shot)

O **CrankoShot** é um aplicativo desktop para Windows desenvolvido pela **CrankosEnterprise** focado em captura ágil de tela, edição visual imediata e análise multimodal através de Inteligência Artificial. Com interface em estilo *Glassmorphism*, o aplicativo reúne suporte completo a múltiplos monitores, mira personalizável com inversão localizada de pixels em tempo real, ferramentas vetoriais de anotação e censura, OCR nativo 100% offline e integração independente com **Google Gemini** e **OpenRouter**.

---

## 📥 Download

Baixe o instalador oficial do **CrankoShot** para Windows:

[![Baixar CrankoShot](https://img.shields.io/badge/⬇%EF%B8%8F%20Baixar-CrankoShot%20para%20Windows-8B5CF6?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/CrankosEnterprise/cranko-shot/releases/latest/download/CrankoShot-Setup.exe)

> **Instalador Oficial:** [`CrankoShot-Setup.exe`](https://github.com/CrankosEnterprise/cranko-shot/releases/latest/download/CrankoShot-Setup.exe)  
> Pacote completo autônomo (*self-contained* x64) com todas as dependências do .NET 8 embutidas, pronto para instalar e executar.
>
> 📦 **Versões Disponíveis:** [Última Versão Estável](https://github.com/CrankosEnterprise/cranko-shot/releases/latest) · [Release Inicial v1.0.0](https://github.com/CrankosEnterprise/cranko-shot/releases/tag/v1.0.0) · [Todas as Releases](https://github.com/CrankosEnterprise/cranko-shot/releases)

---

## 🎯 Principais Funcionalidades

### 1. Captura de Tela Instantânea e Múltiplos Monitores
- **Atalho Global:** Acionamento rápido pela tecla `Print Screen` (com opção de substituir a Ferramenta de Captura do Windows) ou atalho customizado via Win32 `RegisterHotKey`.
- **Seleção Retangular e Ajuste Fino:** Escurecimento da tela com seleção precisa, redimensionamento por alças, movimentação do quadro e ajuste fino de **1 pixel** com as setas do teclado.
- **Suporte PerMonitorV2:** Compatível com múltiplos monitores de resoluções, escalas de DPI e orientações diferentes (incluindo coordenadas negativas).
- **Nomenclatura e Numeração Automática:** Padrões personalizáveis de nome de arquivo com contador sequencial automático que identifica o próximo número disponível na pasta de destino sem sobrescrever arquivos existentes.
- **Som de Captura Personalizável:** Som do sistema, sons embutidos ou importação de arquivos `.wav` / `.mp3` com controle próprio de volume.

### 2. Personalização Avançada da Mira
- **5 Formatos com Geometria Própria:** *Mira Simples*, *Mira Aberta*, *Mira Fechada*, *Ponto Central* e *Linhas + Ponto*.
- **Escalas Rápidas e Personalizado:** Presets completos (*Pequena*, *Normal*, *Grande*) que ajustam simultaneamente espessura, comprimento, abertura central e tamanho do ponto, mudando automaticamente para *Personalizado* ao editar qualquer parâmetro manualmente.
- **Inversão Localizada de Cores em Tempo Real:** Inverte somente os pixels diretamente cobertos pelos traços da mira para manter alto contraste sobre fundos claros e escuros.
- **Prévia Dinâmica:** Visualizador nas configurações espelhando exatamente a geometria renderizada durante a captura.

### 3. Barra Flutuante e Ferramentas de Anotação
- **Ferramentas Vetoriais:** Seta direcional, linha reta, retângulo (com preenchimento opcional), círculo/elipse, caneta livre, marca-texto com transparência e marcadores de etapas sequenciais numeradas.
- **Censura e Proteção de Privacidade:** Ocultação de dados sensíveis por desfoque (*blur*) ou pixelização (*mosaico*) com intensidade ajustável.
- **Texto, Temas e Histórico de Ações:** Caixas de texto, 8 temas de destaque, desfazer/refazer (`Ctrl+Z` / `Ctrl+Y`) e ações imediatas: copiar (`Ctrl+C`), salvar (`Ctrl+S`), fixar na tela (`Ctrl+Shift+P`), abrir no editor (`Ctrl+E`), OCR (`Ctrl+Shift+O`) ou IA (`Ctrl+I`).

### 4. Editor Completo de Imagens
- Janela independente para edição detalhada de capturas anteriores ou imagens abertas do computador.
- Controles de zoom, navegação panorâmica (*pan*), recorte, rotação e confirmação preventiva antes de descartar alterações não salvas.

### 5. OCR Local (100% Offline e Privado)
- Reconhecimento óptico de caracteres através da API nativa `Windows.Media.Ocr`, sem envio de imagens para a internet e sem necessidade de chaves de API.
- Suporte a pacotes de idiomas instalados no Windows (incluindo `pt-BR`).

### 6. Inteligência Artificial Multimodal (Google Gemini e OpenRouter)
- **Google Gemini:** Análise visual, extração estruturada de texto/código/tabelas, tradução, diagnóstico de erros na tela, chat multi-turno e **Pesquisa na Web** (*Google Search Grounding*).
- **OpenRouter:** Catálogo verificado priorizando modelos gratuitos (`:free`) com Visão e Texto, fallback automático para OCR local em modelos somente texto e atualização online do catálogo.
- **Alternância Independente:** Chaves e preferências de cada provedor são mantidas separadamente.

### 7. Histórico Local em SQLite
- Indexação automática de capturas em `%AppData%\ShotMind\history.db` com miniaturas, busca rápida por texto de OCR ou nome de arquivo e reabertura direta no editor.

### 8. Execução Discreta na Bandeja do Sistema (System Tray)
- Controle de instância única (*Single Instance Mutex*), inicialização automática com o Windows via Registro (`HKCU\...\Run`, sem duplicatas) e menu rápido na bandeja do sistema.

---

## 🏗️ Arquitetura do Projeto

O projeto é organizado em camadas separando regras de negócio, serviços nativos do Windows, interface gráfica WPF e testes automatizados.

### Mapa rápido

| Onde mexer | Pasta | Linguagem |
|---|---|---|
| Ciclo de vida, instância única e bandeja | `ShotMind/` (`App.xaml.cs`, `UI/TrayIconManager.cs`) | C# (.NET 8 / WPF) |
| Modelos, enums e configurações | `ShotMind/Core/` (`Enums.cs`, `Models/`) | C# |
| Serviços (captura, mira, IA, OCR, SQLite, som, registro) | `ShotMind/Core/Services/` | C# |
| Janelas e temas Glassmorphism | `ShotMind/UI/` (`Views/`, `Theme/`) | XAML / C# |
| Testes automatizados (78 testes) | `ShotMind.Tests/` | C# (MSTest) |
| Empacotamento do instalador Windows | `installer.iss` | Inno Setup |

**Pastas geradas (fora do git, podem ser apagadas):** `ShotMind/bin/`, `ShotMind/obj/`, `ShotMind.Tests/bin/`, `ShotMind.Tests/obj/`, `publish/` (`dotnet publish`) e `installer_output/` (compilação do Inno Setup).

### Árvore completa

```text
cranko-shot/
├── ShotMind/                       # Projeto principal da aplicação WPF (.NET 8)
│   ├── Core/                       # Regras de negócio, serviços e modelos
│   │   ├── Enums.cs                # Tipos de ferramentas, mira, temas e provedores de IA
│   │   ├── Models/
│   │   │   ├── AiChatMessage.cs    # Mensagens de conversação multi-turno com IA
│   │   │   ├── AiResult.cs         # Modelo de resposta de IA e fontes web
│   │   │   ├── AnnotationItem.cs   # Elementos vetoriais de anotação
│   │   │   ├── AppSettings.cs      # Configurações do usuário e estado
│   │   │   ├── CustomCaptureSound.cs # Metadados de sons de captura importados
│   │   │   └── HistoryItem.cs      # Registro do banco de dados SQLite
│   │   └── Services/
│   │       ├── CrosshairService.cs      # Geometria de miras, presets e inversão de pixels
│   │       ├── ExportService.cs         # Renderização gráfica, numeração sequencial e Clipboard
│   │       ├── GeminiService.cs         # Cliente REST do Google Gemini (header x-goog-api-key)
│   │       ├── HistoryService.cs        # Persistência SQLite local
│   │       ├── HotkeyService.cs         # Gerenciamento de atalhos globais Win32
│   │       ├── Logger.cs                # Auditoria local com sanitização automática de segredos
│   │       ├── OcrService.cs            # Reconhecimento óptico local (Windows.Media.Ocr)
│   │       ├── OpenRouterService.cs     # Cliente REST oficial do OpenRouter
│   │       ├── ScreenCaptureService.cs  # Captura multi-monitor com DPI Awareness
│   │       ├── SettingsService.cs       # Criptografia DPAPI e persistência JSON com backup
│   │       ├── ShortcutManager.cs       # Gerenciamento de atalhos contextuais
│   │       ├── SoundService.cs          # Reprodução e importação de sons de captura
│   │       ├── StartupService.cs        # Registro único de autoinicialização no Windows (HKCU Run)
│   │       ├── ThemeService.cs          # Gerenciamento dinâmico de temas
│   │       └── WindowsSnippingService.cs # Integração para liberar a tecla Print Screen
│   ├── UI/                         # Camada de apresentação gráfica (WPF / XAML)
│   │   ├── Theme/
│   │   │   └── Styles.xaml         # Estilos Glassmorphism, botões, cores e controles
│   │   ├── Views/
│   │   │   ├── AiResultWindow.*    # Janela flutuante de chat e análise de IA
│   │   │   ├── CaptureOverlayWindow.* # Overlay de seleção rápida e anotações
│   │   │   ├── FullEditorWindow.*  # Janela do editor completo de imagem
│   │   │   ├── HistoryWindow.*     # Navegador de histórico de capturas
│   │   │   ├── PinnedCaptureWindow.* # Janela de captura fixada na tela
│   │   │   └── SettingsWindow.*    # Configurações organizadas por categoria
│   │   └── TrayIconManager.cs      # Integração com a bandeja do sistema
│   ├── App.xaml / App.xaml.cs      # Ciclo de vida da aplicação (Single Instance Mutex)
│   ├── app.manifest                # Manifesto de DPI Awareness PerMonitorV2
│   ├── app.ico                     # Ícone oficial da aplicação
│   └── ShotMind.csproj             # Configuração do projeto (.NET 8, WPF, WinForms, WinRT)
├── ShotMind.Tests/                 # Projeto de testes automatizados MSTest (78 testes)
│   ├── UnitTest1.cs                # Testes de DPAPI, captura, mira, numeração, IA e startup
│   ├── HotkeyAndThemeTests.cs      # Testes de atalhos e temas
│   └── ShotMind.Tests.csproj       # Configuração do projeto de testes
├── ShotMind.sln                    # Solução .NET / Visual Studio
├── installer.iss                   # Script Inno Setup para gerar CrankoShot-Setup.exe
├── app.ico                         # Ícone utilizado pelo instalador
├── .gitignore                      # Regras de exclusão (.NET, bin/obj, publish, logs, db)
├── .env.example                    # Modelo de referência de variáveis de ambiente
├── CONTRIBUTING.md                 # Guia de contribuição
├── SECURITY.md                     # Política de segurança e reporte de vulnerabilidades
├── LICENSE                         # Termos de licenciamento do software
└── README.md                       # Documentação do projeto
```

---

## 🛠️ Tecnologias Utilizadas

- **Linguagem e Runtime:** C# 12 sobre [.NET 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) (`net8.0-windows10.0.19041.0`)
- **Interface Gráfica:** Windows Presentation Foundation (**WPF**) com tema escuro *Glassmorphism*
- **APIs Nativas do Windows:**
  - `Windows.Media.Ocr` para reconhecimento óptico de caracteres 100% local
  - `user32.dll` (`RegisterHotKey`, `SendMessageTimeout`) e GDI+ para captura multi-monitor com `PerMonitorV2`
  - `System.Security.Cryptography.ProtectedData` (**Windows DPAPI**) para proteção de chaves de API
- **Banco de Dados Local:** `Microsoft.Data.Sqlite` `10.0.12` (SQLite embutido)
- **Empacotamento e Distribuição:** [Inno Setup 6](https://jrsoftware.org/isinfo.php) (instalador autônomo *self-contained* x64)

---

## 💻 Requisitos do Sistema

- **Sistema Operacional:** Windows 10 (versão 2004 / Build 19041 ou superior) ou Windows 11 (arquitetura **x64**).
- **Para Desenvolvimento e Compilação:** [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) instalado.
- **Para Gerar o Instalador (opcional):** Inno Setup 6.

---

## 🚀 Como Executar em Desenvolvimento

### 1. Clonar o Repositório
```powershell
git clone https://github.com/CrankosEnterprise/cranko-shot.git
cd cranko-shot
```

### 2. Compilar a Solução
```powershell
dotnet build ShotMind.sln
```

### 3. Executar os Testes Automatizados
```powershell
dotnet test ShotMind.sln
```
*(Suíte com 78 testes automatizados cobrindo criptografia DPAPI, captura, mira, numeração sequencial, inicialização automática, atalhos, temas e integrações de IA.)*

### 4. Iniciar o CrankoShot
```powershell
dotnet run --project ShotMind/ShotMind.csproj
```

---

## 📦 Como Gerar o Instalador (.exe)

O instalador é gerado utilizando o script [`installer.iss`](installer.iss) com o **Inno Setup**:

### 1. Publicar a versão Release (Self-Contained x64)
```powershell
dotnet publish ShotMind/ShotMind.csproj -c Release -r win-x64 --self-contained true -o ./publish
```

### 2. Compilar o Instalador Executável
```powershell
& "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" installer.iss
```

### Artefato Gerado
- **Instalador Windows (x64):** `installer_output/CrankoShot-Setup.exe`
  - Instalação padronizada em `C:\Program Files\CrankoShot` com atalho no Menu Iniciar e inicialização automática via Registro (`HKCU\...\Run`).
  - Remove atalhos duplicados legados da pasta Startup automaticamente e preserva a pasta de imagens na desinstalação.

---

## 🔑 Configuração dos Provedores de IA

O uso de IA é opcional. Para habilitar os recursos analíticos:

1. Clique com o botão direito no ícone do CrankoShot na bandeja do sistema e abra **Configurações**.
2. Acesse a aba **Inteligência Artificial**.
3. Escolha o provedor principal (**Google Gemini** ou **OpenRouter**), informe sua chave de API e selecione o modelo desejado.
4. Use **Testar Conexão** para validar e clique em **Salvar Configurações**.

---

## 🔒 Segurança e Privacidade

O CrankoShot foi projetado com foco em privacidade local e proteção de credenciais:

- **Proteção de Credenciais (DPAPI):** Chaves de API do Gemini e OpenRouter são criptografadas com `ProtectedData` (`DataProtectionScope.CurrentUser`) em `SettingsService.cs` e nunca são gravadas em texto puro.
- **Sanitização de Logs e Erros:** `Logger.cs` aplica filtros regex que mascaram chaves (`AIza...`, `sk-or-...`), tokens `Bearer` e chaves carregadas com `[CHAVE_PROTEGIDA]`.
- **Autenticação por Cabeçalho HTTP:** As requisições ao Google Gemini enviam a chave exclusivamente no header `x-goog-api-key`, sem expô-la na URL.
- **Validação de Links Externos:** Links retornados por fontes de IA só são abertos no navegador após validação estrita do esquema (`http://` ou `https://`).
- **Banco e Logs Locais:** `history.db`, `settings.json` e logs ficam em `%AppData%\ShotMind` e nunca são versionados no Git.

Consulte [`SECURITY.md`](SECURITY.md) para detalhes sobre reporte responsável de vulnerabilidades e [`CONTRIBUTING.md`](CONTRIBUTING.md) para o guia de contribuição.

---

## 📄 Licença

Copyright © 2026 **CrankosEnterprise**. **Todos os direitos reservados.**

O código-fonte deste repositório é disponibilizado publicamente para visualização, estudo e uso pessoal. Qualquer redistribuição, uso comercial ou publicação de versões derivadas requer autorização prévia por escrito. Consulte o arquivo [`LICENSE`](LICENSE) para os termos completos.

---

Desenvolvido por **CrankosEnterprise**.
