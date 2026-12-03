using System;

namespace Rizzort.Models
{
    // A person who can sign in to the system.
    public class User
    {
        private readonly int id;
        private readonly string username;
        private readonly string fullName;
        private readonly string role;

        public User(int id, string username, string fullName, string role)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("A username is required.", nameof(username));

            this.id = id;
            this.username = username;
            this.fullName = string.IsNullOrWhiteSpace(fullName) ? username : fullName;
            this.role = string.IsNullOrWhiteSpace(role) ? "Staff" : role;
        }

        public int Id { get { return id; } }
        public string Username { get { return username; } }
        public string FullName { get { return fullName; } }
        public string Role { get { return role; } }

        // "Juan Dela Cruz" -> "JD"
        public string Initials
        {
            get
            {
                string[] parts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0) return "?";
                if (parts.Length == 1) return parts[0].Substring(0, 1).ToUpperInvariant();
                return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpperInvariant();
            }
        }
    }
}
