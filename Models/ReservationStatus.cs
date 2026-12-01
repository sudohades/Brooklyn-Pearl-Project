namespace BrooklynPearlManagement.Models;

/// <summary>
/// Defines the lifecycle states a reservation can be in.
/// Cancelled and NoShow are terminal outcomes for the normal reservation lifecycle.
/// </summary>
public enum ReservationStatus
{
    Pending,
    Confirmed,
    CheckedIn,
    Seated,
    Completed,
    Cancelled,
    NoShow
}
