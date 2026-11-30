# provaPJ202602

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
*- Movimentar o personagem:* O jogador controla livremente os deslocamentos nas quatro di-
reções. A progressão geral da fase ocorre da esquerda para a di-
reita, sem corrida automática.

*- Ataque:* O rifle dispara projéteis que causam dano aos zumbis. Cada inimi-
go possui pontos de vida e é eliminado quando eles chegam a zero.

*- Coletar suprimentos:* Pacotes repõem a munição limitada do rifle; kits médicos recupe-
ram a vida do personagem, respeitando os valores máximos defi-
nidos pela equipe.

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
