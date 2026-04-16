using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingSack.Core.DTOs;

/// <summary>
/// Lightweight shipment data for dashboard display.
/// Contains ONLY what the UI needs — no navigation properties
/// or sensitive carrier credential data.
/// </summary>
public class ShipmentDto
{
    public Guid Id { get; set; }

    // ─── Reference Numbers ────────────────────────────────────────
    public string TrackingNumber { get; set; } = string.Empty;
    public string? SalesOrderNumber { get; set; }
    public string? PurchaseOrderNumber { get; set; }

    // ─── Carrier ──────────────────────────────────────────────────
    public string CarrierName { get; set; } = string.Empty;

    // ─── Status & Direction ───────────────────────────────────────
    public string Direction { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;

    // ─── Dates ───────────────────────────────────────────────────
    public DateTime? ShipDate { get; set; }
    public DateTime? EstimatedDelivery { get; set; }
    public DateTime? ActualDelivery { get; set; }
    public DateTime LastUpdated { get; set; }

    // ─── International ───────────────────────────────────────────
    public string? OriginCountry { get; set; }
    public string? DestinationCountry { get; set; }

    // ─── Flags ───────────────────────────────────────────────────
    public bool IsDangerousGoods { get; set; }
    public string? UNNumber { get; set; }
    public bool IsCustomsException { get; set; }

    // ─── Tracking History ────────────────────────────────────────
    public List<TrackingEventDto> TrackingEvents { get; set; }
        = new List<TrackingEventDto>();
}
