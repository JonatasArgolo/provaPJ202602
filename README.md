# Prova Prática de Programação para Jogos 2026.2

LINK PLAY UNITY:

https://play.unity.com/en/games/0885efdf-7ddd-449a-842e-33c502c296a0/invasao-zumbi-na-chapada-diamantina

LINK GAMEPLAY RESUMIDA:

https://youtu.be/xDLs3Zg3MAk

# Invasão Zumbi na Chapada Diamnatina
![Texto alternativo](https://cdn.discordapp.com/attachments/1480868170926653520/1576763596594221147/image.png?ex=6b0e1b08&is=6b0cc988&hm=31784ed47e38c050b58a58345280f4292f798d7f68b093e28d12f0ec08d4be57&)



A Chapada Diamantina sempre foi conhecida por suas montanhas imponentes, cachoeiras cristalinas e trilhas que atravessam paisagens de tirar o fôlego. Durante décadas, suas pequenas cidades foram símbolos de tranquilidade, onde o tempo parecia caminhar mais devagar. 
Mas, derrepente, tudo mudou. Uma misteriosa infecção começou a se espalhar pelas cidades da Bahia. Salvador caiu primeiro. Depois, Feira de Santana e outras cidades do interior. Em poucos dias, as estradas ficaram desertas, as comunicações desapareceram e milhares de pessoas foram transformadas em criaturas famintas. A Chapada Diamantina parecia ser o último lugar seguro. Entretanto, a tranquilidade acabou quando os primeiros infectados chegaram a Lençóis. As ruas históricas foram tomadas por zumbis, pousadas abandonadas se transformaram em esconderijos e as trilhas que antes recebiam turistas passaram a esconder perigos mortais. 
Em meio ao caos, o personagem escolhidopelo jogador, Capitã Silva, decide enfrentar a invasão. Com um rifle e determinação, precisa atravessar o meio rural devastado e alcançar um abrigo nas montanhas, onde está localizado o ponto de evacuação por helicóptero. Para embarcar, deverá derrotar a horda que ocupa essa região. O tempo está acabando. Os infectados estão por toda parte.

## Objetivo:
Atravessar a zona rural devastada em direção ao abrigo nas montanhas, eliminando zumbis e
desviando de obstáculos. No ponto de evacuação, derrotar a horda final e entrar no helicóptero.

## Principais Mecânicas:
*- Movimentar o personagem:* O jogador controla livremente os deslocamentos nas quatro direções. A progressão geral da fase ocorre da esquerda para a direita, sem corrida automática.

*- Ataque:* O rifle dispara projéteis que causam dano aos zumbis. Cada inimigo possui pontos de vida e é eliminado quando eles chegam a zero.

*- Coletar suprimentos:* Pacotes repõem a munição limitada do rifle; kits médicos recuperam a vida do personagem, respeitando os valores máximos definidos pela equipe.

##Game Design

A forma que escolhemos para que o jogador experimente de todo o mapa do jogo, foi a utilização de prefabs posicionados pelo mapa. Como a horda final requer muita munição, além dos zumbis que estão espalhados pelo mapa que o jogador eventualmente vai encontrar e que ele precisará matar, em algum momento o jogador vai precisar ter mais munição para eliminar toda a horda final. Isso faz com que o jogador tenha que explorar mais o mapa enquanto procura mais caixas de munição e eventualmente Medkits. Como o foco do jogo é focado mais pela cidade, inserimos algumas caixas no inicio da gameplay, além de caixas espalhadas do lado totalmente oposto que o jogador inicia a fase para que explore mais o mapa enquanto procura por elas. São necessárias 3/4 caixas de munição, contando com as munições que o jogador naturalmente inicia na fase, para que ele consiga finalizar o jogo, foi uma das formas também de fazer com que o jogador, que ja conhece a fase, não ficasse preso a somente um único lado da cidade, forçando ele a dar uma volta para encontrar as outras caixas de munição.

<img src="Assets/Scenes/Fundo.png" alt="Imagem do projeto" width="600">

## Principais Scripts:
### PlayerController.cs
Esse script gerencia a movimentação 2D top-down, a mira pelo cursor do mouse, as animações direcionais e as reações de dano e morte do jogador na Unity. Ele exige um componente Rigidbody2D e se integra com os scripts DirectionalSpriteAnimator, Health e PlayerShooting.

Suas principais variáveis são:
```csharp
public float speed = 4f;
public bool canMove = true;

public string idleState = "Idle";
public string moveState = "Run";
public string hitState = "TakeDamage";
public string dieState = "Die";

public Vector2 AimDirection { get; private set; } = Vector2.down;

private Rigidbody2D rb;
private DirectionalSpriteAnimator anim;
private Health health;
private Camera cam;

private bool dead;
private int lastHp;
```
Onde speed e canMove Controlam a velocidade de deslocamento e se o jogador pode se mover; idleState, moveState, hitState e dieState são os nomes das animações usadas no DirectionalSpriteAnimator; AimDirection é a direção normalizada da mira em direção ao mouse (consumida pelo PlayerShooting); rb, anim, health e cam são referências em cache para física (Rigidbody2D), animação, sistema de vida e câmera principal; e dead e lastHp controlam o estado de morte e rastreiam a vida anterior para detectar quando o jogador sofreu dano.

No código: 

*- Start() e OnDestroy():* Configuram o Rigidbody2D (gravidade zero e rotação travada) e inscrevem/desinscrevem o script nos eventos do componente Health.

*- Update():* Lê as teclas de movimento (WASD/Setas), calcula a direção do mouse (ScreenToWorldPoint) e atualiza para onde o sprite olha e qual animação (Idle/Run) deve tocar.

*- FixedUpdate():* Aplica a movimentação física no corpo rígido (rb.linearVelocity = movement * speed).

**- PlayShootAnimation(): **Método público chamado pelo PlayerShooting para disparar a animação de tiro.

*- HandleHealthChanged() e HandleDied():* Tocam a animação de dano ao perder vida e, ao morrer, travam o movimento, zeram a velocidade física e executam a animação de morte.


<img src="Assets/Scenes/HUDPLAYER.png" alt="Imagem do projeto" width="600">

### Bullet.cs
O script Bullet controla o comportamento dos projéteis: movimentação, tempo de vida, aplicação de dano por colisão e efeitos visuais de disparo e impacto. Dste modo, são necessárias variáveis como:
``` csharp
public float speed = 12f;
public int damage = 25;
public float lifetime = 1f;

public GameObject muzzleFlashPrefab; 
public GameObject hitEffectPrefab;

public float flashAngleOffset = 0f;
```
As variáveis speed, damage e lifetim definem a velocidade do tiro, o dano causado ao alvo e o tempo máximo até o projétil se autodestruir; já as de muzzleFlashPrefab e hitEffectPrefab são prefabs opcionais para o clarão do disparo e o efeito de impacto (ex.: sangue); e, por fim, a flashAngleOffset oferece ajuste manual de rotação caso o sprite do clarão apareça desalinhado.

<img src="Assets/Scenes/TIROPORRADAEBOMBA.png" alt="Imagem do projeto" width="600">

 No código:

*- Awake():* Obtém o Rigidbody2D, zera a gravidade e agenda a destruição automática da bala após o tempo de lifetime.

*- Launch():* Aplica a velocidade na direção do disparo, rotaciona o projétil para apontar no sentido do tiro e chama o efeito de clarão, se configurado.

*- OnTriggerEnter2D():* Trata as colisões ignorando o jogador (Player) e outros triggers. Se o objeto atingido tiver o componente Health, aplica o dano, instancia o efeito de impacto e destrói o projétil.

*- SpawnMuzzleFlash() e SpawnEffect():* Instanciam os efeitos visuais de disparo (ajustando a direção via DirectionalSpriteAnimator ou rotação) e de impacto, destruindo-os automaticamente após 1,5 segundo.


### Pickup.cs
Nesse script são gerenciados os itens coletáveis no cenário (munição e kits médicos), que restauram os recursos do jogador ao entrar em contato com eles. Assim, suas variáveis são:
``` csharp
public enum PickupType { Ammo, Health }

public PickupType type = PickupType.Ammo;

public int amount = 20;
```
A PickupType (enum) define os dois tipos possíveis de coletáveis: Ammo (munição) e Health (vida); Enquanto isso, a type escolhe no Inspector se o prefab funcionará como pacote de munição ou kit médico; e amount define a quantidade de munição ou vida restaurada ao coletar o item (padrão: 20).

No código:

*- Reset():* Configura automaticamente o Collider2D obrigatório como Trigger (isTrigger = true) ao adicionar o script no objeto.

*- OnTriggerEnter2D():* Detecta a colisão apenas com o jogador (Player). Verifica se o jogador já está com a munição (PlayerShooting) ou a vida (Health) no máximo — caso não esteja, adiciona o valor de amount (AddAmmo ou Heal) e destrói o coletável.


### Health.cs
O script Health implementa um sistema de vida reutilizável, usado tanto pelo jogador quanto pelos inimigos (zumbis), gerenciando dano, cura e notificações por eventos.
Suas principais variáveis são:
```csharp
 public int maxHealth = 100;
public int CurrentHealth { get; private set; }
public bool IsDead { get; private set; }

public event Action<int, int> OnHealthChanged;
public event Action<Health> OnDied;
```
Onde, maxHealth define a quantidade máxima de vida da entidade (padrão: 100); já a CurrentHealth e IsDead são propriedades públicas (somente leitura externa) que informam a vida atual e se a entidade já morreu; e OnHealthChanged e OnDied são eventos (Action) disparados para avisar outros scripts (como HUD, PlayerController ou IA) quando a vida muda ou chega a zero.

No código:

*- Awake() e Start():* Inicializa a vida no máximo (CurrentHealth = maxHealth) e dispara o OnHealthChanged no início para sincronizar interfaces como barras de vida.

*- TakeDamage():* Reduz a vida sem deixá-la negativa (Mathf.Max), notifica o OnHealthChanged e, caso chegue a 0, marca IsDead = true e dispara o evento OnDied.

*- Heal():* Recupera vida respeitando o limite de maxHealth (Mathf.Min) — ignorando a cura se já estiver morto — e notifica o OnHealthChanged.



### GameManager.cs

O script GameManager é o responsável por controlar todo o jogo, desde o inicio, até o final. Ele controla as animações, o sistema de pontuação e a condição de derrota do jogo.

```csharp
public static GameManager Instance { get; private set; }

    [Header("Player")]
    public PlayerController player;

    [Header("Personagem escolhido (0 = Capitão, 1 = Capitã)")]
    public SpriteSet[] characterSpriteSets = new SpriteSet[2];   // animações (SpriteSet_Sobrevivente...)
    public Sprite[] characterSprites = new Sprite[2];            // reserva: sprite parado
    public Sprite[] characterPortraits = new Sprite[2];
    public Image portraitImage;
```

Junto do metodo ApplyCharacter, é o responsável por realizar a troca dos sprites quando você seleciona o seu personagem na Cena inicial, permitindo que o jogador use dos dois personagens(também altera a imagem do HUD a depender de qual personagem ele escolher). Naturalmente o jogador ja inicia o jogo como Capitã Silva, mas pode alterar para o Capitão Silva.

<img src="Assets/Scenes/FotoExemplo" alt="Imagem do projeto" width="600">

```csharp
    [Header("Pontuação")]
    public TMP_Text scoreText;
    public int victoryBonus = 200;
    public int Score { get; private set; }
```
Com os metodos AddScore e UpdateScore, permite fazer a soma e o controle da pontuação do jogador durante o jogo.


```csharp
    [Header("Tela final (GameOverScreen)")]
    public GameObject endScreen;
    public TMP_Text endTitleText;
    public TMP_Text endScoreText;            
    public float defeatDelay = 1.5f;
    public string menuSceneName = "StartScene";

    public bool GameEnded { get; private set; }

    private Health playerHealth;
    private bool endShown;
```

OnPlayerDied, ShowEndScreen e EndGame são os métodos que ele utiliza para iniciar as telas de condição de vitória ou derrota e permitir que o jogador retorne ao menu (BackToMenu) ou jogue novamente(RestartGame)

### SpriteSet.cs

Uma das partes que achamos que seria a mais complicada de aplicar ao projeto, as animações dos personagens, mas que foi de certa forma rápida, foi a inserção das animações em diferentes ângulos. O que facilitou muito a aceleração dessa parte foi a utilização de Tools, uma novidade que nunca havia testado nos projetos anteriores.

```csharp
  [System.Serializable]
    public class Direction
    {
        public Sprite[] frames;
    }

    [System.Serializable]
    public class Clip
    {
        public string name;
        public float fps = 12f;
        public Direction[] directions;
    }

```
Ele faz o mapemanto das direções a medida que o jogador vai mexendo o cursor do mouse na tela, todo o resto do trabalho que faz essa função, tanto para a animação do player quanto para a do zombie está no SpriteSetBuilder, que cria todo o SpriteSet que me permite inserir em DirectionalSpriteAnimator (outro script do jogo) que realiza os estados que o jogador passa durante o jogo (andar, atirar, morrer, etc).

### ZombieSpawner.cs

Esse script permite criar spawners que espalhei pelo mapa, sendo o total 5 spawners, cada um com dois tipos de zumbi. Eles utilizam de 3 prefabs (Andarilho e Turista e alguns com o Trabalhador Rural) dos zumbis que ja existem na horda final que ja são spawnados inicialmente no mapa. Ele escolhe de forma aleatória qual tipo dos zumbis vão spawnar naquela sessão do jogo, sendo um total de 3 a 5 dependendo do spawner que o jogador se aproximar. Os spawners ficam consideravelmente próximos dos items que estão espalhados pelo mapa (Munição e Kits médicos) para que assim que ele se aproxime, ou não, ja exista a chance de aparecer mais zumbis para ele enfrentar.

No geral, os zumbis foram separados desta forma:

-> Andarilho: mais lento, menos vida. Consequentemente o que entrega menos pontuação.
-> Turista Infectado: Mais rápido, mais vida. colocamos ele com uma velocidade média não tão absurda para nao dificultar a gameplay. Entrega média pontuação
-> Trabalhador Rural: Velocidade parecido com a do Turista, coloquei uma velocidade equiparada. Utilizei dele como desafio maior, apresenta mais vida que todos e consequentemente a maior pontuação.


```csharp

    public ZombieController[] prefabs;       
    public int count = 3;
    public float radius = 2f;
    public float activationDistance = 12f;   
    public bool isFinalHorde;
    public Transform container;              
    public LayerMask blockingLayers = ~0;

    public bool HasSpawned { get; private set; }

    private Transform player;
```
Ele também nos permitiu ajustar o ZombieController, para definir quem era um Zumbi da horda e um zumbi de Spawn, fazendo com que o jogo não confundisse e não entregasse a condição de vitória (que fica estritamente aos zumbis perto do helicóptero).

Uma das parte engraçadas durante esse processo, é que seu collider tava tão grande que os zumbis davam dano a metros de distancia, precisamos encontrar alguma alternativa de otimizar e alterar todos os colisores sem ir de um por um. Usamos de outro Tool (ZombieTuneTool) para nos auxiliar nesta parte do projeto, que também salvou bastante nosso tempo.

