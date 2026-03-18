using System.ComponentModel.DataAnnotations;
using LeaveRequestSystem.Web.Models;

namespace LeaveRequestSystem.Web.ViewModels;

public class ApplyLeaveViewModel
{
    [Required(ErrorMessage = "Start date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateOnly? StartDate { get; set; }

    [Required(ErrorMessage = "End date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "End Date")]
    public DateOnly? EndDate { get; set; }

    [Required(ErrorMessage = "Leave type is required.")]
    [Display(Name = "Leave Type")]
    public LeaveType? LeaveType { get; set; }

    [Required(ErrorMessage = "Reason is required.")]
    [MaxLength(500, ErrorMessage = "Reason must not exceed 500 characters.")]
    public string Reason { get; set; } = string.Empty;
}
