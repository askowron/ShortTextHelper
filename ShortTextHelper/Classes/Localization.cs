using System;
using System.Globalization;

namespace ShortTextHelper.Classes
{
    /// <summary>
    /// UI language selection. Texts live in <see cref="Strings"/>.
    /// </summary>
    static class Localization
    {
        /// <summary>
        /// Supported languages; the order matches the arguments of Strings.Pick()
        /// </summary>
        public static readonly string[] Supported = { "en", "pl", "de", "es", "it" };

        private static readonly string[] NativeNames = { "English", "Polski", "Deutsch", "Español", "Italiano" };

        public static string Current { get; private set; } = Detect();

        internal static int CurrentIndex { get; private set; } = Array.IndexOf(Supported, Detect());

        /// <summary>
        /// Windows display language if supported, otherwise English.
        /// Environment variable SHORTTEXTHELPER_LANG (en|pl|de|es|it) overrides it for testing.
        /// </summary>
        public static string Detect()
        {
            string code = Environment.GetEnvironmentVariable("SHORTTEXTHELPER_LANG");
            if (string.IsNullOrEmpty(code))
                code = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            return Array.IndexOf(Supported, code) >= 0 ? code : "en";
        }

        public static void SetLanguage(string code)
        {
            int index = Array.IndexOf(Supported, (code ?? "").ToLowerInvariant());
            if (index < 0) index = 0;
            CurrentIndex = index;
            Current = Supported[index];
        }

        public static string NativeName(string code)
        {
            int index = Array.IndexOf(Supported, code);
            return index >= 0 ? NativeNames[index] : code;
        }
    }

    /// <summary>
    /// All user-visible texts. Arguments of Pick(): en, pl, de, es, it.
    /// </summary>
    static class Strings
    {
        private static string Pick(params string[] texts)
        {
            int index = Localization.CurrentIndex;
            return index >= 0 && index < texts.Length ? texts[index] : texts[0];
        }

        // Main window
        public static string New => Pick("New", "Nowy", "Neu", "Nuevo", "Nuovo");
        public static string Edit => Pick("Edit", "Edytuj", "Bearbeiten", "Editar", "Modifica");
        public static string Delete => Pick("Delete", "Usuń", "Löschen", "Eliminar", "Elimina");
        public static string Search => Pick("Search", "Szukaj", "Suchen", "Buscar", "Cerca");
        public static string SearchPlaceholder => Pick("Search snippets", "Szukaj fragmentów", "Textbausteine suchen", "Buscar fragmentos", "Cerca frammenti");
        public static string ClearSearch => Pick("Clear search", "Wyczyść wyszukiwanie", "Suche löschen", "Borrar búsqueda", "Cancella ricerca");
        public static string Language => Pick("Language", "Język", "Sprache", "Idioma", "Lingua");
        public static string ColumnTitle => Pick("Title", "Tytuł", "Titel", "Título", "Titolo");
        public static string ColumnText => Pick("Text", "Tekst", "Text", "Texto", "Testo");
        public static string ColumnUsages => Pick("Usages", "Użycia", "Nutzung", "Usos", "Utilizzi");
        public static string Copy => Pick("Copy", "Kopiuj", "Kopieren", "Copiar", "Copia");
        public static string EmptyNoItems => Pick(
            "No snippets yet. Click New to add your first one.",
            "Brak fragmentów. Kliknij Nowy, aby dodać pierwszy.",
            "Noch keine Textbausteine. Klicken Sie auf Neu, um den ersten hinzuzufügen.",
            "Aún no hay fragmentos. Haz clic en Nuevo para añadir el primero.",
            "Nessun frammento. Fai clic su Nuovo per aggiungere il primo.");
        public static string EmptyNoMatch => Pick(
            "No snippets match your search.",
            "Żaden fragment nie pasuje do wyszukiwania.",
            "Keine Textbausteine entsprechen Ihrer Suche.",
            "Ningún fragmento coincide con la búsqueda.",
            "Nessun frammento corrisponde alla ricerca.");
        public static string ResetUsagesQuestion => Pick(
            "Do you want to reset usages counter?",
            "Czy wyzerować licznik użyć?",
            "Möchten Sie den Nutzungszähler zurücksetzen?",
            "¿Desea restablecer el contador de usos?",
            "Azzerare il contatore di utilizzi?");
        public static string ResetUsagesCaption => Pick("Reset usages", "Zerowanie licznika", "Zähler zurücksetzen", "Restablecer contador", "Azzera contatore");
        public static string ErrorCaption => Pick("Error", "Błąd", "Fehler", "Error", "Errore");

