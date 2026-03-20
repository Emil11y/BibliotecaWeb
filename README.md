# Biblioteca Mundo dos Livros

Este projeto foi desenvolvido como parte do meu Trabalho Prático 1 na disciplina de Programação Web II, utilizando a arquitetura **ASP.NET Core MVC**. O objetivo principal foi criar uma plataforma de gerenciamento de acervo literário e biografias de autores, integrando uma interface moderna a um banco de dados **MySQL** real.

---

##  Estrutura e o Design
O site foi estruturado seguindo o padrão MVC, onde organizei os **Models** para representar as entidades de Livros e Autores, os **Controllers** para gerenciar toda a lógica de navegação e as **Views Razor** para criar uma interface dinâmica e responsiva com **Bootstrap 5**. Antes de partir para o código, realizei todo o planejamento visual no **Figma**, focando em uma experiência de usuário limpa, com elementos arredondados e sombras suaves para dar um ar profissional ao sistema.

---

## Passo a Passo: Como Executar o Projeto

Para rodar este projeto na sua máquina, você vai precisar do **SDK do .NET 8.0** e do **MySQL Server** instalados. Siga estas etapas:

1. **Clone o repositório:** No seu terminal, utilize o comando `git clone https://github.com/Emil11y/BibliotecaWeb.git` e entre na pasta do projeto.
2. **Configure o Banco de Dados:** Localize o script SQL na pasta `/Data` e execute-o no seu MySQL Workbench para criar as tabelas necessárias. Depois, abra o arquivo `appsettings.json` e ajuste a `DefaultConnection` com o seu usuário e a sua senha do banco de dados local.
3. **Restaure e Execute:** No terminal da pasta raiz, digite `dotnet restore` para baixar as dependências e, em seguida, `dotnet run` para iniciar o servidor. A aplicação estará disponível no endereço: **`http://localhost:5050`**.

---

## Protótipo no Figma
O design que serviu de base para toda a implementação visual pode ser conferido através do link abaixo:
🔗 **[Clique aqui para acessar o Protótipo no Figma](https://www.figma.com/design/0jlDjXBPE42wLBNUhvoiAD/Sem-t%C3%ADtulo?node-id=0-1&t=qLuZih9RijtrvaCS-1)]**

---
**Desenvolvido por:** Emily Alzira Farias Da Silva Marques - IFMT 2026.
