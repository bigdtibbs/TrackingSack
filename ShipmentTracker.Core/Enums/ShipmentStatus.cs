using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingSack.Core.Enums;

/// <summary>
/// Represents the current status of a shipment.
/// Ordered by operational priority — Exception surfaces first.
/// </summary>
public enum ShipmentStatus
{
    Unknown = 0,
    InTransit = 1,
    OutForDelivery = 2,
    Exception = 3,
    Delivered = 4
}
