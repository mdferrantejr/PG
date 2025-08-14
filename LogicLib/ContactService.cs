using DataLib;
using LogicLib.ViewModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace LogicLib
{
    public class ContactService
    {
        private ContactRepo contactRepo { get; }
        public ContactService() { 
            contactRepo = new ContactRepo();
        }

        public ContactService(ContactRepo contactRepo) {
            this.contactRepo = contactRepo;
        }

        public IEnumerable<ContactViewModel> GetAllContacts()
        {
            return contactRepo.GetAll().Select(mapToVM).Where(i => i != null).ToList();
        }

        public bool CreateContact(ContactViewModel contactViewModel)
        {
            return contactRepo.Create(mapToDataModel(contactViewModel));
        }

        public void Delete(int id)
        {
            contactRepo.Delete(id);
        }

        public ContactViewModel GetById(int id)
        {
            return mapToVM(contactRepo.GetById(id));
        }

        public bool Update(int id, ContactViewModel model)
        {
            return contactRepo.Update(id, mapToDataModel(model));
        }

        private ContactViewModel mapToVM(ContactModel dataModel)
        {
            return JsonConvert.DeserializeObject<ContactViewModel>(JsonConvert.SerializeObject(dataModel));
        }

        private ContactModel mapToDataModel(ContactViewModel model)
        {
            return JsonConvert.DeserializeObject<ContactModel>(JsonConvert.SerializeObject(model));
        }
    }
}
