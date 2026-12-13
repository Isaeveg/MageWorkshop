# Pracownia alchemika

Gra VR na gogle HTC Vive i Meta Quest 3 (Unity 6, XR Interaction Toolkit, OpenXR). Gracz prowadzi pracownię alchemiczną w wozie na rynku i warzy mikstury na zamówienie klientów.

## Uruchomienie

1. Otwórz projekt w Unity 6000.0.85f1.
2. Otwórz scenę `Assets/MageWorkshop/Scenes/Workshop.unity`.
3. Naciśnij Play (bez gogli włącza się symulator).

### Meta Quest 3

1. W Unity Hub doinstaluj moduł Android Build Support (z OpenJDK i Android SDK & NDK Tools).
2. Włącz w goglach tryb dewelopera i podłącz je kablem USB-C, zezwól na debugowanie USB.
3. W Unity: **Mage Workshop -> Ustaw build na Meta Quest 3**.
4. **File -> Build And Run**.

## Rozgrywka

Klient podchodzi do lady i mówi, jakiej mikstury potrzebuje. Gracz sprawdza skład w księdze receptur, przygotowuje składniki (tłucze korzeń mandragory w moździerzu, kroi zioła nożem na desce), wrzuca je do kotła, nalewa płyny i miesza chochlą. Gotową miksturę nabiera fiolką, zatyka korkiem i podaje klientowi. Poprawna mikstura daje złoto i reputację, błędna — spadek reputacji, zły krok — wybuch kotła. Każdy dzień ma więcej klientów, krótszy czas cierpliwości i trudniejsze receptury. Pierwsza gra zaczyna się od samouczka.

## Sterowanie

| Akcja | Meta Quest 3 | HTC Vive | Symulator |
| --- | --- | --- | --- |
| Chwycenie / puszczenie przedmiotu | grip | grip | G |
| Oddalenie / przybliżenie trzymanego przedmiotu | drążek w górę / w dół | touchpad w górę / w dół | I / K |
| Przewracanie stron księgi | drążek w lewo / w prawo | touchpad w lewo / w prawo | J / L |
| Przyciski menu (promieniem) | spust | spust | T |
| Pauza | przycisk menu (lewy kontroler) | przycisk menu | Esc lub M |

## Struktura

Wszystkie pliki projektu są w `Assets/MageWorkshop`: `Scenes` — scena, `Scripts` — kod, `Data` — składniki i receptury, `Audio` — dźwięki i muzyka, `Prefabs` — klient, `Materials` i `Meshes` — materiały i modele.

| Plik | Opis |
| --- | --- |
| `Scripts/Brewing/Cauldron.cs` | Kocioł: rejestrowanie składników, płynów i mieszania chochlą, poziom i kolor cieczy, ocena receptury, wybuch |
| `Scripts/Brewing/CauldronFx.cs` | Bąbelki i para w kolorze cieczy, dźwięki kotła, licznik obrotów chochli i ich kierunku |
| `Scripts/Brewing/Recipe.cs` | Receptura (ScriptableObject) i jej sprawdzanie |
| `Scripts/Brewing/BrewAction.cs` | Pojedyncza czynność zarejestrowana przez kocioł |
| `Scripts/Brewing/IngredientDefinition.cs` | Rodzaj składnika (stały lub płynny) |
| `Scripts/Interaction/Ingredient.cs` | Składnik, który można wrzucić do kotła |
| `Scripts/Interaction/Preparable.cs` | Składnik do utłuczenia w moździerzu albo pokrojenia na desce |
| `Scripts/Interaction/PrepTool.cs` | Tłuczek i nóż |
| `Scripts/Interaction/PrepStation.cs` | Moździerz i deska do krojenia |
| `Scripts/Interaction/LiquidSource.cs` | Nalewanie płynu przez przechylenie butelki |
| `Scripts/Interaction/Ladle.cs` | Chochla do mieszania |
| `Scripts/Interaction/Vial.cs` | Fiolka: nabieranie mikstury z kotła, zatykanie korkiem, podanie klientowi |
| `Scripts/Interaction/Cork.cs` | Korek do fiolki |
| `Scripts/Interaction/RecipeBook.cs` | Księga receptur z przewracanymi stronami |
| `Scripts/Interaction/ReturnHome.cs` | Powrót upuszczonych przedmiotów na miejsce |
| `Scripts/Interaction/GrabDistanceControl.cs` | Przybliżanie i oddalanie trzymanego przedmiotu |
| `Scripts/Interaction/PlayerCollision.cs` | Kolizje gracza ze ścianami i meblami |
| `Scripts/Interaction/Haptics.cs` | Wibracje kontrolerów |
| `Scripts/Gameplay/GameManager.cs` | Klienci, dni, złoto, reputacja, poziom trudności, rekord |
| `Scripts/Gameplay/Customer.cs` | Klient: podejście do lady, zamówienie, pasek cierpliwości |
| `Scripts/Gameplay/Tutorial.cs` | Samouczek pierwszego zamówienia |
| `Scripts/Gameplay/GameMenu.cs` | Menu główne, pauza, podsumowanie dnia, wysokość stanowiska i głośność |
| `Scripts/Core/SimulatorBootstrap.cs` | Włączanie symulatora, gdy nie ma gogli |
| `Scripts/Core/LightFlicker.cs` | Migotanie ognia, latarni i świec |
| `Scripts/Editor/SceneSetup.cs` | Jednorazowe dodanie do sceny obiektów drugiego etapu (Mage Workshop -> Zbuduj scenę obrony) |
| `Scripts/Editor/QuestBuild.cs` | Ustawienia buildu na Meta Quest 3 |

Nowe składniki i receptury: prawy przycisk w oknie Project -\> **Create -\> Mage Workshop -\> Ingredient / Recipe**. Receptury dostępne w grze ustawia się w liście `recipes` obiektu Game Manager (kolejne dni odblokowują kolejne receptury).
