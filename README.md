🎮 GAME DESIGN DOCUMENT (GDD)
🗡️ Turowa gra przetrwania 2D na siatce
Procedural Roguelike
📋 Informacje o projekcie
Parametr	Opis
🎯 Gatunek	Roguelike 2D / Survival
🗺️ Widok i przestrzeń	Dwuwymiarowa plansza (siatka komórek)
⏳ System czasu	Turowy (Tick-based)
🌍 Generowanie mapy	Proceduralne (losowe)
🎮 Główny cel	Odnalezienie wyjścia i przetrwanie kolejnych poziomów
📑 Spis treści
🎯 Przegląd i założenia gry
⚙️ Szczegółowe mechaniki gry
🌍 Środowisko i generowanie proceduralne
⏳ System turowy i sterowanie
🍖 System zasobów i warunek przegranej
🧱 Przeszkody, przeciwnicy i cel poziomu
🛠️ Harmonogram implementacji
🏗️ Architektura i przepływ danych
🎯 1. Przegląd i założenia gry

Projektowana gra to turowy roguelike 2D z elementami survivalu, osadzony na dwuwymiarowej planszy zbudowanej z siatki kwadratowych komórek (kafelków).

Głównym zadaniem gracza jest odnalezienie wyjścia na każdym kolejnym poziomie przy jednoczesnym umiejętnym zarządzaniu kurczącym się zapasem jedzenia oraz unikaniu lub zwalczaniu przeciwników.

🔄 Główna pętla rozgrywki (Core Gameplay Loop)

Jedzenie pełni w grze podwójną funkcję:

❤️ Punkty życia – utrata jedzenia oznacza stopniowe zbliżanie się do końca rozgrywki.
⏳ Licznik czasu – każdy wykonany ruch kosztuje 1 jednostkę jedzenia.

Mechanika ta wymusza na graczu ciągłe podejmowanie decyzji strategicznych:

Czy warto tracić tury na niszczenie ścian?
Czy opłaca się zbierać dodatkowe zapasy?
Czy lepiej ominąć przeciwnika, czy podjąć z nim walkę?
Czy należy eksplorować planszę, czy jak najszybciej dotrzeć do wyjścia?

Głównym założeniem rozgrywki jest balans pomiędzy eksploracją, walką i zarządzaniem zasobami.

⚙️ 2. Szczegółowe mechaniki gry
2.1. 🌍 Środowisko i generowanie proceduralne
🗺️ Plansza (Board)

Plansza składa się z regularnej siatki kwadratowych komórek (Cells), które stanowią podstawową jednostkę przestrzeni w grze.

Każda komórka może reprezentować określony element otoczenia, np.:

🟩 Puste pole – umożliwia poruszanie się.
🧱 Ściana – blokuje przejście.
🍖 Jedzenie – pozwala uzupełnić zapasy.
👾 Przeciwnik – stanowi zagrożenie dla gracza.
🚪 Wyjście – umożliwia przejście do kolejnego poziomu.
🎲 Generowanie proceduralne

Układ każdego poziomu jest generowany losowo w momencie uruchomienia gry oraz po przejściu do kolejnego etapu.

Proceduralnie rozmieszczane elementy:

Ściany.
Jedzenie.
Przeciwnicy.
Wyjście.

Dzięki temu każda rozgrywka może oferować inne doświadczenie, a żadne dwa poziomy nie muszą wyglądać identycznie.

2.2. ⏳ System turowy (Tick) i sterowanie
⏱️ Jednostka czasu (Tick)

Gra wykorzystuje system turowy. Świat pozostaje w bezruchu do momentu wykonania akcji przez gracza.

Każda wykonana akcja przesuwa czas gry o dokładnie 1 jednostkę (Tick).

🎮 Poruszanie się gracza

Gracz może przemieszczać się o jedną komórkę w czterech kierunkach kardynalnych:

Klawisz	Akcja
⬆️ W / Strzałka w górę	Ruch w górę
⬇️ S / Strzałka w dół	Ruch w dół
⬅️ A / Strzałka w lewo	Ruch w lewo
➡️ D / Strzałka w prawo	Ruch w prawo
␣ Spacja	Oczekiwanie – zużycie 1 Tick bez przemieszczania postaci

