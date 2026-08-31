using System.ComponentModel.DataAnnotations;

namespace InStoreAdminPortal.Models.StoreOps;

public class SetOpenCloseRequest
{
    [Display(Name = "Store is Open")]
    public bool IsOpen { get; set; }

    [Display(Name = "Pause New Orders")]
    public bool IsPaused { get; set; }
}
