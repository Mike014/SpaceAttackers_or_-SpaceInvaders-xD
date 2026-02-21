# Space Attackers

Un classico gioco arcade ispirato a Space Invaders, sviluppato con Unity.

## Descrizione

Space Attackers e un gioco 2D in cui il giocatore controlla una navicella spaziale e deve difendersi da ondate di nemici alieni. Gli alieni si muovono orizzontalmente attraverso lo schermo, scendendo progressivamente verso il basso e sparando missili verso il giocatore.

## Caratteristiche

- **Movimento del giocatore**: Controllo orizzontale della navicella con limiti di movimento
- **Sistema di sparo**: Missili con cooldown per bilanciare il gameplay
- **Nemici intelligenti**: Gli alieni si muovono in formazione e sparano in modo casuale
- **Difficolta progressiva**: La velocita degli alieni aumenta man mano che vengono eliminati
- **Effetti di esplosione**: Feedback visivo alla distruzione di nemici e giocatore

## Controlli

| Azione | Input |
|--------|-------|
| Muovi a sinistra/destra | Frecce direzionali / A-D |
| Spara | Spazio / Click sinistro |

## Struttura del Progetto

```
Space Attackers/
├── Assets/
│   └── SpaceAttackersAssets/
│       ├── Art/PNG/Sprites/    # Sprite grafici
│       │   ├── Astronauts/     # Sprite astronauti
│       │   ├── Building/       # Sprite edifici
│       │   ├── Effects/        # Effetti visivi
│       │   ├── Meteors/        # Sprite meteore
│       │   └── Missiles/       # Sprite missili
│       └── Fonts/              # Font personalizzati
└── Project/
    └── Assets/Project/Scripts/
        ├── Player.cs           # Logica del giocatore
        ├── Enemy.cs            # Comportamento nemici
        └── GameController.cs   # Gestione della partita
```

## Componenti Principali

### Player
- Velocita di movimento configurabile
- Sistema di sparo con cooldown
- Rilevamento collisioni con nemici e missili nemici

### Enemy
- Gestione delle collisioni con i missili del giocatore
- Effetti di esplosione alla distruzione

### GameController
- Movimento della formazione nemica (orizzontale + discesa)
- Sistema di sparo automatico dei nemici
- Scaling della difficolta basato sui nemici rimanenti
- Gestione della condizione di vittoria/sconfitta

## Requisiti

- Unity 2019.4 o superiore
- .NET Framework compatibile con Unity

## Come Giocare

1. Apri il progetto in Unity
2. Carica la scena "Game"
3. Premi Play per iniziare
4. Usa le frecce per muoverti e spara per eliminare tutti i nemici
5. Evita i missili nemici e non lasciare che gli alieni ti raggiungano

## Meccaniche di Gioco

- **Vittoria**: Elimina tutti i nemici
- **Sconfitta**: Vieni colpito da un missile nemico o da un alieno
- **Difficolta**: Piu nemici elimini, piu velocemente si muovono i rimanenti

## Tecnologie Utilizzate

- **Engine**: Unity
- **Linguaggio**: C#
- **Grafica**: Sprite 2D PNG
- **Fisica**: Rigidbody2D e Collider2D

## Licenza

Progetto sviluppato a scopo educativo.