Dodatkowa mechanika – Oczekiwanie (Wait):

Naciśnięcie klawisza Spacja powoduje zużycie dokładnie 1 jednostki czasu (Tick), bez zmiany pozycji gracza.

Podczas oczekiwania:

🍖 Zapas jedzenia zmniejsza się o 1 jednostkę.
👾 Przeciwnicy wykonują swoje ruchy.
⏳ Upływa jedna tura gry.
📍 Pozycja gracza pozostaje bez zmian.

Mechanika oczekiwania pozwala graczowi celowo przepuszczać tury, np. w celu sprowokowania ruchu przeciwników lub przeczekania określonej sytuacji.

Ruch jest możliwy wyłącznie na dozwolone pola, które nie są zablokowane przez przeszkody.

2.3. 🍖 System zasobów (Jedzenie) i warunek przegranej

Jedzenie jest jednym z najważniejszych zasobów w grze. Jego ilość bezpośrednio wpływa na możliwość dalszego przetrwania.

📦 Pula początkowa

Gracz rozpoczyna rozgrywkę z określoną z góry ilością jedzenia.

📉 Zużycie na turę

Każdy wykonany Tick automatycznie odejmuje 1 jednostkę jedzenia z aktualnych zapasów gracza.

🍗 Zbieranie zasobów

Wejście na komórkę zawierającą jedzenie powoduje jego automatyczne zebranie i zwiększenie aktualnego zapasu.

💀 Koniec gry (Game Over)

W momencie, gdy poziom jedzenia spadnie do 0, rozgrywka natychmiast się kończy.

⚠️ Gracz musi stale kontrolować poziom zapasów, ponieważ każda akcja przybliża go do końca rozgrywki.
2.4. 🧱 Przeszkody, przeciwnicy i cel poziomu
🧱 Ściany (Walls)

Ściany są rozmieszczane losowo na planszy w celu ograniczenia swobodnego poruszania się.

Gracz może je zniszczyć poprzez wielokrotne ataki, wykonując ruch w kierunku zajętej przez ścianę komórki.

Każda ściana posiada określoną wytrzymałość, która zmniejsza się wraz z kolejnymi atakami.

👾 Przeciwnicy (Enemies)

Przeciwnicy stanowią zagrożenie dla gracza i aktywnie uczestniczą w systemie turowym.

Ich zachowanie:

Poruszają się podczas każdego Ticka.
Reagują na działania gracza.
Mogą wejść na komórkę zajmowaną przez gracza.
Kontakt z graczem powoduje utratę określonej ilości jedzenia.
⚔️ System walki

Gracz może atakować przeciwników poprzez wykonanie ruchu w kierunku komórki zajmowanej przez wroga.

Zasady walki:

Atak gracza zadaje przeciwnikowi 1 punkt obrażeń.
Każdy przeciwnik posiada określoną liczbę punktów życia (HP).
Po spadku HP do 0 przeciwnik zostaje usunięty z planszy.
🚪 Wyjście z poziomu (Exit Cell)

Na każdej planszy znajduje się specjalna komórka reprezentująca wyjście.

Po dotarciu do niej:

Bieżący poziom zostaje zakończony.
Licznik poziomów zostaje zwiększony.
Generator tworzy nową planszę.
Rozpoczyna się kolejny etap rozgrywki.
🛠️ 3. Harmonogram implementacji (Zależności zadań)

Implementacja projektu została podzielona na 8 głównych etapów. Kolejność prac wynika z zależności architektonicznych – od podstawowych mechanik planszy po kompletną pętlę rozgrywki i system przeciwników.

