using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ReforgerHotasConfig
{
    public class Localization : INotifyPropertyChanged
    {
        private static Localization? _instance;
        public static Localization Instance => _instance ??= new Localization();

        private string _currentLanguage = "English";
        
        public string CurrentLanguage
        {
            get => _currentLanguage;
            set
            {
                if (_currentLanguage != value)
                {
                    _currentLanguage = value;
                    OnPropertyChanged(null); // Refresh all properties
                }
            }
        }

        public List<string> AvailableLanguages => new List<string> { "English", "Deutsch", "Polski" };

        private Dictionary<string, Dictionary<string, string>> _translations = new Dictionary<string, Dictionary<string, string>>
        {
            ["English"] = new Dictionary<string, string>
            {
                ["Title"] = "Reforger HOTAS Configurator (Native)",
                ["Subtitle"] = "Supports 128 Buttons & Full Axis Access",
                ["DownloadConfig"] = "💾 Save File",
                ["LoadConfig"] = "📂 Load Config File",
                ["RefreshDevices"] = "🔄 Refresh Devices",
                ["LiveMonitor"] = "Live Input Monitor",
                ["Axes"] = "Axes / POV",
                ["Buttons"] = "Buttons (0-127)",
                ["PovHats"] = "POV Hats",
                ["Actions"] = "Actions",
                ["BindInstruction"] = "Select an action below and press 'Bind', then move your joystick control.",
                ["ColAction"] = "Action",
                ["ColBinding"] = "Binding",
                ["ColControls"] = "Controls",
                ["BtnBind"] = "Bind",
                ["BtnClear"] = "Clear",
                ["StatusReady"] = "Ready",
                ["StatusScanning"] = "Scanning devices...",
                ["StatusFound"] = "Found {0} devices. Selected: {1}",
                ["StatusNoDevices"] = "No game controllers found.",
                ["StatusError"] = "Error: {0}",
                ["DetailsListening"] = "LISTENING... Press button for {0}",
                ["DetailsBound"] = "Bound to {0}",
                ["ErrorSelectDevice"] = "Please select a device first!",
                ["FileSaved"] = "Saved to {0}",
                ["FileLoaded"] = "Loaded configuration from {0}",
                ["ErrorLoad"] = "Error loading: {0}"
            },
            ["Deutsch"] = new Dictionary<string, string>
            {
                ["Title"] = "Reforger HOTAS Konfigurator (Nativ)",
                ["Subtitle"] = "Unterstützt 128 Tasten & volle Achsen",
                ["DownloadConfig"] = "💾 Konfiguration speichern",
                ["LoadConfig"] = "📂 Konfiguration laden",
                ["RefreshDevices"] = "🔄 Geräte aktualisieren",
                ["LiveMonitor"] = "Live Eingabe-Monitor",
                ["Axes"] = "Achsen / POV",
                ["Buttons"] = "Tasten (0-127)",
                ["PovHats"] = "Coolie-Hats (POV)",
                ["Actions"] = "Aktionen",
                ["BindInstruction"] = "Wähle eine Aktion und klicke 'Zuweisen', dann bewege den Joystick.",
                ["ColAction"] = "Aktion",
                ["ColBinding"] = "Belegung",
                ["ColControls"] = "Steuerung",
                ["BtnBind"] = "Zuweisen",
                ["BtnClear"] = "Löschen",
                ["StatusReady"] = "Bereit",
                ["StatusScanning"] = "Suche Geräte...",
                ["StatusFound"] = "{0} Geräte gefunden. Gewählt: {1}",
                ["StatusNoDevices"] = "Keine Controller gefunden.",
                ["StatusError"] = "Fehler: {0}",
                ["DetailsListening"] = "WARTE AUF EINGABE... Drücke Taste für {0}",
                ["DetailsBound"] = "Zugewiesen: {0}",
                ["ErrorSelectDevice"] = "Bitte zuerst ein Gerät auswählen!",
                ["FileSaved"] = "Gespeichert unter {0}",
                ["FileLoaded"] = "Konfiguration geladen von {0}",
                ["ErrorLoad"] = "Fehler beim Laden: {0}"
            },
            ["Polski"] = new Dictionary<string, string>
            {
                ["Title"] = "Reforger HOTAS Konfigurator (Natywny)",
                ["Subtitle"] = "Obsługa 128 przycisków i wszystkich osi",
                ["DownloadConfig"] = "💾 Zapisz plik",
                ["LoadConfig"] = "📂 Wczytaj plik konfiguracyjny",
                ["RefreshDevices"] = "🔄 Odśwież urządzenia",
                ["LiveMonitor"] = "Monitor wejścia na żywo",
                ["Axes"] = "Osie / POV",
                ["Buttons"] = "Przyciski (0-127)",
                ["PovHats"] = "Grzybki (POV)",
                ["Actions"] = "Akcje",
                ["BindInstruction"] = "Wybierz akcję poniżej i naciśnij 'Przypisz', a następnie porusz kontrolerem.",
                ["ColAction"] = "Akcja",
                ["ColBinding"] = "Przypisanie",
                ["ColControls"] = "Sterowanie",
                ["BtnBind"] = "Przypisz",
                ["BtnClear"] = "Wyczyść",
                ["StatusReady"] = "Gotowy",
                ["StatusScanning"] = "Skanowanie urządzeń...",
                ["StatusFound"] = "Znaleziono {0} urządzeń. Wybrano: {1}",
                ["StatusNoDevices"] = "Nie znaleziono kontrolerów gier.",
                ["StatusError"] = "Błąd: {0}",
                ["DetailsListening"] = "NASŁUCHIWANIE... Naciśnij przycisk dla {0}",
                ["DetailsBound"] = "Przypisano do {0}",
                ["ErrorSelectDevice"] = "Najpierw wybierz urządzenie!",
                ["FileSaved"] = "Zapisano w {0}",
                ["FileLoaded"] = "Wczytano konfigurację z {0}",
                ["ErrorLoad"] = "Błąd wczytywania: {0}"
            }
        };

        // Action Data: Key = ActionName, Value = { "Lang" : { "Name", "Hint" } }
        private Dictionary<string, Dictionary<string, (string Name, string Hint)>> _actionData = new Dictionary<string, Dictionary<string, (string, string)>>
        {
            // Helicopter
            ["HelicopterCollectiveIncrease"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Collective Increase", "Increase altitude (raise collective)"),
                ["Deutsch"] = ("Kollektiv steigern", "Höhe gewinnen (Kollektiv hochziehen)"),
                ["Polski"] = ("Zwiększ skok ogólny", "Zwiększ wysokość (podnieś kolektzw)")
            },
            ["HelicopterCollectiveDecrease"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Collective Decrease", "Decrease altitude (lower collective)"),
                ["Deutsch"] = ("Kollektiv senken", "Höhe verringern (Kollektiv absenken)"),
                ["Polski"] = ("Zmniejsz skok ogólny", "Zmniejsz wysokość (obniż kolektzw)")
            },
            ["HelicopterAntiTorqueLeft"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Yaw Left", "Yaw left (left pedal)"),
                ["Deutsch"] = ("Gier nach links", "Nase nach links (linkes Pedal)"),
                ["Polski"] = ("Odchylenie w lewo", "Obrót w lewo (lewy pedał)")
            },
            ["HelicopterAntiTorqueRight"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Yaw Right", "Yaw right (right pedal)"),
                ["Deutsch"] = ("Gier nach rechts", "Nase nach rechts (rechtes Pedal)"),
                ["Polski"] = ("Odchylenie w prawo", "Obrót w prawo (prawy pedał)")
            },
            ["HelicopterCyclicForward"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Cyclic Forward", "Pitch nose down (move forward)"),
                ["Deutsch"] = ("Zyklisch Vorwärts", "Nase runter (vorwärts fliegen)"),
                ["Polski"] = ("Drążek do przodu", "Nos w dół (lot do przodu)")
            },
            ["HelicopterCyclicBack"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Cyclic Back", "Pitch nose up (slow down)"),
                ["Deutsch"] = ("Zyklisch Zurück", "Nase hoch (abbremsen)"),
                ["Polski"] = ("Drążek do tyłu", "Nos w górę (zwolnij)")
            },
            ["HelicopterCyclicLeft"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Cyclic Left", "Roll left (move sideways left)"),
                ["Deutsch"] = ("Zyklisch Links", "Roll links (seitwärts links)"),
                ["Polski"] = ("Drążek w lewo", "Przechył w lewo (lot w bok)")
            },
             ["HelicopterCyclicRight"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Cyclic Right", "Roll right (move sideways right)"),
                ["Deutsch"] = ("Zyklisch Rechts", "Roll rechts (seitwärts rechts)"),
                ["Polski"] = ("Drążek w prawo", "Przechył w prawo (lot w bok)")
            },
            ["HelicopterWheelBrake"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Wheel Brake", "Apply brakes (momentary)"),
                ["Deutsch"] = ("Radbremse", "Bremse betätigen (halten)"),
                ["Polski"] = ("Hamulec kół", "Hamuj (przytrzymaj)")
            },
            ["HelicopterWheelBrakePersistent"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Parking Brake", "Parking brake (toggle)"),
                ["Deutsch"] = ("Parkbremse", "Parkbremse (umschalten)"),
                ["Polski"] = ("Hamulec postojowy", "Hamulec ręczny (przełącz)")
            },
            ["HelicopterAutohoverToggle"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Auto-hover", "Auto-hover stabilization"),
                ["Deutsch"] = ("Auto-Schwebeflug", "Automatische Stabilisierung"),
                ["Polski"] = ("Auto-zawis", "Automatyczna stabilizacja zawisu")
            },
            ["HelicopterLightsTaxiToggle"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Taxi Lights", "Taxi lights (ground operations)"),
                ["Deutsch"] = ("Taxi-Lichter", "Lichter für Bodenoperationen"),
                ["Polski"] = ("Światła kołowania", "Światła do kołowania")
            },
            ["HelicopterLightsLandingToggle"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Landing Lights", "Landing lights (approach)"),
                ["Deutsch"] = ("Landelichter", "Lichter für den Landeanflug"),
                ["Polski"] = ("Światła lądowania", "Światła do lądowania")
            },
             ["HelicopterEngineStart"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Start Engine", "Start engine and rotors"),
                ["Deutsch"] = ("Motor Starten", "Triebwerk und Rotoren starten"),
                ["Polski"] = ("Uruchom silnik", "Włącz silnik i wirniki")
            },
            ["HelicopterEngineStop"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Stop Engine", "Stop engine and rotors"),
                ["Deutsch"] = ("Motor Stoppen", "Triebwerk und Rotoren stoppen"),
                ["Polski"] = ("Wyłącz silnik", "Zatrzymaj silnik i wirniki")
            },
            ["HelicopterFire"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Fire Heli Weapon", "Fire heli weapon"),
                ["Deutsch"] = ("Heli-Waffe abfeuern", "Helikopterbewaffnung abfeuern"),
                ["Polski"] = ("Strzał z helikoptera", "Strzał z broni śmigłowca")
            },
            ["CharacterFire"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Fire Weapon", "Fire primary weapon"),
                ["Deutsch"] = ("Feuern", "Primärwaffe abfeuern"),
                ["Polski"] = ("Strzał", "Strzał z broni głównej")
            },
             ["CharacterNextWeapon"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Next Weapon", "Switch to next weapon"),
                ["Deutsch"] = ("Nächste Waffe", "Zur nächsten Waffe wechseln"),
                ["Polski"] = ("Następna broń", "Przełącz na następną broń")
            },
            ["CharacterNextFireMode"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Fire Mode", "Change fire mode (single/burst/auto)"),
                ["Deutsch"] = ("Feuermodus", "Feuermodus wechseln"),
                ["Polski"] = ("Tryb ognia", "Zmień tryb ognia")
            },
            ["CharacterNextMuzzle"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Switch Muzzle", "Switch muzzle attachment or barrel"),
                ["Deutsch"] = ("Mündung wechseln", "Mündungsaufsatz oder Lauf wechseln"),
                ["Polski"] = ("Zmień wylot", "Przełącz nasadkę lub lufę")
            },
             ["TurretFire"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Turret Fire", "Fire turret weapon"),
                ["Deutsch"] = ("Turm Feuern", "Turmwaffe abfeuern"),
                ["Polski"] = ("Strzał z wieżyczki", "Strzał z broni pokładowej")
            },
             ["TurretReload"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Reload Turret", "Reload turret weapon"),
                ["Deutsch"] = ("Turm Nachladen", "Turmwaffe nachladen"),
                ["Polski"] = ("Przeładuj wieżyczkę", "Przeładuj broń pokładową")
            },
            ["TurretNextWeapon"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Cycle Turret Weapon", "Cycle turret weapons"),
                ["Deutsch"] = ("Turmwaffe wechseln", "Durch Turmwaffen schalten"),
                ["Polski"] = ("Zmień broń wieżyczki", "Przełącz broń pokładową")
            },
            ["TurretNextFireMode"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Turret Fire Mode", "Change turret fire mode"),
                ["Deutsch"] = ("Turm-Feuermodus", "Feuermodus des Turms wechseln"),
                ["Polski"] = ("Tryb ognia wieżyczki", "Zmień tryb ognia wieżyczki")
            },
            ["TurretADS"] = new Dictionary<string, (string, string)> {
                ["English"] = ("ADS (Toggle)", "Aim down sights (toggle)"),
                ["Deutsch"] = ("Zielen (Umschalten)", "Visieransicht umschalten"),
                ["Polski"] = ("Celowanie (Przełącz)", "Włącz/wyłącz przybliżenie")
            },
            ["TurretADSHold"] = new Dictionary<string, (string, string)> {
                ["English"] = ("ADS (Hold)", "Aim down sights (hold)"),
                ["Deutsch"] = ("Zielen (Halten)", "Visieransicht halten"),
                ["Polski"] = ("Celowanie (Przytrzymaj)", "Przytrzymaj przybliżenie")
            },
             ["TurretRotateLeft"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Turret Left", "Rotate turret left"),
                ["Deutsch"] = ("Turm Links", "Turm nach links drehen"),
                ["Polski"] = ("Obrót wieżyczki w lewo", "Obróć wieżyczkę w lewo")
            },
             ["TurretRotateRight"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Turret Right", "Rotate turret right"),
                ["Deutsch"] = ("Turm Rechts", "Turm nach rechts drehen"),
                ["Polski"] = ("Obrót wieżyczki w prawo", "Obróć wieżyczkę w prawo")
            },
            ["TurretAimUp"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Turret Up", "Elevate turret up"),
                ["Deutsch"] = ("Turm Hoch", "Turm nach oben richten"),
                ["Polski"] = ("Wieżyczka w górę", "Podnieś działo")
            },
            ["TurretAimDown"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Turret Down", "Depress turret down"),
                ["Deutsch"] = ("Turm Runter", "Turm nach unten richten"),
                ["Polski"] = ("Wieżyczka w dół", "Opuść działo")
            },
            ["TurretAimLeft"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Turret Aim Left", "Fine aim left"),
                ["Deutsch"] = ("Feinzielen Links", "Feinjustierung nach links"),
                ["Polski"] = ("Celowanie w lewo", "Precyzyjne celowanie w lewo")
            },
            ["TurretAimRight"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Turret Aim Right", "Fine aim right"),
                ["Deutsch"] = ("Feinzielen Rechts", "Feinjustierung nach rechts"),
                ["Polski"] = ("Celowanie w prawo", "Precyzyjne celowanie w prawo")
            },
            ["VehicleFire"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Vehicle Fire", "Fire vehicle weapon"),
                ["Deutsch"] = ("Fahrzeug Feuern", "Fahrzeugwaffe abfeuern"),
                ["Polski"] = ("Strzał z pojazdu", "Strzał z broni pojazdu")
            },
            ["WeaponToggleSightsIllumination"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Sights Illumination", "Toggle reticle illumination"),
                ["Deutsch"] = ("Absehenbeleuchtung", "Beleuchtung des Visiers umschalten"),
                ["Polski"] = ("Podświetlenie celownika", "Włącz podświetlenie siatki")
            },
            ["WeaponSwitchOptics"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Switch Optics", "Change zoom/magnification"),
                ["Deutsch"] = ("Optik wechseln", "Zoom/Vergrößerung ändern"),
                ["Polski"] = ("Przełącz celownik", "Zmień przybliżenie")
            },
            ["FocusToggle"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Focus Aim", "Toggle focused aim/scope"),
                ["Deutsch"] = ("Fokusieren", "Fokussiertes Zielen umschalten"),
                ["Polski"] = ("Skupienie", "Włącz tryb precyzyjny")
            },
            ["Freelook"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Free Look", "Hold to look around freely"),
                ["Deutsch"] = ("Freier Blick", "Halten um sich umzusehen"),
                ["Polski"] = ("Rozglądanie się", "Przytrzymaj by się rozejrzeć")
            },
             ["FreelookReset"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Reset View", "Reset view to center"),
                ["Deutsch"] = ("Blick zentrieren", "Ansicht zurücksetzen"),
                ["Polski"] = ("Reset widoku", "Wycentruj widok")
            },
            ["FreelookUp"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Look Up", "Look up"),
                ["Deutsch"] = ("Schau Hoch", "Nach oben schauen"),
                ["Polski"] = ("Spójrz w górę", "Patrz w górę")
            },
            ["FreelookDown"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Look Down", "Look down"),
                ["Deutsch"] = ("Schau Runter", "Nach unten schauen"),
                ["Polski"] = ("Spójrz w dół", "Patrz w dół")
            },
            ["FreelookLeft"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Look Left", "Look left"),
                ["Deutsch"] = ("Schau Links", "Nach links schauen"),
                ["Polski"] = ("Spójrz w lewo", "Patrz w lewo")
            },
            ["FreelookRight"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Look Right", "Look right"),
                ["Deutsch"] = ("Schau Rechts", "Nach rechts schauen"),
                ["Polski"] = ("Spójrz w prawo", "Patrz w prawo")
            },
            ["VONDirectToggle"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Voice Chat", "Toggle voice chat"),
                ["Deutsch"] = ("Sprachchat", "Sprachchat umschalten"),
                ["Polski"] = ("Czat głosowy", "Włącz czat głosowy")
            },
             ["VONChannel"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Radio Channel", "Hold to talk on radio"),
                ["Deutsch"] = ("Funkkanal", "Halten zum Funken"),
                ["Polski"] = ("Radio", "Przytrzymaj by nadać")
            },
            ["GadgetMap"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Map", "Open/close map"),
                ["Deutsch"] = ("Karte", "Karte öffnen/schließen"),
                ["Polski"] = ("Mapa", "Otwórz/zamknij mapę")
            },
             ["PerformAction"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Interact", "Context action (interact, reload)"),
                ["Deutsch"] = ("Interagieren", "Aktion (Benutzen, Nachladen)"),
                ["Polski"] = ("Interakcja", "Użyj (przeładuj, otwórz)")
            },
             ["SelectAction"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Select Action", "Cycle through available actions"),
                ["Deutsch"] = ("Aktion wählen", "Durch Aktionen schalten"),
                ["Polski"] = ("Wybierz akcję", "Przełącz dostępne akcje")
            },
            ["GetOut"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Get Out", "Exit vehicle safely"),
                ["Deutsch"] = ("Aussteigen", "Fahrzeug verlassen"),
                ["Polski"] = ("Wysiądź", "Opuść pojazd")
            },
             ["JumpOut"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Eject", "Emergency eject (dangerous!)"),
                ["Deutsch"] = ("Notausstieg", "Notausstieg (Gefährlich!)"),
                ["Polski"] = ("Ewakuacja", "Katapultowanie (niebezpieczne!)")
            },
            
            // WCS
             ["WCS_Armament_CycleWeapon"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Cycle Weapon (WCS)", "Cycle to next weapon"),
                ["Deutsch"] = ("Waffe wechseln (WCS)", "Nächste Waffe wählen"),
                ["Polski"] = ("Zmień broń (WCS)", "Następna broń")
            },
             ["WCS_Armament_DeployFlares"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Deploy Flares", "Deploy flares (countermeasure)"),
                ["Deutsch"] = ("Flares werfen", "Täuschkörper (Flares)"),
                ["Polski"] = ("Flary", "Wypuść flary")
            },
             ["WCS_Armament_DeployChaffs"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Deploy Chaff", "Deploy chaff (countermeasure)"),
                ["Deutsch"] = ("Chaff werfen", "Täuschkörper (Chaff)"),
                ["Polski"] = ("Chaff", "Wypuść chaff")
            },
             ["WCS_Armament_TurretStabilizationToggle"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Stabilization", "Toggle turret stabilization"),
                ["Deutsch"] = ("Stabilisierung", "Turmstabilisierung umschalten"),
                ["Polski"] = ("Stabilizacja", "Włącz stabilizację")
            },
             ["WCS_Armament_VehicleAim"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Vehicle Aim", "Vehicle aim mode"),
                ["Deutsch"] = ("Fahrzeug-Zielmodus", "Zielmodus umschalten"),
                ["Polski"] = ("Tryb celowania", "Tryb celowania pojazdu")
            },
             ["WCS_Armament_CycleWeaponFireMode"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Fire Mode", "Cycle weapon fire mode"),
                ["Deutsch"] = ("Feuermodus", "Feuermodus wechseln"),
                ["Polski"] = ("Tryb ognia", "Zmień tryb ognia")
            },
             ["WCS_Armament_ActivateLock"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Lock Target", "Activate weapon lock"),
                ["Deutsch"] = ("Ziel aufschalten", "Zielerfassung aktivieren"),
                ["Polski"] = ("Namierz cel", "Aktywuj namierzanie")
            },
             ["WCS_Armament_DeploySmoke"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Deploy Smoke", "Deploy smoke (countermeasure)"),
                ["Deutsch"] = ("Rauch", "Rauchwand auslösen"),
                ["Polski"] = ("Dym", "Wypuść dym")
            },
             ["WCS_Armament_RadarToggle"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Radar", "Toggle radar"),
                ["Deutsch"] = ("Radar", "Radar umschalten"),
                ["Polski"] = ("Radar", "Włącz radar")
            },
             ["WCS_Armament_FireContinuousSmokeDispenser"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Smoke Generator", "Fire continuous smoke dispenser"),
                ["Deutsch"] = ("Rauchgenerator", "Kontinuierlicher Rauchgenerator"),
                ["Polski"] = ("Generator dymu", "Ciągły generator dymu")
            },
            ["TurretWeaponNextRippleQuantity"] = new Dictionary<string, (string, string)> {
                ["English"] = ("Ripple Quantity (WCS)", "Cycle weapon ripple quantity"),
                ["Deutsch"] = ("Salvengröße (WCS)", "Anzahl der Schüsse pro Salve ändern"),
                ["Polski"] = ("Ilość w salwie (WCS)", "Zmień ilość strzałów w salwie")
            }
        };

        public (string Name, string Hint) GetActionInfo(string actionKey)
        {
            if (_actionData.ContainsKey(actionKey) && _actionData[actionKey].ContainsKey(_currentLanguage))
            {
                return _actionData[actionKey][_currentLanguage];
            }
            return (actionKey.Replace("WCS_Armament_", ""), ""); // Fallback
        }

        public string this[string key]
        {
            get
            {
                if (_translations.ContainsKey(_currentLanguage) && _translations[_currentLanguage].ContainsKey(key))
                {
                    return _translations[_currentLanguage][key];
                }
                return key; // Fallback
            }
        }
        
        // Helper for formatted strings
        public string Get(string key, params object[] args)
        {
            string format = this[key];
            return string.Format(format, args);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]")); // Trigger refresh indexer
        }
    }
}
