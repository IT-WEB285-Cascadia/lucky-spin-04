using System.ComponentModel.DataAnnotations;

namespace LuckySpin.Models
{
    public class Player
    {
        [Required(ErrorMessage = "Please enter your first name.")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Please choose a luck number.")]
        public int? Luck { get; set; }
    }
}
