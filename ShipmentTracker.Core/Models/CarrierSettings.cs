using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingSack.Core.Models;

/// <summary>
/// Stores API credentials for a carrier.
/// Credentials are stored encrypted in the database.
/// NEVER log or expose these values.
/// </summary>
public class CarrierSettings
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // ─── Foreign Key ─────────────────────────────────────────────
    public Guid CarrierId { get; set; }
    public Carrier? Carrier { get; set; }

    // ─── Credentials ─────────────────────────────────────────────
    /// <summary>
    /// API Client ID / API Key — stored encrypted.
    /// </summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    /// API Client Secret — stored encrypted.
    /// TREAT THIS LIKE A PASSWORD.
    /// </summary>
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>
    /// Carrier account number.
    /// </summary>
    public string AccountNumber { get; set; } = string.Empty;

    // ─── Token Management ─────────────────────────────────────────
    /// <summary>
    /// Cached OAuth access token — refreshed automatically.
    /// </summary>
    public string? AccessToken { get; set; }

    /// <summary>
    /// When the current OAuth token expires.
    /// Token is refreshed automatically before expiry.
    /// </summary>
    public DateTime? TokenExpiry { get; set; }

    // ─── Polling ──────────────────────────────────────────────────
    /// <summary>
    /// Timestamp of last successful API poll.
    /// </summary>
    public DateTime? LastPolled { get; set; }
}
