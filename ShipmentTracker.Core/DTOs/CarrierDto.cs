using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingSack.Core.DTOs;

/// <summary>
/// Carrier information for display purposes.
/// Safe to send to UI — contains NO credentials.
/// </summary>
public class CarrierDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime? LastPolled { get; set; }
}
