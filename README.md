# MafiaBreakdown - MVC Architecture

![main-menu](https://i.imgur.com/zygj7ZB.jpeg)

This project uses a **Model-View-Controller (MVC)** architecture to ensure a clear separation of responsibilities, better code readability, and an easily maintainable UI.

## Main MVC Components

### Elixir

- **Model**: current and maximum quantity, gain and expense rules
- **View**: visual display of elixir points
- **Controller**: automatic regeneration, Model → View synchronization

Resource needed to play cards and perform actions.

---

### DefenseCard

- **Model**: card state (cost, placement, drag state)
- **View**: card display, visual feedback, animations
- **Controller**: drag & drop, grid placement, elixir validation

Playable cards that allow placing defenses on the grid.

---

### Defense (Placed Defenses)

- **Model**: defense health and state
- **View**: sprite and health bar
- **Controller**: damage reception and destruction

Static representation of a defense once placed.

---

### Enemy

- **Model**: health, speed, states (movement, attack)
- **View**: sprite, health bar, animations
- **Controller**: movement, defense detection, attacks, game over

Enemies progressing toward the base and attacking defenses.

---

### Grid

- **Model**: cell states (empty/occupied), size calculations
- **View**: cell display, visual feedback
- **Controller**: placement validation, drag & drop handling

Area for placing defensive cards.

---

### CardInspect (Card Inspection)

- **Model**: inspected card, inspection state
- **View**: details panel, opening/closing animations
- **Controller**: input handling and timeScale management

Allows displaying card details on hover or through interaction.
