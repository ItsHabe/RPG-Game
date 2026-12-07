# 🗡️ Underground Escape — Procedural 2D Survival Roguelike

![Status](https://img.shields.io/badge/Status-In%20Development-yellow)
![Genre](https://img.shields.io/badge/Genre-Roguelike%202D-blue)
![Engine](https://img.shields.io/badge/Tech-[np.%20Unity%20%2F%20C%23%20%2F%20Python]-green)

Turowa gra przetrwania 2D osadzona na proceduralnie generowanej siatce kafelków. Odnajdź wyjście na każdym kolejnym poziomie, zarządzając kurczącym się zapasem jedzenia i unikając (lub pozbywając się) przeciwników.

Oficjalna strona projektu: https://itshabe.github.io/RPG-Game/

🎮 Znajdziesz tam informacje o grze, aktualności, licznik pobrań oraz w przyszłości formularz feedbacku.
> **💡 Główna mechanika:** Jedzenie to jednocześnie Twoje **punkty życia** oraz **licznik czasu**. Każdy wykonany ruch kosztuje `1` jednostkę jedzenia.

---

## 🎮 O grze i rozgrywce (Core Gameplay Loop)

Każda tura wymaga podjęcia decyzji taktycznej: czy ryzykować utratę cennych tur na niszczenie ścian i zbieranie zapasów, czy jak najszybciej biec do wyjścia?

* **🎲 Generowanie proceduralne:** Układ ścian, jedzenia, przeciwników oraz wyjścia jest losowany przy każdym uruchomieniu i przejściu na nowy poziom — żadne dwie rozgrywki nie są takie same.
* **⏱️ System turowy (Tick-based):** Świat pozostaje w bezruchu do momentu Twojej akcji. Każdy ruch przesuwa czas gry o dokładnie `1 tick`.
* **🍖 Zarządzanie zasobami:** Zbieraj jedzenie z planszy, aby uzupełniać zapasy. Gdy licznik spadnie do `0` — następuje **Game Over**.
* **⚔️ Walka i przeszkody:**
  * **Ściany:** Blokują drogę, ale można je zniszczyć wielokrotnym atakiem.
  * **Przeciwnicy:** Poruszają się równolegle z Tobą. Wejście na wroga zadaje mu `1 HP` obrażeń, natomiast atak wroga odbiera Ci cenne jedzenie.

---

## 🕹️ Sterowanie

| Klawisz | Akcja | Koszt |
| :--- | :--- | :--- |
| `W` / `A` / `S` / `D` lub `Strzałki` | Ruch w 4 kierunkach / Atak w ścianę lub wroga | `-1` Jedzenia (1 Tick) |
| `Spacja` | Przeczekanie tury bez ruchu postaci (np. aby przepuścić przeciwnika) | `-1` Jedzenia (1 Tick) |

---

## 🏗️ Architektura projektu

Sercem gry jest klasa **`GameManager`**, która spaja wszystkie moduły i zarządza cyklem życia poziomu w 5 krokach:

1. **Inicjalizacja poziomu:** Generator planszy tworzy siatkę i rozstawia elementy (ściany, jedzenie, wrogów, gracza, wyjście).
2. **Oczekiwanie na ruch (Input):** Symulacja czeka na akcję gracza.
3. **Akcja gracza i Tick:** Wykonanie ruchu/ataku lub przeczekanie tury oraz odjęcie `1` jednostki jedzenia.
4. **Tura przeciwników:** Wszyscy aktywni wrogowie wykonują swój ruch w ramach tego samego ticka.
5. **Weryfikacja stanu:** Sprawdzenie warunku przejścia dalej (`Exit Cell` ➔ kolejny poziom) lub porażki (`Jedzenie == 0` ➔ Game Over).

---

## 🗺️ Roadmapa (Harmonogram prac)

- [x] **Etap 1:** Generator planszy i siatka komórek
- [x] **Etap 2:** Postać gracza i poruszanie się w 4 kierunkach
- [ ] **Etap 3:** System turowy (Tick)
- [ ] **Etap 4:** System zasobów jedzenia
- [ ] **Etap 5:** Destrukcyjne ściany
- [ ] **Etap 6:** Detekcja pól specjalnych i wyjście z poziomu (`Exit Cell`)
- [ ] **Etap 7:** Centralny `GameManager` i pętla gry
- [ ] **Etap 8:** Przeciwnicy i system walki

---

## 🚀 Jak uruchomić projekt lokalnie

1. Sklonuj repozytorium:
   ```bash
   git clone [https://github.com/](https://github.com/)[twoj-nick]/[nazwa-repozytorium].git
