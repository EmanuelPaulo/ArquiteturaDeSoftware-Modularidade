Arquitetura Modular em Web C# (ASP.NET Core MVC)

Exemplo prático desenvolvido para a disciplina de Arquitetura de Software demonstrando a aplicação dos princípios de Modularidade aos cadastros acadêmicos de Instituição e Departamento.

🎯 Objetivo do Projeto

Ilustrar na prática como estruturar uma aplicação Web em C# / ASP.NET Core MVC dividida em módulos independentes e desacoplados, substituindo o acoplamento direto entre entidades por fronteiras bem definidas, contratos públicos e injeção de dependência.

🏛️ Princípios da Modularidade Aplicados

Alta Coesão: Cada módulo concentra exclusivamente as regras de negócio, modelos e repositórios do seu próprio domínio (Instituições e Departamentos).

Ocultação de Informações (Information Hiding): As classes de acesso a dados em memória (InMemoryInstituicaoRepository e InMemoryDepartamentoRepository) utilizam o modificador internal, impedindo que outros projetos manipulem as coleções diretamente.

Comunicação via Contratos (Low Coupling): Os módulos de domínio não possuem referência direta entre si. O módulo de Departamentos consulta os dados de Instituições exclusivamente através da interface IInstituicaoConsultaService definida no projeto compartilhado Modularidade.Contratos.

Inversão e Injeção de Dependência (DIP / DI): Cada módulo expõe seu próprio método de extensão (AddModuloInstituicoes() e AddModuloDepartamentos()) para registrar seus serviços no container nativo do ASP.NET Core dentro da raiz de composição (Program.cs).

📂 Estrutura da Solução

Modularidade.sln
│
├── Modularidade/                     # Aplicação Web ASP.NET Core MVC (Interface e Raiz de Composição)
│   ├── Controllers/                  # InstituicaoController e DepartamentoController (consumindo apenas interfaces)
│   ├── Views/                        # Telas Razor (CRUD completo de Instituições e Departamentos)
│   └── Program.cs                    # Registro dos módulos via Injeção de Dependência
│
├── Modularidade.Contratos/           # Contratos públicos compartilhados entre módulos
│   ├── IInstituicaoConsultaService.cs
│   └── InstituicaoResumoDto.cs
│
├── Modularidade.Instituicoes/        # Módulo de domínio: Instituições
│   ├── Models/Instituicao.cs
│   ├── Services/IInstituicaoService.cs
│   ├── Repositories/InMemoryInstituicaoRepository.cs  (internal)
│   └── InstituicoesModuleExtensions.cs
│
└── Modularidade.Departamentos/       # Módulo de domínio: Departamentos
    ├── Models/Departamento.cs
    ├── Services/IDepartamentoService.cs
    ├── Repositories/InMemoryDepartamentoRepository.cs (internal)
    └── DepartamentosModuleExtensions.cs


🔗 Diagrama de Dependências

        +-----------------------------------+
        |       Modularidade (Web MVC)      |
        +-----------------------------------+
           |              |              |
           v              v              v
  +--------------+  +-----------+  +---------------+
  | Instituicoes |  | Contratos |  | Departamentos |
  +--------------+  +-----------+  +---------------+
           |              ^              |
           +--------------+--------------+
           (Implementa)      (Consome)


🚀 Como Executar o Projeto

Pré-requisitos

.NET SDK 8.0 ou superior (ou Visual Studio 2022 / Community)

Executando pelo Visual Studio

Clone este repositório:

git clone https://github.com/EmanuelPaulo/ArquiteturaDeSoftware-Modularidade.git


Abra o arquivo da solução Modularidade.sln no Visual Studio.

Defina o projeto Modularidade como projeto de inicialização.

Pressione F5 (ou clique no botão https) para compilar e abrir a aplicação no navegador.

Executando pelo Terminal (.NET CLI)

git clone https://github.com/EmanuelPaulo/ArquiteturaDeSoftware-Modularidade.git
cd ArquiteturaDeSoftware-Modularidade/Modularidade
dotnet run


🛠️ Funcionalidades Implementadas

Módulo de Instituições: Listagem, cadastro, edição, visualização de detalhes e exclusão de instituições.

Módulo de Departamentos: Listagem, cadastro, edição, visualização de detalhes e exclusão de departamentos vinculados a uma instituição selecionada dinamicamente via contrato.

👥 Equipe

Tema: Modularidade em Arquitetura de Software

Integrante(s): Paulo Emanuel; Victor Avelar; Daniel Scatolino
