using System.Text;
using BOAudit.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BOAudit.Pages;

/// <summary>Ouvre un document BO dans un nouvel onglet : logon BO puis rendu des pages raylight
/// (/biprws/raylight/v1/documents/{cuid}/pages?mode=normal).</summary>
public sealed class DocumentModel : PageModel
{
    private readonly IBoPlatformClient _bo;
    private readonly ILogger<DocumentModel> _logger;

    public DocumentModel(IBoPlatformClient bo, ILogger<DocumentModel> logger)
    {
        _bo = bo;
        _logger = logger;
    }

    public async Task<IActionResult> OnGetAsync( int? id)
    {
        string? token = null;
        try
        {
            token = await _bo.LogonAsync();
            var pages = await _bo.GetDocumentPagesAsync(token, id);
            if (pages == null)
            {
                _logger.LogWarning("Document (ID {Id}) introuvable via raylight", id);
                return Content("Document introuvable sur la plateforme BO (ID " + id + ").", "text/plain", Encoding.UTF8);
            }
            return File(pages.Value.Content, pages.Value.ContentType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur d'ouverture du document (ID {Id})", id);
            return Content("Erreur lors de l'ouverture du document : " + ex.Message, "text/plain", Encoding.UTF8);
        }
        finally
        {
            if (token != null) await _bo.LogoffAsync(token);
        }
    }
}
