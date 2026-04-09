using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrackingSack.Core.Enums;

namespace TrackingSack.Core.Models;
/// <summary>
/// Represents a single tracking event/update for a shipment.
/// A shipment will have many tracking events over its lifetime.
/// </summary>
public class TrackingEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // ─── Foreign Key ─────────────────────────────────────────────
    public Guid ShipmentId { get; set; }
    public Shipment? Shipment { get; set; }

    // ─── Event Details ────────────────────────────────────────────
    public DateTime EventDateTime { get; set; }
    public ShipmentStatus Status { get; set; }

    /// <summary>
    /// Human readable description from the carrier 
    /// e.g. "Package arrived at FedEx facility"
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// City or facility name where event occurred.
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// ISO 3166-1 alpha-2 country code where event occurred.
    /// Critical for international shipment tracking.
    /// </summary>
    public string? CountryCode { get; set; }
}