Etap	Moduł / Zadanie	Zakres prac	Zależność
1️⃣	Generator planszy	Implementacja siatki komórek oraz algorytmu losowego rozmieszczania elementów.	Brak
2️⃣	Gracz i poruszanie się	Utworzenie postaci gracza, umieszczenie jej na planszy oraz obsługa ruchu w 4 kierunkach.	Krok 1
3️⃣	System tur (Tick)	Mechanizm przeliczający pojedynczą turę po każdym ruchu gracza.	Krok 2
4️⃣	Zasoby jedzenia	Dodanie zmiennej przechowującej zapas jedzenia i jego zużywania podczas Ticka.	Krok 3
5️⃣	Ściany i niszczenie	Rozmieszczanie ścian, obsługa ich wytrzymałości oraz niszczenia.	Kroki 2 i 4
6️⃣	Wyjście i detekcja pól	Implementacja Exit Cell oraz wykrywania pól specjalnych.	Kroki 2 i 4
7️⃣	GameManager i pętla gry	Centralne zarządzanie poziomami, przejściami i warunkiem Game Over.	Kroki 1–6
8️⃣	Przeciwnicy i walka	Dodanie przeciwników reagujących na Tick, systemu obrażeń i eliminacji wrogów.	Kroki 3 i 7
📌 Kolejność realizacji projektu

Generator → Gracz → Tick → Jedzenie → Ściany → Wyjście → GameManager → Przeciwnicy

Taka kolejność pozwala budować projekt stopniowo, unikając implementowania mechanik, które wymagają jeszcze nieistniejących systemów.

🏗️ 4. Schemat architektury i przepływu danych

Centralnym elementem spajającym wszystkie moduły jest klasa GameManager, która kontroluje cykl życia poziomu oraz synchronizuje tury pomiędzy graczem, otoczeniem i przeciwnikami.

🔄 Przepływ rozgrywki

1. 🌍 Inicjalizacja poziomu

GameManager uruchamia generator planszy, rozmieszcza ściany, jedzenie, wyjście oraz przeciwników, a następnie ustawia postać gracza.

2. 🎮 Oczekiwanie na ruch (Input)

Gra wstrzymuje symulację do momentu wciśnięcia przez gracza klawisza kierunku.

3. ⚔️ Wykonanie akcji i Tick

Gracz wykonuje akcję, która może obejmować:

Przemieszczenie się na wolne pole.
Zebranie jedzenia.
Uderzenie w ścianę.
Atak przeciwnika.

Jednocześnie z zapasów gracza odejmowana jest 1 jednostka jedzenia.

4. 👾 Tura przeciwników

Po wykonaniu akcji przez gracza wszyscy aktywni przeciwnicy wykonują swoje ruchy w ramach tego samego Ticka.

5. 🔍 Weryfikacja stanu gry

GameManager sprawdza aktualny stan rozgrywki:

🚪 Czy gracz dotarł do Exit Cell? Jeśli tak, generowany jest kolejny poziom.
💀 Czy zapas jedzenia spadł do 0? Jeśli tak, następuje Game Over.
🔄 Jeśli żaden z warunków końcowych nie został spełniony, gra oczekuje na kolejną akcję gracza.
📊 Uproszczony schemat przepływu
text
        🎮 START GRY
             |
             v
    🌍 GENEROWANIE MAPY
             |
             v
     ⌨️ OCZEKIWANIE NA RUCH
             |
             v
      ⚔️ AKCJA GRACZA
             |
             v
      🍖 ODJĘCIE JEDZENIA
             |
             v
      👾 RUCH PRZECIWNIKÓW
             |
             v
      🔍 SPRAWDZENIE STANU
             |
       +-----+------+
       |            |
       v            v
   🍖 JEDZENIE     🚪 WYJŚCIE
      = 0?          ZDOBYTE?
       |            |
      TAK           TAK
       |            |
       v            v
   💀 GAME OVER  🌍 NOWY POZIOM
                    |
                    v
             ⌨️ OCZEKIWANIE
                NA RUCH

🏁 Podsumowanie projektu

Projekt zakłada stworzenie turowej gry roguelike 2D, w której kluczowe znaczenie mają:

🎲 Proceduralne generowanie poziomów.
⏳ Strategiczne zarządzanie turami.
🍖 Kontrola zasobów i przetrwanie.
⚔️ Walka z przeciwnikami.
🧱 Interakcja z otoczeniem.
🚪 Eksploracja i przechodzenie kolejnych poziomów.

Głównym celem projektu jest stworzenie gry, która łączy prostotę sterowania z wymagającymi decyzjami strategicznymi, gdzie każda wykonana akcja ma znaczenie.

📚 Dokumentacja projektowa (GDD) | 🎮 Procedural Roguelike 2D
