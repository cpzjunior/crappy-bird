| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 3. Receitas

A maioria das mudanças mexe em poucos arquivos conhecidos. Cada receita os lista em ordem;
rode `dotnet test` ao final de cada uma.

## Adicionar uma tela

1. Crie uma classe em `Scenes/` que herda de `Scene`.
2. Monte um `Menu` no construtor; receba a tela para onde voltar.
3. No `Update`, chame `_menu.Update(Input, Services.Audio)`; no `Draw`, desenhe o
   `Services.Backdrop` e depois `_menu.Draw(renderer)`.
4. Abra com `Services.Scenes.Switch(new MinhaTela(Services, this))`.

```csharp
_menu = new Menu { Top = 300f, OnBack = () => Services.Scenes.Switch(back) }
    .Add(new ButtonItem(() => Text.Get("my.button"), DoSomething));
```

## Adicionar um texto traduzido

1. Adicione a chave em **todos** os arquivos de `src/CrappyBird/Content/Lang/` (en, pt-BR,
   es, it, de).
2. Use `Text.Get("my.key")`, ou `Text.Format("my.key", valor)` para textos com `{0}`.
3. Rode `dotnet test`: ele falha com chaves faltando, com chaves montadas a partir de enums
   (cenário, etapa, regra, patente, rodada, persona, item da loja, causa da batida...), com
   marcadores diferentes entre idiomas e com caracteres fora do Latin-1.

Mantenha os textos de menu curtos: as linhas têm largura fixa. Textos longos são desenhados
com `Renderer.DrawWrapped`, que quebra as linhas entre as palavras.

## Adicionar um idioma

Copie o `en.json`, traduza e registre o idioma em `Localization/LanguageCatalog.cs`.
Alfabetos além do Latin-1 (cirílico, japonês...) também precisam de novas entradas
`CharacterRegion` nos arquivos `.spritefont` e de uma fonte que os cubra.

## Adicionar uma opção

1. Adicione uma propriedade em `Settings/GameSettings.cs` e limite o valor no `Sanitize`.
2. Adicione um método em `Scenes/GameServices.cs` que muda, aplica e salva.
3. Adicione uma linha em `Scenes/OptionsScene.cs` e traduza o rótulo.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-221611.png" alt="Opções"><br><sub>Opções</sub></td>
</tr>
</table>

## Adicionar uma regra especial

1. Adicione um valor a `FlightModifier` em `Core/FlightModifier.cs`.
2. Traduza-o em `FlightRules` no `FlightModifiers.Apply`. Se precisar de um número novo,
   adicione-o ao record `FlightRules` (com um padrão em `FlightRules.Default`) e use-o em
   `Core/Flight.cs` ou `Core/Course.cs`.
3. Traduza `modifier.{Nome}` e `modifier.{Nome}.help`. A tela de voo livre a lista sozinha.
4. Para usá-la na carreira, coloque-a em `DowntownTraffic` ou `MoonOrbits` em
   `Core/Career/Stages.cs`, ou nas regras de uma etapa.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-221645.png" alt="Configuração do voo livre"><br><sub>Configuração do voo livre</sub></td>
</tr>
</table>

## Adicionar um cenário

1. Adicione um valor a `Scenery` (`Core/Scenery.cs`) e a sua mistura de alvos em
   `Course.PickTargetKind`.
2. Dê a ele cores em `Rendering/SceneryPalette.cs`, um fundo em `WorldArt.DrawBackground` e
   pilares em `WorldArt.DrawGate`.
3. Traduza `scenery.{Nome}`. O voo livre o lista sozinho.

## Adicionar um tipo de alvo

1. Adicione um valor a `TargetKind` e o seu tamanho, velocidade e pontos em `TargetSpec.Of`
   (`Core/CourseObjects.cs`).
2. Dê a ele um peso em `Course.PickTargetKind` e um desenho em `WorldArt.DrawTarget`.
3. Os pontos dependem só do valor base, então o `Scoring` não muda.

## Adicionar um item da loja

