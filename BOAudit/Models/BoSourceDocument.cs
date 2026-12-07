namespace BOAudit.Models;

/// <summary>Document inclus dans une publication (SI_PUBLICATION_DOCUMENTS), résolu par l'infostore.</summary>
public sealed class BoSourceDocument
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Cuid { get; set; }

    /// <summary>Lien OpenDocument (visualisation du document dans BO launchpad).</summary>
    public string? OpenDocumentLink { get; set; }
}
