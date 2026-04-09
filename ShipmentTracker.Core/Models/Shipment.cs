using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TrackingSack.Core.Enums;

namespace TrackingSack.Core.Models;
/// <summary>
/// Represents a single shipment across any carrier.
/// This is the central model of the entire TrackingSack application.
/// </summary>
public class Shipment
{
    // ─── Identity ────────────────────────────────────────────────
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// The carrier's tracking number e.g. FedEx tracking number.
    /// </summary>
    public string TrackingNumber { get; set; } = string.Empty;

    /// <summary>
    /// Internal Sales Order Number — 8 digits, currently starts with 2.
    /// Stored as string to accommodate future prefix changes.
    /// </summary>
    public string? SalesOrderNumber { get; set; }

    /// <summary>
    /// Purchase Order Number — 8 digits, starts with 7.
    /// Not always present, especially on imports.
    /// </summary>
    public string? PurchaseOrderNumber { get; set; }

    // ─── Carrier ─────────────────────────────────────────────────
    public Guid CarrierId { get; set; }
    public Carrier? Carrier { get; set; }

    // ─── Direction & Status ───────────────────────────────────────
    public ShipmentDirection Direction { get; set; }
    public ShipmentStatus Status { get; set; } = ShipmentStatus.Unknown;

    // ─── Dates ───────────────────────────────────────────────────
    public DateTime? ShipDate { get; set; }
    public DateTime? EstimatedDelivery { get; set; }
    public DateTime? ActualDelivery { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ─── International ───────────────────────────────────────────
    /// <summary>
    /// ISO 3166-1 alpha-2 country code e.g. "US", "DE", "JP"
    /// </summary>
    public string? OriginCountry { get; set; }

    /// <summary>
    /// ISO 3166-1 alpha-2 country code e.g. "US", "DE", "JP"
    /// </summary>
    public string? DestinationCountry { get; set; }

    // ─── Dangerous Goods ─────────────────────────────────────────
    public bool IsDangerousGoods { get; set; } = false;

    /// <summary>
    /// UN hazardous materials number — format: UN followed by 4 digits e.g. UN1234.
    /// Only populated when IsDangerousGoods is true.
    /// </summary>
    public string? UNNumber { get; set; }

    // ─── Exceptions ───────────────────────────────────────────────
    /// <summary>
    /// True when shipment is held at customs.
    /// Displayed as a single Exception status on dashboard.
    /// </summary>
    public bool IsCustomsException { get; set; } = false;

    // ─── Navigation ───────────────────────────────────────────────
    /// <summary>
    /// Full history of tracking events for this shipment.
    /// </summary>
    public ICollection<TrackingEvent> TrackingEvents { get; set; }
        = new List<TrackingEvent>();
}
