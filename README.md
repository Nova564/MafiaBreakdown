# MafiaBreakdown - Architecture MVC

![main-menu](https://i.imgur.com/zygj7ZB.jpeg)

Ce projet utilise une architecture **Model–View–Controller (MVC)** afin de garantir une séparation claire des responsabilités, une meilleure lisibilité du code et une UI facilement maintenable.

## Composants MVC principaux

### Elixir
- **Model** : quantité actuelle et maximale, règles de gain et de dépense
- **View** : affichage visuel des points d’élixir
- **Controller** : régénération automatique, synchronisation Model → View

Ressource nécessaire pour poser des cartes et effectuer des actions.

---

### DefenseCard
- **Model** : état de la carte (coût, placement, état drag)
- **View** : affichage de la carte, feedback visuel, animations
- **Controller** : drag & drop, placement sur la grille, validation élixir

Cartes jouables permettant de placer des défenses sur la grille.

---

### Defense (Défenses placées)
- **Model** : santé et état de la défense
- **View** : sprite et barre de vie
- **Controller** : réception des dégâts et destruction

Représentation statique d’une défense une fois placée.

---

### Enemy (Ennemis)
- **Model** : santé, vitesse, états (déplacement, attaque)
- **View** : sprite, barre de vie, animations
- **Controller** : déplacement, détection des défenses, attaques, game over

Ennemis progressant vers la base et attaquant les défenses.

---

### Grid (Grille de jeu)
- **Model** : état des cellules (vide/occupé), calculs de tailles
- **View** : affichage des cellules, feedback visuel
- **Controller** : validation du placement, gestion du drag & drop

Zone de placement des cartes défensives.

---

### CardInspect (Inspection de cartes)
- **Model** : carte inspectée, état d’inspection
- **View** : panneau de détails, animations d’ouverture/fermeture
- **Controller** : gestion des inputs et du timeScale

Permet d’afficher les détails d’une carte au survol ou via une interaction.

---

## Build link

[itch.io](https://theobtey.itch.io/mafiabreakdown)

---

## Note

Je (Koray) n’était pas présent durant la semaine théorique, mais j'ai pris connaissance des concepts abordés et les ai appliqués lors de la phase de développement.