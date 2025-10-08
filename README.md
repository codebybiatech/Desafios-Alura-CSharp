# Projetos de C# – Screen Sound e Gestão de Bandas

## Desafio 1 – Screen Sound 🎵

No **Desafio 1**, aprendi a criar um programa de **gerenciamento de músicas** utilizando C#:

- **Estruturas de repetição** (`for`, `while`) para percorrer listas e exibir informações.  
- **Listas genéricas (`List<T>`)** para armazenar músicas e artistas.  
- **Funções** para organizar o código, como exibir menus, logos e mensagens de boas-vindas.  
- **Entrada do usuário** com `Console.ReadLine()` e conversão de tipos.  
- **Formatação de strings** usando interpolação (`$"{variavel}"`) para criar mensagens detalhadas.  

O programa permite cadastrar músicas e artistas, exibindo detalhes de cada música de forma clara e interativa.

---

## Desafio 2 – Gestão de Bandas e Álbuns 🎸

No **Desafio 2**, avancei para **programação orientada a objetos (POO)**:

- **Classes e objetos:** criei classes `Banda` e `Album` com propriedades e métodos.  
- **Construtores** para inicializar objetos com dados obrigatórios (`Nome` da banda, por exemplo).  
- **Encapsulamento:** propriedades públicas (`Nome`) e listas privadas (`albuns`) para proteger dados internos.  
- **Composição:** cada `Banda` contém uma lista de `Album`, mostrando agregação de objetos.  
- **Métodos de acesso e resumo:** criar funções ou propriedades que retornam informações detalhadas ou resumidas da banda/álbum.

Esse desafio ajudou a estruturar **relacionamentos entre objetos**, organizar código em classes e praticar **boas práticas de POO** em C#.

---
## Desafio 3 – Screen Sound 2.0 🎧

Nesta versão, o **Screen Sound** evoluiu para um sistema mais **modular e orientado a objetos**, com foco em **organização, reuso e polimorfismo**.

* **Dicionário para o menu:** substitui o `switch`, tornando o código mais limpo e escalável. Cada número da opção está ligado a um objeto `Menu`.
* **Classes separadas por função:** cada operação (registrar banda, avaliar álbum, etc.) tem sua própria classe na pasta `Menus`.
* **Herança:** todas as classes de menu herdam da classe base `Menu`, que fornece métodos comuns como `ExibirTituloDaOpcao()` e estrutura padrão de execução.
* **Interface:** garante padronização de comportamento entre as classes de menu.
* **Encapsulamento e reutilização:** `Banda`, `Album` e `Avaliacao` foram modeladas como classes com propriedades e métodos bem definidos (`AdicionarNota()`, `Parse()` etc.).
* **Uso de coleções genéricas:** `Dictionary<string, Banda>` para registrar bandas e `Dictionary<int, Menu>` para mapear as opções de menu.

O código principal apenas exibe o menu, lê a opção e executa o método `Executar()` do objeto correspondente, tornando o fluxo simples e extensível — basta adicionar novos menus ao dicionário.

---

# Desafio 4 – Integração com API e LINQ 🎯

No **Desafio 4**, aprendi a **integrar C# com APIs externas** e manipular dados de forma eficiente e prática.

- **Requisições HTTP** para consumir dados JSON de APIs externas.  
- **Desserialização** para transformar JSON em objetos C#.  
- **LINQ** para filtrar, selecionar e organizar dados.  
- **Geração de arquivos** `.json` e `.txt` com dados processados.  
- **Mapeamento de dados da API** para propriedades dos objetos.

---

## Aprendizados Gerais

* Diferença entre **código procedural** (Desafio 1) e **orientado a objetos** (Desafio 2), entendendo **herança, polimorfismo e encapsulamento**.
* Controle e manipulação de dados com **listas**, **dicionários**, **propriedades automáticas** e **métodos reutilizáveis**.
* Aplicação de **boas práticas de arquitetura**, separando responsabilidades em **classes, namespaces e pastas**.
* Implementação de **interfaces** para padronizar comportamentos e facilitar a **extensão do código**.
* Uso de **interpolação de strings**, **validação de entrada do usuário** e **tratamento de erros**.
* Compreensão do ciclo de execução: **entrada → escolha → ação → retorno ao menu**.
* Melhoria da **legibilidade**, **escalabilidade** e **organização** do projeto, preparando a base para sistemas mais complexos.
## 🚀 Resultado

---

## Convenções de Commits (futuro)

- **`feat:`** – nova funcionalidade.  
- **`fix:`** – correção de bug.  
- **`chore:`** – tarefas de manutenção que não alteram comportamento.  
- **`docs:`** – mudanças na documentação.  
- **`refactor:`** – reorganização do código sem alterar funcionalidades. 
