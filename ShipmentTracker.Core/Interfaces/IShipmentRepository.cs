using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingSack.Core.Interfaces;

/// <summary>
/// Contract for all shipment data access operations.
/// The actual database implementation lives in TrackingSack.Infrastructure.
/// Core never knows HOW data is stored — just WHAT operations are available.
/// </summary>
public interface IShipmentRepository
{
    /// <summary>
    /// Gets a single shipment by its internal database ID.
    /// </summary>
    Task<Shipment?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a shipment by its carrier tracking number.
    /// </summary>
    Task<Shipment?> GetByTrackingNumberAsync(
        string trackingNumber,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a shipment by internal Sales Order Number.
    /// </summary>
    Task<Shipment?> GetBySalesOrderNumberAsync(
        string salesOrderNumber,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a shipment by Purchase Order Number.
    /// </summary>
    Task<Shipment?> GetByPurchaseOrderNumberAsync(
        string purchaseOrderNumber,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all shipments — used for dashboard display.
    /// </summary>
    Task<IEnumerable<Shipment>> GetAllAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all active shipments that need polling.
    /// Excludes Delivered shipments to avoid unnecessary API calls.
    /// </summary>
    Task<IEnumerable<Shipment>> GetActiveShipmentsAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all shipments filtered by direction.
    /// </summary>
    Task<IEnumerable<Shipment>> GetByDirectionAsync(
        ShipmentDirection direction,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all shipments currently showing Exception status.
    /// Critical for dashboard alerting.
    /// </summary>
    Task<IEnumerable<Shipment>> GetExceptionsAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new shipment to the database.
    /// </summary>
    Task<Shipment> AddAsync(
        Shipment shipment,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing shipment record.
    /// Called by polling service when new tracking data arrives.
    /// </summary>
    Task UpdateAsync(
        Shipment shipment,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a shipment from the database.
    /// </summary>
    Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
