using System.ComponentModel.DataAnnotations;

namespace tl2_tp8_2025_jm07_web.ViewModels;

public class LoginViewModel
{
    [Required]
    public string ?Username { get; set; }

    [Required, DataType(DataType.Password)]
    public string ?Password { get; set; }

    public string ?ErrorMessage { get; set; }
    
    public bool ?IsAuthenticated { get; set; } 
}