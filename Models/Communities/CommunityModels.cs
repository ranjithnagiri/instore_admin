using System.ComponentModel.DataAnnotations;

namespace InStoreAdminPortal.Models.Communities;

public class Community
{
    public long Id { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? Pincode { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public int? GeofenceRadiusM { get; set; }
    public string? LogoUrl { get; set; }
    public string? ContactPerson { get; set; }
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? MaintenanceOfficeDetails { get; set; }
    public string? Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateCommunityRequest
{
    [Required, StringLength(20), Display(Name = "Community Code")]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(150), Display(Name = "Community Name")]
    public string Name { get; set; } = string.Empty;

    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Pincode { get; set; }

    [Display(Name = "Latitude")]
    public double? Latitude { get; set; }

    [Display(Name = "Longitude")]
    public double? Longitude { get; set; }

    [Display(Name = "Geofence Radius (meters)")]
    public int? GeofenceRadiusM { get; set; }

    public string? ContactPerson { get; set; }
    public string? ContactNumber { get; set; }

    [EmailAddress]
    public string? Email { get; set; }
}

public class Block
{
    public long Id { get; set; }
    public long CommunityId { get; set; }
    public string? Name { get; set; }
    public string? BuildingName { get; set; }
    public int? Floors { get; set; }
    public int? FlatsCount { get; set; }
    public string? FlatNumberPattern { get; set; }
    public bool LiftAvailable { get; set; }
    public string? SecurityGateDetails { get; set; }
    public string? Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateBlockRequest
{
    [Required]
    public long CommunityId { get; set; }

    [Required, StringLength(100), Display(Name = "Block / Tower Name")]
    public string Name { get; set; } = string.Empty;

    public string? BuildingName { get; set; }
    public int? Floors { get; set; }

    [Display(Name = "Number of Flats")]
    public int? FlatsCount { get; set; }

    [Display(Name = "Lift Available")]
    public bool LiftAvailable { get; set; }
}

public class Flat
{
    public long Id { get; set; }
    public long BlockId { get; set; }
    public string? FlatNumber { get; set; }
    public int? FloorNumber { get; set; }
    public string? OccupancyStatus { get; set; }
    public string? OwnerName { get; set; }
    public string? OwnerContact { get; set; }
    public string? TenantName { get; set; }
    public string? TenantContact { get; set; }
    public int ResidentCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateFlatRequest
{
    [Required]
    public long BlockId { get; set; }

    [Required, StringLength(20), Display(Name = "Flat Number")]
    public string FlatNumber { get; set; } = string.Empty;

    [Display(Name = "Floor Number")]
    public int? FloorNumber { get; set; }

    [Display(Name = "Owner Name")]
    public string? OwnerName { get; set; }

    [Display(Name = "Owner Contact")]
    public string? OwnerContact { get; set; }
}
