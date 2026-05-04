using System.ComponentModel.DataAnnotations;

namespace Lab_rab3_RakhmatullinR.I.___23_01.Models
{

    public class Vegetable
    {
        [Required(ErrorMessage = "Поле Id обязательно для заполнения.")]
        [Range(1, int.MaxValue, ErrorMessage = "Id должен быть положительным числом.")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Поле Name обязательно для заполнения.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Название должно содержать от 2 до 100 символов.")]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        public Vegetable() { }

        public Vegetable(int id, string name)
        {
            Id   = id;
            Name = name;
        }

        public override string ToString() => $"[{Id}] {Name}";
    }
}
