#  Calculadora em C#

Uma aplicação de calculadora console desenvolvida em C# com interface amigável e histórico de operações.

##  Características

 **Operações Básicas**
- Adição (+)
- Subtração (-)
- Multiplicação (×)
- Divisão (÷)

 **Funcionalidades Extras**
- Histórico de operações com timestamp
- Validação de entrada robusta
- Tratamento de erros (divisão por zero)
- Interface visual com caracteres Unicode
- Menu intuitivo

##  Requisitos

- .NET 8.0 ou superior
- PowerShell/CMD ou Terminal

##  Instalação e Uso

### 1. Clonar o repositório
```bash
git clone https://github.com/seu-usuario/Calculadora-CSharp.git
cd Calculadora-CSharp
```

### 2. Executar o programa
```bash
dotnet run
```

### 3. Compilar executável
```bash
dotnet build
dotnet publish -c Release
```

##  Estrutura do Projeto Completa

```
Calculadora-CSharp/
├── .git/                          # Controle de versão
├── src/
│   └── Program.cs                 # Código principal (160 linhas)
├── bin/                           # Executáveis compilados
│   └── Debug/
│       └── net8.0/
│           └── CalculatorApp.exe  # Programa executável
├── obj/                           # Arquivos de compilação
├── .gitignore                     # Arquivos ignorados no Git
├── README.md                      # Este arquivo
├── COMPILACAO.md                  # Instruções técnicas
├── DOCUMENTACAO.md                # Análise técnica
├── ENTREGA.md                     # Como enviar para GitHub
├── INDICE.md                      # Índice do projeto
├── RESUMO.md                      # Resumo executivo
└── CalculatorApp.csproj           # Configuração do projeto .NET 8.0
```

##  Como Usar

1. Selecione a operação desejada (1-6)
2. Digite os números quando solicitado
3. Veja o resultado na tela
4. Histórico é salvo automaticamente
5. Digite 5 para ver o histórico de operações
6. Digite 6 para sair

##  Arquitetura

### Classe `Calculator`
Responsável pela lógica das operações matemáticas:
- `Add(double, double)` - Adição
- `Subtract(double, double)` - Subtração
- `Multiply(double, double)` - Multiplicação
- `Divide(double, double)` - Divisão com validação
- `AddToHistory(string)` - Registra operação
- `ShowHistory()` - Exibe histórico

### Classe `Program`
Gerencia a interface com o usuário:
- `Main()` - Loop principal
- `ShowMenu()` - Exibe menu
- `ExecuteOperation()` - Executa operação sem erro
- `ExecuteOperationWithError()` - Executa com tratamento de exceção
- `GetNumber()` - Valida entrada do usuário

##  Melhorias Implementadas

-  Separação de responsabilidades (Classe Calculator isolada)
-  Tratamento robusto de erros com Try-Catch
-  Histórico completo de operações com timestamp
-  Interface visual melhorada com Unicode box-drawing
-  Validação de entrada com loop até entrada válida
-  Código limpo e bem comentado

## Exemplo de Uso

```
╔═══════════════════════════════════════════╗
║     CALCULADORA C# - Menu Principal       ║
╚═══════════════════════════════════════════╝

┌─────────────────────────────────────────┐
│ Escolha uma operação:                   │
│ 1 - Adição       (+)                    │
│ 2 - Subtração    (-)                    │
│ 3 - Multiplicação (×)                   │
│ 4 - Divisão      (÷)                    │
│ 5 - Ver Histórico                       │
│ 6 - Sair                                │
└─────────────────────────────────────────┘

Opção: 1

=== Adição ===

Primeiro número: 10
Segundo número: 5

Resultado: 15
```

##  Testes Recomendados

1. **Operações básicas** - Testar as 4 operações
2. **Divisão por zero** - Verificar mensagem de erro
3. **Entrada inválida** - Testar com letras e caracteres especiais
4. **Histórico** - Fazer várias operações e visualizar histórico

## Grupo

Lucca Saraiva Borges | RM554608