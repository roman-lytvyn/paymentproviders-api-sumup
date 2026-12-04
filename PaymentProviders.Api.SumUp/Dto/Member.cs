namespace PaymentProviders.Api.SumUp.Dto;

using System;
using System.Collections.Generic;
using Newtonsoft.Json;

/// <summary>
/// A member is user within specific resource identified by resource id, resource type, and associated roles.
/// </summary>
public class Member
{
    /// <summary>
    /// Object attributes that modifiable only by SumUp applications.
    /// </summary>
    [JsonProperty("attributes")]
    public Dictionary<string, string>? Attributes { get; set; }
    
    /// <summary>
    /// Date and time when the merchant member was created.
    /// Example: "2023-01-20T15:16:17Z"
    /// </summary>
    [JsonProperty("created_at")]
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Unique identifier for the merchant member.
    /// Example: "mem_WZsm7QTPhVrompscmPhoGTXXcrd58fr9MOhP"
    /// </summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
    
    /// <summary>
    /// Pending invitation for membership.
    /// </summary>
    [JsonProperty("invite")]
    public Invite? Invite { get; set; }
    
    /// <summary>
    /// Set of user-defined key-value pairs attached to the object. Partial updates are not supported. When updating, always submit whole metadata.
    /// </summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }
    
    /// <summary>
    /// List of permissions assigned to the merchant member.
    /// Example: ["READ", "WRITE"]
    /// </summary>
    [JsonProperty("permissions")]
    public List<string>? Permissions { get; set; }
    
    /// <summary>
    /// List of roles assigned to the merchant member.
    /// Example: ["Admin", "Support"]
    /// </summary>
    [JsonProperty("roles")]
    public List<string>? Roles { get; set; }

    /// <summary>
    /// Current status of the merchant member.
    /// Example: "Active"
    /// </summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>
    /// Date and time when the merchant member was last updated.
    /// Example: "2023-01-20T15:16:17Z"
    /// </summary>
    [JsonProperty("updated_at")]
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// User information for the merchant member.
    /// </summary>
    [JsonProperty("user")]
    public User? User { get; set; }
}