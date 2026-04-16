using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingSack.Core.DTOs;

/// <summary>
/// Used by the Settings page to display AND update carrier configuration.
/// 
/// IMPORTANT: ClientSecret is write-only from the UI perspective.
/// We NEVER send the actual stored secret back to the browser.
/// If ClientSecret is null or empty on save, we keep the existing secret.
/// </summary>
public class CarrierSettingsDto
{
    public Guid CarrierId { get; set; }
    public string CarrierName { get; set; } = string.Empty;
    public string ApiBaseUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    // ─── Credentials ─────────────────────────────────────────────
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    /// Write-only! Never populated when reading settings.
    /// Only used when saving NEW or UPDATED credentials.
    /// </summary>
    public string? ClientSecret { get; set; }

    public string AccountNumber { get; set; } = string.Empty;

    // ─── Status ───────────────────────────────────────────────────
    public DateTime? LastPolled { get; set; }
    public bool ConnectionTested { get; set; }
    public bool ConnectionSuccessful { get; set; }
}
