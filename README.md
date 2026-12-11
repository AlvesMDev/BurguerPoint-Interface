
# 🍔 BurguerPoint

Sistema de autoatendimento para lanchonetes, desenvolvido como projeto acadêmico durante o curso técnico de Desenvolvimento de Sistemas.

O **BurguerPoint** tem como objetivo facilitar o processo de pedidos, permitindo que os clientes visualizem o cardápio, selecionem produtos, gerenciem o carrinho e acompanhem o valor total da compra por meio de uma interface intuitiva.

---

## 📸 Demonstração do sistema

## Demonstração do sistema

### Tela inicial
![Tela de início](imagens/Tela%20de%20Inicio.png)

### Sistema funcionando
![Sistema funcionando](imagens/Site%20Funcionando.png)
---

## 🚀 Funcionalidades

- [x] Exibição automática dos produtos cadastrados no banco de dados.
- [x] Listagem e filtragem de produtos por categoria.
- [x] Exibição de nome, descrição, preço e imagem dos produtos.
- [x] Adição de produtos ao carrinho.
- [x] Controle de quantidade dos produtos.
- [x] Remoção de produtos do carrinho.
- [x] Cálculo automático de subtotal e valor total.
- [x] Registro de vendas no banco de dados.
- [x] Armazenamento dos produtos e quantidades de cada venda.

---

## 🛠️ Tecnologias utilizadas

- **C#** — linguagem de programação.
- **.NET Windows Forms** — desenvolvimento da interface gráfica.
- **MySQL** — gerenciamento do banco de dados.
- **MySqlConnector** — conexão com o banco de dados.
- **Visual Studio** — ambiente de desenvolvimento.
- **Git e GitHub** — controle de versão.

---

## 🗂️ Estrutura do projeto

- **BackBurguerPoint:** modelos, repositórios e classes responsáveis pela comunicação com o banco de dados.
- **frmBurguerPoint:** interface gráfica e componentes do sistema.

---

## 🗄️ Banco de dados

O sistema utiliza MySQL para armazenar e gerenciar as informações.

### Principais tabelas

| Tabela | Descrição |
|---|---|
| `categoria` | Armazena as categorias dos produtos. |
| `produtos` | Armazena os produtos disponíveis no cardápio. |
| `venda` | Registra as vendas realizadas. |
| `itens_venda` | Armazena os produtos e quantidades de cada venda. |

### Configuração da conexão

O projeto utiliza **.NET User Secrets** para armazenar as informações de conexão com o banco de dados, evitando expor senhas diretamente no código-fonte.

Para executar o projeto em outro computador:

1. Instale e inicie o MySQL.
2. Crie o banco de dados `burger_point_db`.
3. Execute o script SQL de criação das tabelas.
4. Configure a conexão utilizando User Secrets.
5. Restaure os pacotes NuGet.
6. Abra a solução no Visual Studio e execute o projeto.

**Observação:** as credenciais de acesso ao banco de dados não são disponibilizadas no repositório.

---

## ⚙️ Como executar o projeto

Clone o repositório:

```bash
git clone https://github.com/AlvesMDev/BurguerPoint-Interface.git
```

Depois, abra a solução no Visual Studio, configure o banco de dados e execute a aplicação.

---

## 🎓 Sobre o desenvolvimento

Projeto desenvolvido como parte da formação técnica em Desenvolvimento de Sistemas, com foco em:

- Programação Orientada a Objetos (POO).
- Desenvolvimento de aplicações desktop.
- Integração com banco de dados relacionais.
- Operações CRUD.
- Organização em Models e Repositories.
- Controle de versão com Git.

---

**🍔 BurguerPoint — Mais praticidade no processo de pedidos.**
