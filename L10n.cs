using System.Globalization;

/// <summary>
/// User-visible strings, in the README languages. The app follows the Windows display language and
/// falls back to English.
/// </summary>
sealed record L10n(
    string Connecting, string AudioOutput, string WhenConnected, string WhenDisconnected,
    string ChooseOutput, string Options, string AutoSwitch, string StartWithWindows, string UsageStats,
    string Install, string Updates, string Refresh, string Quit,
    string Paused, string Connected, string Disconnected, string WaitingForGG,
    string OutputUnavailable, string NoUpdate, string UpdateAvailable,
    string UpdateMissing, string UpdateDigestWrong, string UnexpectedGGAddress, string StreamerRequired,
    string SwitchNotConfirmed, string Headset, string NoHeadset, string Language, string Automatic)
{
    // Lazy: a static initializer here would run before the language tables below exist.
    static L10n? current;
    public static L10n Current => current ??= Pick(CultureInfo.CurrentUICulture);

    public static void Use(CultureInfo culture) => current = Pick(culture);

    /// <summary>Languages offered in the panel, each named in its own language. "" follows Windows.</summary>
    public static readonly (string Code, string Name)[] Choices = {
        ("en", "English"), ("fr", "Français"), ("es", "Español"), ("de", "Deutsch"),
        ("pt-BR", "Português"), ("zh-CN", "简体中文")
    };

    /// <summary>Applies the language saved in the settings, or the Windows one when it is empty.</summary>
    public static void Use(string code) =>
        current = Pick(code.Length == 0 ? CultureInfo.CurrentUICulture : new CultureInfo(code));

    static L10n Pick(CultureInfo culture) => culture.TwoLetterISOLanguageName switch {
        "fr" => Fr, "es" => Es, "de" => De, "pt" => PtBr, "zh" => ZhCn, _ => En
    };

    // Formats: Install and UpdateAvailable take the version tag as {0}.
    static readonly L10n En = new(
        "Connecting to GG…", "Audio output", "Headset connected", "Headset disconnected",
        "Choose an output", "Options", "Automatic switching", "Start with Windows", "Usage statistics",
        "Install {0}", "Updates", "Refresh", "Quit",
        "Paused", "Connected", "Disconnected", "Waiting for GG or Sonar",
        "Output unavailable", "No update available.", "Update {0} available",
        "The update file or its digest is missing.", "The update digest is wrong.",
        "Unexpected GG address", "Streamer mode required", "Switch not confirmed", "Headset", "No wireless headset found in GG", "Language", "Automatic (Windows)");

    static readonly L10n Fr = new(
        "Connexion à GG…", "Sortie audio", "Casque connecté", "Casque déconnecté",
        "Choisir une sortie", "Options", "Bascule automatique", "Démarrer avec Windows", "Statistiques d’utilisation",
        "Installer {0}", "Mises à jour", "Actualiser", "Quitter",
        "En pause", "Connecté", "Déconnecté", "En attente de GG ou Sonar",
        "Sortie indisponible", "Aucune mise à jour disponible.", "Mise à jour {0} disponible",
        "Le fichier de mise à jour ou son empreinte est absent.", "L’empreinte de la mise à jour est incorrecte.",
        "Adresse GG inattendue", "Mode Streamer requis", "Sortie non confirmée", "Casque", "Aucun casque sans fil trouvé dans GG", "Langue", "Automatique (Windows)");

    static readonly L10n Es = new(
        "Conectando con GG…", "Salida de audio", "Auriculares conectados", "Auriculares desconectados",
        "Elegir una salida", "Opciones", "Cambio automático", "Iniciar con Windows", "Estadísticas de uso",
        "Instalar {0}", "Actualizaciones", "Actualizar", "Salir",
        "En pausa", "Conectados", "Desconectados", "Esperando a GG o Sonar",
        "Salida no disponible", "No hay actualizaciones.", "Actualización {0} disponible",
        "Falta el archivo de actualización o su huella.", "La huella de la actualización no es válida.",
        "Dirección de GG inesperada", "Se requiere el modo Streamer", "Cambio no confirmado", "Auriculares", "No se encontraron auriculares inalámbricos en GG", "Idioma", "Automático (Windows)");

    static readonly L10n De = new(
        "Verbinde mit GG…", "Audioausgabe", "Headset verbunden", "Headset getrennt",
        "Ausgabe wählen", "Optionen", "Automatisch umschalten", "Mit Windows starten", "Nutzungsstatistiken",
        "{0} installieren", "Updates", "Aktualisieren", "Beenden",
        "Pausiert", "Verbunden", "Getrennt", "Warte auf GG oder Sonar",
        "Ausgabe nicht verfügbar", "Kein Update verfügbar.", "Update {0} verfügbar",
        "Die Update-Datei oder ihr Hash fehlt.", "Der Hash des Updates ist falsch.",
        "Unerwartete GG-Adresse", "Streamer-Modus erforderlich", "Umschalten nicht bestätigt", "Headset", "Kein kabelloses Headset in GG gefunden", "Sprache", "Automatisch (Windows)");

    static readonly L10n PtBr = new(
        "Conectando ao GG…", "Saída de áudio", "Headset conectado", "Headset desconectado",
        "Escolher uma saída", "Opções", "Troca automática", "Iniciar com o Windows", "Estatísticas de uso",
        "Instalar {0}", "Atualizações", "Atualizar", "Sair",
        "Pausado", "Conectado", "Desconectado", "Aguardando o GG ou o Sonar",
        "Saída indisponível", "Nenhuma atualização disponível.", "Atualização {0} disponível",
        "O arquivo de atualização ou o hash está ausente.", "O hash da atualização está incorreto.",
        "Endereço do GG inesperado", "Modo Streamer necessário", "Troca não confirmada", "Headset", "Nenhum headset sem fio encontrado no GG", "Idioma", "Automático (Windows)");

    static readonly L10n ZhCn = new(
        "正在连接 GG…", "音频输出", "耳机已连接", "耳机已断开",
        "选择输出", "选项", "自动切换", "随 Windows 启动", "使用统计",
        "安装 {0}", "检查更新", "刷新", "退出",
        "已暂停", "已连接", "已断开", "正在等待 GG 或 Sonar",
        "输出不可用", "没有可用的更新。", "有可用更新 {0}",
        "缺少更新文件或其校验值。", "更新的校验值不正确。",
        "GG 地址异常", "需要 Streamer 模式", "切换未确认", "耳机", "GG 中未找到无线耳机", "语言", "自动（Windows）");
}
