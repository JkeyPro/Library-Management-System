using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class PublisherService
    {
        public List<Publisher> GetAll() { return TemporaryLibraryData.Publishers.ToList(); }

        public List<Publisher> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term)) return GetAll();
            term = term.Trim().ToLower();
            return GetAll().Where(x => (x.PublisherName ?? string.Empty).ToLower().Contains(term) ||
                                       (x.Email ?? string.Empty).ToLower().Contains(term) ||
                                       (x.Phone ?? string.Empty).ToLower().Contains(term)).ToList();
        }

        public void Add(Publisher publisher)
        {
            Validate(publisher);
            if (TemporaryLibraryData.Publishers.Any(x => x.PublisherName.Equals(publisher.PublisherName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("This publisher already exists.");
            TemporaryLibraryData.Publishers.Add(publisher);
        }

        public void Update(Publisher publisher)
        {
            Validate(publisher);
            Publisher existing = TemporaryLibraryData.Publishers.FirstOrDefault(x => x.PublisherId == publisher.PublisherId);
            if (existing == null) throw new InvalidOperationException("The publisher could not be found.");
            existing.PublisherName = publisher.PublisherName; existing.ContactPerson = publisher.ContactPerson;
            existing.Email = publisher.Email; existing.Phone = publisher.Phone;
            existing.Address = publisher.Address; existing.Website = publisher.Website;
        }

        public void Delete(int publisherId)
        {
            Publisher existing = TemporaryLibraryData.Publishers.FirstOrDefault(x => x.PublisherId == publisherId);
            if (existing == null) throw new InvalidOperationException("The publisher could not be found.");
            TemporaryLibraryData.Publishers.Remove(existing);
        }

        private static void Validate(Publisher publisher)
        {
            if (publisher == null) throw new ArgumentNullException("publisher");
            if (string.IsNullOrWhiteSpace(publisher.PublisherName)) throw new ArgumentException("Publisher name is required.");
        }
    }
}
