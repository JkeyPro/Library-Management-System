using System;
using System.Collections.Generic;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class PublisherService
    {
        private readonly IPublisherRepository repository;

        public PublisherService(IPublisherRepository repository)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            this.repository = repository;
        }

        public List<Publisher> GetAll() { AuthorizationGuard.Require("BOOK_VIEW"); return repository.GetAll(); }

        public List<Publisher> Search(string term)
        {
            AuthorizationGuard.Require("BOOK_VIEW");
            if (string.IsNullOrWhiteSpace(term)) return GetAll();
            return repository.Search(term.Trim());
        }

        public int Add(Publisher publisher)
        {
            AuthorizationGuard.Require("BOOK_CREATE");
            Validate(publisher);
            return repository.Add(publisher);
        }

        public void Update(Publisher publisher)
        {
            AuthorizationGuard.Require("BOOK_UPDATE");
            Validate(publisher);
            if (publisher.PublisherId <= 0) throw new ArgumentException("A valid publisher ID is required.");
            repository.Update(publisher);
        }

        public void Deactivate(int publisherId)
        {
            AuthorizationGuard.Require("BOOK_DELETE");
            if (publisherId <= 0) throw new ArgumentException("A valid publisher ID is required.");
            repository.Deactivate(publisherId);
        }

        private static void Validate(Publisher publisher)
        {
            if (publisher == null) throw new ArgumentNullException("publisher");
            if (string.IsNullOrWhiteSpace(publisher.PublisherName)) throw new ArgumentException("Publisher name is required.");
        }
    }
}
