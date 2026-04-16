using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingSack.Core.Interfaces;

/// <summary>
/// Contract that ALL carrier integrations must implement.
/// FedEx, UPS, DHL all implement this same interface.
/// This allows the polling service to treat all carriers
/// identically regardless of their underlying API differences.
/// </summary>
public interface ICarrierService
{
    /// <summary>
    /// Returns the name of the carrier e.g. "FedEx", "UPS"
    /// </summary>
    string CarrierName { get; }

    /// <summary>
    /// Fetches the latest tracking data for a single tracking number.
    /// </summary>
    /// <param name="trackingNumber">The carrier tracking number</param>
    /// <param name="cancellationToken">Cancellation token for async operations</param>
    /// <returns>Updated Shipment or null if not found</returns>
    Task<Shipment?> GetShipmentAsync(
        string trackingNumber,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches tracking data for multiple tracking numbers in one call.
    /// FedEx allows up to 30 tracking numbers per request.
    /// </summary>
    /// <param name="trackingNumbers">List of tracking numbers to poll</param>
    /// <param name="cancellationToken">Cancellation token for async operations</param>
    /// <returns>List of updated Shipments</returns>
    Task<IEnumerable<Shipment>> GetShipmentsAsync(
        IEnumerable<string> trackingNumbers,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Tests the carrier API connection using stored credentials.
    /// Used by the Settings page to verify credentials are valid.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for async operations</param>
    /// <returns>True if connection successful, False otherwise</returns>
    Task<bool> TestConnectionAsync(
        CancellationToken cancellationToken = default);
}