        // Tray icon menu
        public static string TrayShow => Pick("Show", "Pokaż", "Anzeigen", "Mostrar", "Mostra");
        public static string TrayHide => Pick("Hide", "Ukryj", "Ausblenden", "Ocultar", "Nascondi");
        public static string TrayExit => Pick("Exit", "Zamknij", "Beenden", "Salir", "Esci");

        // Options window
        public static string Options => Pick("Options", "Opcje", "Optionen", "Opciones", "Opzioni");
        public static string Theme => Pick("Theme", "Motyw", "Design", "Tema", "Tema");
        public static string AutomaticWindows => Pick("Automatic (as Windows)", "Automatycznie (jak Windows)", "Automatisch (wie Windows)", "Automático (como Windows)", "Automatico (come Windows)");
        public static string ThemeLight => Pick("Light", "Jasny", "Hell", "Claro", "Chiaro");
        public static string ThemeDark => Pick("Dark", "Ciemny", "Dunkel", "Oscuro", "Scuro");
        public static string StartWithWindows => Pick("Start with Windows", "Uruchamiaj razem z Windows", "Mit Windows starten", "Iniciar con Windows", "Avvia con Windows");
        public static string StartMaximized => Pick("Start maximized", "Uruchamiaj zmaksymalizowany", "Maximiert starten", "Iniciar maximizado", "Avvia ingrandito");
        public static string StartMaximizedHint => Pick(
            "Otherwise the app starts hidden in the system tray.",
            "W przeciwnym razie aplikacja startuje schowana w zasobniku.",
            "Andernfalls startet die Anwendung ausgeblendet im Infobereich.",
            "De lo contrario, la aplicación se inicia oculta en la bandeja del sistema.",
            "Altrimenti l'applicazione si avvia nascosta nell'area di notifica.");
        public static string AutostartAllUsers => Pick(
            "Start with Windows was turned on for all users by the installer. To turn it off, run the installer again and clear \"Start with Windows\".",
            "Uruchamianie razem z Windows zostało włączone przez instalator dla wszystkich użytkowników. Aby je wyłączyć, uruchom instalator ponownie i odznacz „Uruchamiaj razem z Windows”.",
            "„Mit Windows starten“ wurde vom Installationsprogramm für alle Benutzer aktiviert. Um es zu deaktivieren, führen Sie das Installationsprogramm erneut aus und deaktivieren Sie „Mit Windows starten“.",
            "El instalador activó «Iniciar con Windows» para todos los usuarios. Para desactivarlo, ejecute de nuevo el instalador y desmarque «Iniciar con Windows».",
            "Il programma di installazione ha attivato «Avvia con Windows» per tutti gli utenti. Per disattivarlo, esegui di nuovo l'installazione e deseleziona «Avvia con Windows».");

        // Edit window
        public static string NewItemTitle => Pick("New snippet", "Nowy fragment", "Neuer Textbaustein", "Nuevo fragmento", "Nuovo frammento");
        public static string EditItemTitle => Pick("Edit snippet", "Edycja fragmentu", "Textbaustein bearbeiten", "Editar fragmento", "Modifica frammento");
        public static string Cancel => Pick("Cancel", "Anuluj", "Abbrechen", "Cancelar", "Annulla");
        public static string DiscardQuestion => Pick(
            "Do you want to discard changes?",
            "Czy odrzucić zmiany?",
            "Möchten Sie die Änderungen verwerfen?",
            "¿Desea descartar los cambios?",
            "Scartare le modifiche?");
        public static string DiscardCaption => Pick("Discard changes?", "Odrzucić zmiany?", "Änderungen verwerfen?", "¿Descartar cambios?", "Scartare le modifiche?");

        // Storage
        public static string CannotSaveData => Pick(
            "Cannot save program data! '{0}'",
            "Nie można zapisać danych programu! '{0}'",
            "Programmdaten können nicht gespeichert werden! '{0}'",
            "¡No se pueden guardar los datos del programa! '{0}'",
            "Impossibile salvare i dati del programma! '{0}'");
    }
}
