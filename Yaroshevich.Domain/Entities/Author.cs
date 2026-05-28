using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Yaroshevich.Domain.Entities
{
    public class Author : Entity
    {

        public string FirstName { get; private set; }
        public string LastName { get; private set; }

        public string PublishingHouse { get; private set; }
        public string Country { get; private set; }

        private List<Book> _books = new List<Book>();

        public IReadOnlyList<Book> Books { get => _books.AsReadOnly(); }

        public string Name => $"{FirstName} {LastName}";
        private Author() { }
        public Author(string firstName, string lastName, string country, string publishingHouse)
        {
            FirstName = firstName;
            LastName = lastName;
            Country = country;
            PublishingHouse = publishingHouse;
        }


        public void Update(string firstName, string lastName, string publishingHouse, string country)
        {
            if (FirstName == null || LastName == null) return;
            FirstName = firstName;
            LastName = lastName;
            PublishingHouse = publishingHouse;
            Country = country;

        }

        public override bool Equals(object obj)
        {
            if (obj is Author other)
                return this.Id == other.Id;
            return false;
        }

        public override int GetHashCode() => Id.GetHashCode();
    }
}
