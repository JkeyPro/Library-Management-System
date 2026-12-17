using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface IPublisherRepository
    {
        List<Publisher> GetAll();
        Publisher GetById(int publisherId);
        List<Publisher> Search(string searchTerm);
        int Add(Publisher publisher);
        void Update(Publisher publisher);
        void Deactivate(int publisherId);
    }
}
