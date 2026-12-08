namespace BOAudit.Models;

/// <summary>Destination FTP d'une planification (SCHEDULING_INFO/SI_DESTINATIONS avec
/// SI_PROGID = CrystalEnterprise.Ftp) : serveur, port, identifiants et fichiers de sortie.
/// Le mot de passe est masqué par l'API REST (« ******** ») et n'est jamais disponible en clair.</summary>
public sealed class BoFtpDestination
{
    public string Server { get; set; } = string.Empty;
    public string Port { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;

    /// <summary>Mot de passe tel que renvoyé par l'API (masqué) ; sert uniquement à savoir s'il est défini.</summary>
    public string? Password { get; set; }

    /// <summary>Compte FTP optionnel (SI_ACCOUNT).</summary>
    public string Account { get; set; } = string.Empty;

    /// <summary>Chemin(s) de sortie sur le serveur FTP (SI_OUTPUT_FILES, ex. ./to_import.csv).</summary>
    public List<string> OutputFiles { get; set; } = new();

    /// <summary>Ajout automatique de l'extension du format au fichier de sortie (SI_ADD_FILE_EXTENSION).</summary>
    public bool AddFileExtension { get; set; }
}
