# TMNT (jogo de aprendizado)

Idioma: português. Modo aprendizado: explicar o que vou fazer e esperar autorização antes de agir.

## Decisões fechadas
- Unity 6 LTS (6000.6.12f1), C#, URP. Projeto na pasta game/.
- 2.5D com modelos 3D, tom cartoon colorido do arcade (contorno preto, cores saturadas, texturas pintadas à mão, pixelização leve). Nada de sprites 2D.
- Câmera lateral por zonas de fase: cada trecho define ângulo, distância e altura (permite caminhos diagonais). O movimento segue o eixo da zona.
- Especial: câmera de ombro focada no jogador que o lançou (dono). Outros jogadores podem combinar, sempre ancorados no dono. Quem não participa fica congelado. O especial (sequência de golpes ou magia) ainda será definido.
- Co-op local de 1 a 4 jogadores; o início é single-player escolhendo entre as 4 tartarugas. Online fica para o futuro (só deixar espaços de UI para vidas e pontos).
- Meta: 60 fps em RTX 3060 Laptop 6 GB, 16 GB de RAM. Texturas de 512 a 1024 px, luz mais baked que dinâmica.

## Entrada (input)
- Teclado navega (WASD e setas); mouse ataca e aciona elementos (botão esquerdo = ataque principal, direito = secundário).
- Todo código de jogo lê comandos por IPlayerInputSource/PlayerCommands (Tmnt.Core), nunca direto de um dispositivo. Assim, controle ou co-op remoto (online, futuro) entram trocando só a fonte.
- Decidido: o jogo é só PC, teclado e mouse. Sem controle nem analógico. Com um único mouse, o co-op de 2 a 4 jogadores no mesmo PC fica em aberto (a rever; o co-op online é o caminho provável).
- Mira: o golpe vai para onde o mouse aponta (IAimSource). Clicar num alvo aplica o dano só nele, se estiver ao alcance.
- Nos namespaces Tmnt.*, "Camera" e "Input" colidem com UnityEngine.Camera/Input: escrever UnityEngine.Camera quando preciso.

## Bibliotecas (Assembly Definitions)
Tmnt.Core, Tmnt.Input, Tmnt.Characters, Tmnt.Combat, Tmnt.Camera, Tmnt.Special, Tmnt.Enemies, Tmnt.UI, Tmnt.Levels.
Cada uma só referencia as que declara; Core não depende de ninguém.

## Convenções de C#
- Namespaces iguais ao nome da biblioteca. Um tipo por arquivo.
- Dados de personagens, golpes e inimigos em ScriptableObjects.
- Sem Find/GetComponent em Update; eventos em vez de acoplamento direto.
- Formatar com dotnet format antes de commitar.

## Regras para o Claude
- Não editar Library/, Temp/, Logs/ nem arquivos .meta à mão.
- Não instalar programas nem conectores sem autorização.
- Não commitar nem dar push sem pedido explícito.
- Arte final é feita na Unity ou no Blender; o Claude só gera esquemas por código.
