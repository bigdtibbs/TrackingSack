using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingSack.Core.DTOs;

/// <summary>
/// Lightweight tracking event for display in shipment history.
/// </summary>
public class TrackingEventDto
{
    public Guid Id { get; set; }
    public DateTime EventDateTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? CountryCode { get; set; }
}
