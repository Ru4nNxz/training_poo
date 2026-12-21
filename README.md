# Employee Management System

Sistema de gerenciamento de trabalhadores e contratos desenvolvido em **C#** com **.NET**.

## Sobre o projeto

Projeto desenvolvido para praticar conceitos de Programação Orientada a Objetos (POO), modelagem de classes e relacionamento entre objetos.

O sistema permite cadastrar trabalhadores, associá-los a departamentos e gerenciar contratos por hora.

## Funcionalidades

- Cadastro de trabalhadores.
- Definição do nível profissional.
- Associação de trabalhadores a departamentos.
- Registro de contratos por hora.
- Adição e remoção de contratos.
- Geração de identificadores para contratos.
- Cálculo da renda mensal do trabalhador.
- Exibição de informações por meio de `ToString()` sobrescrito.

## Tecnologias

- C#
- .NET
- Programação Orientada a Objetos

## Estrutura do projeto

```text
Empresa/
├── Models/
│   ├── Trabalhador.cs
│   ├── Departament.cs
│   ├── HorasContrato.cs
│   └── Levels.cs
├── Program.cs
└── Empresa.csproj
```

## Conceitos praticados

- Classes e objetos.
- Construtores.
- Encapsulamento.
- Propriedades (`get` e `set`).
- Enumerações (`enum`).
- Listas (`List<T>`).
- Relacionamento entre classes.
- Métodos e sobrescrita (`override`).
- Manipulação de datas com `DateTime`.
- Entrada de dados pelo console.

## Como executar

1. Clone o repositório:

```bash
git clone URL_DO_REPOSITORIO
```

2. Entre na pasta do projeto:

```bash
cd Empresa
```

3. Execute:

```bash
dotnet run
```

## Objetivo

Consolidar conhecimentos de C# e POO por meio da construção de uma aplicação de console, aplicando conceitos utilizados no desenvolvimento de sistemas reais.

---

**Status:** Em desenvolvimento 🚧