# Inventário de Automóveis

Aplicação web, pensada para celular, que mostra onde está cada veículo (pelo chassi) e por onde ele passou.

## Funcionalidades

- Pesquisa por chassi, com local atual e histórico
- Consulta de todas as movimentações, da mais recente à primeira, com carregamento por rolagem ou botão
- Visualização das fotos anexadas a cada movimentação
- Movimentação entre locais (pátio, oficina, pintura etc.)
- Cancelamento de movimentação, sem apagar o registro
- Cadastro e inativação de locais
- Lista de veículos por local
- Login de usuário único
- Registro de acessos autenticados às páginas

## Tecnologias

- ASP.NET Web Forms (.NET Framework 4.8)
- SQL Server e Dapper
- CSS próprio

## Como configurar

1. Abra `Inventario.sln` no Visual Studio e restaure os pacotes NuGet.
2. Execute `Scripts_SQL/criar_tabelas.sql` no banco (SSMS). As tabelas e a view usam o prefixo `INV_`, pois o banco é compartilhado.
3. Informe a conexão em `Web.config` para desenvolvimento e em `Web.Release.config` para publicação em Release.
4. Cadastre a conta e seu nome de exibição na tabela `INV_Usuario`, usando uma senha forte. A senha fica armazenada em texto no banco; restrinja o acesso direto a essa tabela.

Os horários de movimentação e de acesso usam o fuso `E. South America Standard Time` (horário de Brasília).

## Publicação

- Publique em modo **Release** para uma pasta e envie por FTP ou Web Deploy.
- O domínio precisa ter HTTPS, pois a aplicação redireciona para ele.
