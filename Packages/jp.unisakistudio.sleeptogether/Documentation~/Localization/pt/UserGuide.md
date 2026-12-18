# Sleep Together

2.0.0 · Por publicar

No VRChat, até dois amigos podem deitar-se ao seu lado, um de cada lado. As suas 9 poses e as 5 de cada lado para convidados partilham 13 animações. Os convidados podem participar sem instalar a ferramenta.

- [Página do produto na BOOTH](https://yunisaki.booth.pm/items/3670993)
- [Histórico de alterações](CHANGELOG.md)

## Atualizar versões anteriores

1. Faça uma cópia de segurança de todo o projeto Unity e trabalhe numa cópia.
2. Se adicionou a ferramenta diretamente na antiga janela de configuração, remova as definições antigas do avatar e guarde a cena. Se usou o prefab de integração, mantenha-o no lugar.
3. Se utiliza o Kawaii Posing, atualize-o primeiro para a versão 3.2.1 ou posterior no ALCOM ou VCC.
4. Importe o instalador conforme indicado abaixo. Em «Migrar da versão anterior», confirme o nome do produto e, se houver dados do avatar, o respetivo destino. A migração é interrompida se forem detetados ficheiros adicionados ou alterados.
5. Só com a sua autorização é que o instalador move `UserGeneratedData`, se existir, para `Assets/UniSakiStudio/SleepTogether_UserGeneratedData` para proteger os dados. Em seguida, move a pasta antiga `Assets/UniSakiStudio/SleepTogether` e o ficheiro `SleepTogether.meta` para a Reciclagem e adiciona a nova versão. Se cancelar, os dados antigos permanecem intactos.

O prefab de integração antigo e o novo têm o mesmo GUID. As referências podem falhar temporariamente. Não substitua cenas nem prefabs até a instalação terminar e as posições e referências originais voltarem a estar disponíveis. Não volte a adicionar um prefab já colocado.

## Instalação

1. Extraia o ZIP adquirido e importe `添い寝ツール.unitypackage` para o Unity. Siga as indicações para configurar a licença e os pacotes.
2. Em Hierarchy, clique com o botão direito do rato no avatar e selecione “Adicionar Sleep Together” em “Unisaki Studio”. Pré-visualize as poses no Inspector antes de enviar o avatar.

Atualize este produto e Unisaki Posing System em conjunto no ALCOM ou VCC.

Unisaki Posing System `^3.3.4`

Requisitos: Unity 2022.3, VRChat Avatars SDK 3.10.4 ou posterior, Modular Avatar 1.x desde 1.16.2 e NDMF 1.x desde 1.14.8. Atualize os pacotes necessários em conjunto com VCC ou ALCOM.

## Controlos básicos no jogo

1. Em Expressions, ative “Ativar Sleep Together”. Em “Definições de poses”, escolha a sua posição e a sua pose. Depois, escolha a pose do seu amigo em “Visita à direita” ou “Visita à esquerda”.
2. Ajuste as alturas dos dois avatares para ficarem ao mesmo nível e ative “Fixar pés”.
3. O seu amigo aponta para o espaço livre junto a si, do lado que escolheu, e seleciona-o como faria para utilizar uma cadeira no VRChat. O avatar dele deita-se ao seu lado na pose que escolheu.
4. Se a imagem do seu amigo tremer, peça-lhe que se levante antes de ajustar a altura.

**Ativar Sleep Together** · **A minha altura ao dormir** · **Altura da visita**

| Menu | Poses |
| --- | --- |
| Direita | [Direita] Sobre o peito · [Direita] Gato enroscado · [Direita] Abraço |
| Centro | [Centro] De costas · [Centro] Repouso real · [Centro] Sobre o peito |
| Esquerda | [Esquerda] Sobre o peito · [Esquerda] Gato enroscado · [Esquerda] Abraço |
| Visita à direita | [Visita à direita] De costas · [Visita à direita] Repouso real · [Visita à direita] Sobre o peito · [Visita à direita] Gato enroscado · [Visita à direita] Abraço |
| Visita à esquerda | [Visita à esquerda] De costas · [Visita à esquerda] Repouso real · [Visita à esquerda] Sobre o peito · [Visita à esquerda] Gato enroscado · [Visita à esquerda] Abraço |

Pode alternar a fixação da cabeça, dos braços e dos pés para ajustar as partes que acompanham os seus movimentos. Com Fixar pés, pode mexer a cabeça enquanto o lado dos pés mantém a pose. Se quiser espelhar uma pose ou ajustar a sua altura, ative previamente as funções correspondentes no Unity.

## Onde configurar

| Separador | Definições principais |
| --- | --- |
| Funções | Adição de funções ao menu no jogo, Modo foto, respiração, imagens dos ícones e verificação do consumo de parâmetros |
| Poses | Poses a utilizar, pesquisa, adição, reordenação, pré-visualização e ajuste de animação |
| Configuração do avatar | Correção do corpo, importação da postura original e de movimentos próprios, predefinições |

Ative as funções necessárias antes de carregar o avatar. Os itens com «Abrir configurações» podem mostrar configurações detalhadas por baixo.

## Idioma de apresentação e documentos offline

Escolha o idioma em «Language / 言語», no topo do Inspector. Uma única escolha aplica-se ao Inspector e aos menus VRChat gerados. Carregue novamente o avatar para mudar o idioma dentro do jogo.

Sem escolha explícita, é usado o idioma do computador; idiomas não suportados utilizam inglês. São suportados Windows, macOS e Linux. A última escolha é guardada em EditorPrefs e reutilizada noutros projetos do mesmo utilizador do sistema neste computador. Todas as ferramentas de poses e todos os avatares usam o mesmo idioma. Alterá-lo no Inspector de qualquer ferramenta atualiza a preferência comum; as escolhas de idioma por avatar são ignoradas. Não existe sincronização com outros computadores. O armazenamento da licença não é alterado. O botão de idioma aparece apenas na confirmação inicial da instalação quando não há um idioma guardado. As alterações posteriores são feitas no Inspector.

[🌐](../index.html)

## Verificar e ajustar as poses

Com «Pré-visualização», disponível em cada pose de «Poses», pode mostrar a postura na Scene. Ao abrir «Ajuste de animação», pode ajustar a orientação do corpo e as articulações durante a pré-visualização e guardar o resultado.

A pesquisa por nome de pose, a adição de várias animações e a alteração da ordem também são feitas em «Poses». Desative ou elimine as poses desnecessárias.

A pré-visualização rápida não executa a compilação de MA e NDMF; por isso, verifique também o estado final, incluindo roupas e outros sistemas, depois de compilar o avatar.

### Ajuste às proporções

Pode utilizar a automação incluída, mas nem todas as poses precisam de IK. Ativar ajuste automático dos membros controla tudo; Ativar IK para esta pose controla individualmente.

Incorporar IK aos ajustes escreve o resultado atual numa nova animação e desativa IK na pose. Depois pode aperfeiçoar manualmente. Exige ajuste global e da pose ativos e regras aplicáveis.

### Imagens dos ícones das poses

Ao ativar «Gerar ícones das poses», em «Funções», pode adicionar imagens das poses ao menu no jogo. A compilação demora mais tempo devido à geração das imagens. Para reduzir o tamanho, ative «Reduzir tamanho dos ícones». Para Android, os ícones das poses não são gerados.

### Altura pés e Altura chão

Ao ativar os itens pretendidos em «Funções > Funções do menu» no Unity, estes são adicionados ao menu «Definições» do VRChat.

- **Altura pés**: ajusta a altura do lado dos pés, mantendo a posição da cabeça. Utilize quando os pés se afundam no chão ou ficam a flutuar, ou para acertar a altura com a da outra pessoa.
- **Altura chão**: desloca todo o corpo, incluindo a cabeça, para cima e para baixo. 50% é a altura original, 0% corresponde a 3m abaixo e 100% a 3m acima. Para repor a altura original, volte a um valor próximo de 50%.

### Modo foto

Pode deslocar o seu avatar para um local onde o consiga ver, ajustar a direção e tirar fotografias.

1. No Unity, ative «Funções > Funções do menu > Modo foto».
2. No VRChat, abra «Modo foto» e escolha a pose pretendida em «Escolher pose».
3. Com «Distância», desloque o avatar para a frente até 3m. Com uma distância superior a 0, o avatar fica virado para si.
4. Rode-o com «Direção» e, quando a posição estiver definida, ative «Fixar pés» se necessário. Os pés não são fixados automaticamente no início, pelo que pode ajustar a posição antes de os fixar.
5. Quando terminar de fotografar, prima «Sair da foto». A distância e a direção são repostas e a fixação dos pés é desativada.

Se adicionou «Sem gestos» ao menu, também pode mudar a forma das mãos dentro do Modo foto.

Se alterar a posição e a direção apenas no seu ecrã, os parâmetros sincronizados do Modo foto não são utilizados. Para mostrar a mesma posição e direção às outras pessoas, ative «Funções > Funções práticas > Sincronizar Modo foto» no Unity.

Se a sua cabeça ficar oculta ao aproximar-se e dificultar as fotografias, ative «Manter cabeça visível no Modo foto». Aplica-se ao seu ecrã durante as fotografias e, ao terminar, regressa a apresentação normal.

### Espelhar e Sem gestos

- **Espelhar**: ative «Funções > Funções do menu > Espelhar» e, no menu do VRChat, troque a esquerda e a direita da pose.
- **Sem gestos**: ative «Funções > Funções do menu > Sem gestos». Quando ativado no VRChat, a forma dos dedos definida na pose mantém-se mesmo ao apertar os comandos.

### Reduzir a deformação da pose causada pela rotação da cabeça

Ative «Funções > Funções práticas > Reduzir deformação por rotação da cabeça». Utilize quando, ao desativar Fixar cabeça, a postura do corpo se deforma porque a orientação do pescoço difere da pose original.

## Pré-cálculo

Ao guardar com «Atualizar pré-cálculo» os menus e as animações gerados, estes são reutilizados na compilação do avatar, o que torna o processo mais rápido. Mesmo sem pré-cálculo, os dados necessários são gerados durante a compilação normal.

Depois de alterar poses ou funções, consulte «Verificar configurações» no Inspector e, se utilizar o pré-cálculo, atualize-o. Ocultar um aviso não atualiza o resultado gerado.

## Notas de utilização

- Fixação com rastreamento de corpo inteiro não suportada.
- Proporções, roupa e alterações podem requerer ajustes.
- Base especial ou outros sistemas podem falhar na integração. Verifique Configuração do avatar > Integrar bloqueios de rastreamento com outras ferramentas.
- Movimento/rotação do Modo foto e altura do chão também corrigem movimentos padrão/próprios sem pose. Verifique vista e substituições no cliente VRChat.
- Supressão do balanço padrão só afeta repouso normal, não todas as causas.

Comunique versões do produto, sistema comum, Unity, VRChat SDK, Modular Avatar e NDMF, avatar utilizado, passos de reprodução e erros da Console.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Termos de utilização

Utilize este produto apenas depois de aceitar os termos de utilização, elaborados com a licença VN3.

- [日本語 · PDF](../../../Documents/%E6%B7%BB%E3%81%84%E5%AF%9D%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/SleepTogetherTermsOfUse%28English%29.pdf)