1. Adicione um valor ao enum da sua seção em `Core/Shop/Cosmetics.cs` (`Hat`, `Eyewear`...).
2. Dê a ele um preço no dicionário da seção em `Core/Shop/ShopCatalog.cs`.
3. Desenhe-o em `Rendering/BirdArt.cs` (chapéus em `DrawHat`, óculos em `DrawEyewear`...).
4. Traduza `item.{Seção}.{Nome}`.
5. `ShopTests.The_whole_shop_can_be_bought_in_a_few_hours` confere se o preço total ainda
   cabe na economia (veja o [capítulo 4](../04-career-and-shop/README.pt-BR.md#a-economia-de-moedas)).

## Ajustar a dificuldade de uma etapa

`StageCatalog.Get` em `Core/Career/Stages.cs` define as regras de cada etapa (velocidade,
tamanho das passagens, barriga, vento, gaviões, comprimento do percurso). `Bands` define os
rivais do mais fraco ao mais forte (tempo de reação, ruído de voo, margem de segurança, erro
de mira, vontade de bombardear).

Valide com uma simulação em vez de intuição: voe muitos duelos entre as CPUs de referência
(`CpuProfile.Rookie`, `Challenger`, `Master`) e os rivais da etapa. O auxiliar
`Simulation.Run` em `tests/CrappyBird.Tests/CpuTests.cs` roda um voo inteiro em poucos
milissegundos:

```csharp
var stage = StageCatalog.Get(CareerStage.Beach);
var rival = StageCatalog.CreateRivals(CareerStage.Beach, new Random(1))[^1];
var result = Simulation.Run(stage.RulesAgainst(rival), stage.Scenery, seed: 7, CpuProfile.Master, rival.Style);
```

Os valores atuais e os seus resultados estão no [capítulo 4](../04-career-and-shop/README.pt-BR.md#balanceamento-por-simulação).

## Criar uma persona, um campeão ou um capítulo

- **Persona:** adicione um valor a `RivalPersona`, ajuste o perfil em
  `StageCatalog.CreateStyle` e traduza `persona.{Nome}`, `persona.{Nome}.help` e quatro falas
  por momento (`line.{Nome}.intro.0-3`, `line.{Nome}.win.0-3`, `line.{Nome}.lose.0-3`, de
  acordo com `CareerText.LinesPerMoment`).
- **Campeão:** declare-o em `Champions` (id, nome, persona, visual) com as falas
  `boss.{id}.intro/win/lose`.
- **Capítulo:** adicione `chapter.{Etapa}.title`, `chapter.{Etapa}.text` e `epilogue.{Etapa}`.
  Uma etapa nova também precisa de `Bands`, de regras em `StageCatalog.Get` e de uma entrada
  em `Reputation.Multiplier`.

## Adicionar um som

Adicione um `SoundCue`, sintetize-o no construtor do `AudioService` com
`ToneGenerator.Generate` e toque com `Services.Audio.Play`, normalmente num tratador de
evento da `FlightScene`. O ruído (`Waveform.Noise`) é bom para splats e batidas.

## Mudar a música

Edite as notas em `Audio/Music/MenuTheme.cs`. Os `MusicTests` garantem as regras: nada acima
de G5, melodia na escala pentatônica de Sol maior e um loop completo de 64 tempos.

## Capturar screenshots e vídeo

Os dois funcionam em builds Debug e Release. Screenshots vão para `Imagens/Crappy Bird/`
e vídeos para `Vídeos/Crappy Bird/`.

- **F2** salva um PNG da tela virtual de 1280x720, sem as barras pretas, seja qual for o
  tamanho da janela.
- **F3** inicia e para uma gravação MP4 (H.264, 60 fps). Um ponto vermelho piscando aparece
  na janela durante a gravação; ele não entra no vídeo.

Uma mensagem curta no rodapé da janela confirma que cada captura foi salva, ou
explica uma falha (ffmpeg não encontrado, arquivo não salvo). Como o ponto vermelho, ela é
desenhada só na janela e nunca aparece nas screenshots nem nos vídeos.

A gravação precisa do [ffmpeg](https://ffmpeg.org) no `PATH` (no Windows:
`winget install Gyan.FFmpeg` e reabra o terminal). Sem ele, F3 não faz nada.

Como funciona (`Rendering/FrameCapture.cs`): depois de `Renderer.EndFrame`, o frame continua
no `RenderTarget2D` do renderer. A screenshot chama `SaveAsPng` nele; o gravador o copia com
`GetData` e escreve os pixels brutos na entrada padrão de um processo `ffmpeg`, que os
codifica. Pontos importantes:

- O vídeo sai sem som: o MonoGame não expõe a mixagem de áudio. Use o OBS Studio quando um
  trailer precisar de som.
- Ler a GPU a cada frame custa alguns milissegundos, e o jogo espera se o ffmpeg atrasar.
  Nenhum frame é perdido, mas numa máquina lenta o jogo fica mais lento durante a gravação.
- Fechar o jogo encerra a gravação e ainda deixa um arquivo que toca normalmente.

> **Nota:** os vídeos não têm som. O MonoGame não expõe a mixagem de áudio, então o gravador do jogo (F3) captura só a imagem.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-221607.png" alt="Menu principal"><br><sub>Menu principal</sub></td>
<td align="center"><a href="../media/videos/video-20261222-074624.mp4"><img src="../media/images/screenshot-20261222-074636.png" alt="Carreira: quartas do Parque da Cidade contra Mona Wing"></a><br><sub>▶ Carreira: quartas do Parque da Cidade contra Mona Wing</sub></td>
</tr>
</table>

## Gerar as versões de navegador e Android

As duas compilam os mesmos arquivos do jogo de desktop; cada projeto só acrescenta um ponto de
entrada e uma classe de plataforma. Elas não estão na solution, porque precisam de ferramentas
extras e o jogo de desktop não.

### Navegador

**Usa:** o projeto `src/CrappyBird.Web`, o .NET compilado para WebAssembly e uma prévia do
MonoGame, a primeira com suporte à web.

**Instale**, só uma vez (o `dotnet-serve` é um pequeno servidor web para testar):

```bash
dotnet workload restore src/CrappyBird.Web/CrappyBird.Web.csproj
dotnet tool install -g dotnet-serve
```

**Gere e teste:**

```bash
dotnet publish src/CrappyBird.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Abra `http://localhost:8080`. Abrir o `index.html` direto do disco não funciona. Para publicar,
envie o conteúdo de `artifacts/web/wwwroot` para o itch.io ou o GitHub Pages como está. Os saves
ficam no navegador do jogador.

### Android

**Usa:** o projeto `src/CrappyBird.Android`, o MonoGame estável, o Android SDK e um JDK. O Visual
Studio não é necessário.

**Instale**, só uma vez. O segundo comando baixa o Android SDK e o JDK para `C:\android` e aceita
as licenças do Android; os dois últimos dizem ao build onde eles estão. No Linux e no macOS, troque
as pastas e defina as duas variáveis no seu shell.

```powershell
dotnet workload install android
dotnet build src/CrappyBird.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Depois, abra um novo terminal. Se você usa o Visual Studio, a carga de trabalho "Desenvolvimento de
interface do usuário de aplicativo multiplataforma do .NET" substitui este passo.

**Gere e teste**, com um celular conectado (depuração USB ligada) ou um emulador aberto:

```bash
dotnet build src/CrappyBird.Android -t:Run
```

Para ter um `.apk` e copiar para o celular, use `./scripts/publish.ps1 -Android`
([Publicar uma release](#publicar-uma-release)).

Para atender outro sistema, implemente `Platform/IGamePlatform.cs` em um projeto como esses.

## Publicar uma release

`scripts/publish.ps1` gera os pacotes que os jogadores baixam. Ele roda no PowerShell 7.4+
(Windows, Linux ou macOS):

1. Mude a versão em **dois** lugares: `<Version>` no `CrappyBird.csproj` e
   `GameInfo.Version` (mostrada no menu). O script para se os dois não baterem.
2. Rode `./scripts/publish.ps1` na raiz do repositório. Ele roda os testes, publica um build
   Release autocontido por sistema (o jogador não precisa do .NET) e empacota cada um em
   `artifacts/release/<versão>/`.
3. Crie a tag `v<versão>` (por exemplo `v1.2.0`) no GitHub e anexe os pacotes na release.

O padrão são todos os sistemas desktop que o MonoGame suporta: Windows, Linux e macOS, cada um
em x64 e ARM64. Escolha menos com `-Runtimes win-x64, linux-x64`. Builds Release não têm as
teclas de debug (F9/F10). Os pacotes de Windows são `.zip`; os de Linux e macOS são `.tar.gz`,
que guarda a permissão de executar o jogo. O build de macOS não é notarizado pela Apple, então
na primeira abertura o jogador precisa autorizá-lo nos ajustes de privacidade e segurança do
sistema.

O script vem da skill e encontra sozinho o projeto, o nome e a versão. `-Web` acrescenta a
versão de navegador em `.zip` e `-Android` acrescenta um `.apk`, assinado com a chave de debug
do computador que o gera: o celular só atualiza o jogo se o `.apk` novo tiver a mesma chave.

Próximo: [4. Carreira e loja](../04-career-and-shop/README.pt-BR.md)
