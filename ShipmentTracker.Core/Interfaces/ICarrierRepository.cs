using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingSack.Core.Interfaces;

/// <summary>
/// Contract for all carrier configuration data access.
/// Handles reading and writing carrier settings including
/// API credentials from the database.
/// </summary>
public interface ICarrierRepository
{
    /// <summary>
    /// Gets all carriers regardless of active status.
    /// Used by Settings page to display all configured carriers.
    /// </summary>
    Task<IEnumerable<Carrier>> GetAllAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets only active carriers.
    /// Used by polling service — inactive carriers are skipped.
    /// </summary>
    Task<IEnumerable<Carrier>> GetActiveCarriersAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a single carrier by its database ID.
    /// </summary>
    Task<Carrier?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a carrier by name e.g. "FedEx"
    /// </summary>
    Task<Carrier?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new carrier configuration.
    /// Called from Settings page when adding a new carrier.
    /// </summary>
    Task<Carrier> AddAsync(
        Carrier carrier,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates carrier configuration including API credentials.
    /// </summary>
    Task UpdateAsync(
        Carrier carrier,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the OAuth access token and expiry for a carrier.
    /// Called automatically when token is refreshed.
    /// </summary>
    Task UpdateTokenAsync(
        Guid carrierId,
        string accessToken,
        DateTime tokenExpiry,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Toggles a carrier active or inactive.
    /// </summary>
    Task SetActiveStatusAsync(
        Guid carrierId,
        bool isActive,
        CancellationToken cancellationToken = default);
}
