# Inventário de Automóveis

Aplicação web, pensada para celular, que mostra onde está cada veículo (pelo chassi) e por onde ele passou.

## Funcionalidades

- Pesquisa por chassi, com local atual e histórico
- Visualização das fotos anexadas a cada movimentação
- Movimentação entre locais (pátio, oficina, pintura etc.)
- Lista geral de movimentações, da mais recente à mais antiga, incluindo cancelamentos e cores por data
- Cancelamento de movimentação, sem apagar o registro
- Cadastro e inativação de locais
- Lista de veículos por local
- Autenticação por usuário e senha
- Registro de acessos autenticados às páginas

## Tecnologias

- ASP.NET Web Forms (.NET Framework 4.8)
- SQL Server e Dapper
- CSS próprio

## Como configurar

1. Abra `Inventario.sln` no Visual Studio em Windows e restaure os pacotes NuGet. Para executar localmente, use o IIS Express ou IIS com suporte a ASP.NET 4.8.
2. Em um banco preparado para a aplicação, execute `Scripts_SQL/criar_tabelas.sql` pelo SSMS. O script cria tabelas e uma view com o prefixo `INV_`; verifique se elas já existem antes de executá-lo.
3. Para desenvolvimento, configure a conexão `Inventario` em `Web.config`. Esse arquivo é versionado: não envie credenciais reais ao Git. A transformação `Web.Debug.config` não é aplicada automaticamente ao iniciar com F5.
4. O script cria uma conta inicial com senha fraca. Altere ou remova essa conta imediatamente e cadastre usuários com senhas fortes em `INV_Usuario`. As senhas são armazenadas em texto no banco; restrinja o acesso direto à tabela.

No GitHub Actions, a conexão de Release vem do secret `CONNECTION_STRING`; `Web.Release.config` não precisa conter credenciais. Para publicação manual, configure a conexão no `Web.config` publicado.

Os horários de movimentação e de acesso usam o fuso `E. South America Standard Time` (horário de Brasília).

## Publicação

### Automática (GitHub Actions)

Ao receber um push na branch `main`, o workflow `.github/workflows/publicar.yml` compila em Release, grava a versão e envia o site com WinSCP. Alterações apenas em arquivos `.md` ou em `Documentos/` não iniciam a publicação automaticamente. Também é possível executar em **Actions > Publicar > Run workflow**.

O envio transfere novamente os arquivos publicados e pode sobrescrever arquivos de mesmo nome no destino. Não remove arquivos que existam apenas no servidor e não usa o arquivo de estado da action FTP anterior. Confirme a pasta de destino e faça backup antes de publicar.

Cadastre em **Settings > Secrets and variables > Actions**:

| Nome | Tipo | Conteúdo |
| --- | --- | --- |
| `FTP_SERVIDOR` | Secret | Endereço do FTP da hospedagem |
| `FTP_USUARIO` | Secret | Usuário do FTP |
| `FTP_SENHA` | Secret | Senha do FTP |
| `FTP_DIRETORIO` | Secret | Pasta do site no servidor, terminando em `/` (ex.: `/STF/`) |
| `CONNECTION_STRING` | Secret | Conexão real com o banco, aplicada só no `Web.config` publicado |
| `FTP_PROTOCOLO` | Variable (opcional) | `ftps` explícito (padrão), `ftps-legacy` implícito ou `ftp` sem criptografia |

`CONNECTION_STRING` deve conter somente a string de conexão, sem a tag XML `<add>`. Prefira FTPS e use o nome do servidor correspondente a um certificado TLS confiável. O workflow usa a porta 21 e o modo passivo.

O artefato `site-N` contém a pasta publicada com a conexão `Inventario` substituída por um exemplo. Para usá-lo manualmente, configure a conexão no `Web.config` antes de enviar os arquivos; não sobrescreva a configuração de produção com o exemplo.

**Versão do build:** aparece discreta no fim das páginas, no formato `v1.0.N · data e hora · commit`. O número `N` é o da execução do workflow, e a data é no horário de Brasília. Sem `versao.txt`, como no desenvolvimento local, aparece `desenvolvimento` e a data de compilação.

### Manual

- Publique em modo **Release** para uma pasta e envie por FTP ou Web Deploy.
- O domínio precisa ter HTTPS, pois a aplicação redireciona para ele.
