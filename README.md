# Inventário de Automóveis

Aplicação web, pensada para celular, que mostra onde está cada veículo (pelo chassi) e por onde ele passou.

## Funcionalidades

- Pesquisa por chassi, com local atual e histórico
- Visualização das fotos anexadas a cada movimentação
- Movimentação entre locais (pátio, oficina, pintura etc.)
- Lista geral de movimentações, da mais antiga à mais recente, incluindo cancelamentos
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

### Automática (GitHub Actions)

A cada push na branch `main`, o workflow `.github/workflows/publicar.yml` compila em Release, grava a versão e envia o site com WinSCP. Também pode ser executado em **Actions > Publicar > Run workflow**.

O envio transfere novamente os arquivos publicados e pode sobrescrever arquivos de mesmo nome no destino. Não remove arquivos que existam apenas no servidor e não usa o arquivo de estado da action FTP anterior. Confirme a pasta de destino e faça backup antes de publicar.

Cadastre em **Settings > Secrets and variables > Actions**:

| Nome | Tipo | Conteúdo |
| --- | --- | --- |
| `FTP_SERVIDOR` | Secret | Endereço do FTP da hospedagem |
| `FTP_USUARIO` | Secret | Usuário do FTP |
| `FTP_SENHA` | Secret | Senha do FTP |
| `FTP_DIRETORIO` | Secret | Pasta do site no servidor, terminando em `/` (ex.: `/STF/`) |
| `CONNECTION_STRING` | Secret | Conexão real com o banco, aplicada só no `Web.config` publicado |
| `FTP_PROTOCOLO` | Variable (opcional) | `ftps` (padrão), `ftp` ou `ftps-legacy` |

O artefato `site-N` de cada execução traz a pasta publicada, sem a conexão real, para publicação manual se preciso.

**Versão do build:** aparece discreta no fim das páginas, no formato `v1.0.N · data e hora · commit`. O número `N` é o da execução do workflow, e a data é no horário de Brasília. Fora do workflow, como no Visual Studio, aparece `desenvolvimento` e a data de compilação.

### Manual

- Publique em modo **Release** para uma pasta e envie por FTP ou Web Deploy.
- O domínio precisa ter HTTPS, pois a aplicação redireciona para ele.
