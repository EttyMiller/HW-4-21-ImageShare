namespace HW_4_21_ImageSharePassword.Web.Models
{
    public class ViewImageViewModel
    {
        public int Id { get; set; }
        public bool Contains { get; set; }
        public string ImageLocation { get; set; }
        public int Views { get; set; }
        public bool PasswordIncorrect { get; set; }
    }
}
