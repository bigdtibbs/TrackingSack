using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingSack.Core.Models;

/// <summary>
/// Represents a shipping carrier such as FedEx, UPS, or DHL.
/// Each carrier has its own API settings stored in CarrierSettings.
/// </summary>
public class Carrier
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Base URL for the carrier's API.
    /// e.g. "https://apis.fedex.com"
    /// </summary>
    public string ApiBaseUrl { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ─── Navigation ───────────────────────────────────────────────
    public CarrierSettings? Settings { get; set; }
    public ICollection<Shipment> Shipments { get; set; }
        = new List<Shipment>();
}
