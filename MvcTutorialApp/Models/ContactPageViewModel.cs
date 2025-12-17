namespace MvcTutorialApp.Models
{
    public class ContactPageViewModel
    {

        // Model formularza
        public ContactViewModel Form { get; set; } = new ContactViewModel();

        //Lista kontaktów
        public List<ContactViewModel> Contacts { get; set; } = new List<ContactViewModel>();

    }
}
