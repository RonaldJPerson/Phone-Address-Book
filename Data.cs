using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace Assignment_4._2
{
    internal static class Data
    {
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PhoneAddressBook",
            "contacts.xml");

        public static List<Person> Contacts { get; private set; }

        static Data()
        {
            Contacts = new List<Person>();
        }

        public static string Load()
        {
            if (!File.Exists(FilePath))
            {
                return null;
            }

            try
            {
                using (FileStream stream = File.OpenRead(FilePath))
                {
                    List<Person> savedContacts = (List<Person>)new XmlSerializer(typeof(List<Person>)).Deserialize(stream);
                    if (savedContacts == null ||
                        savedContacts.Any(contact => contact == null || contact.Id == Guid.Empty) ||
                        savedContacts.Select(contact => contact.Id).Distinct().Count() != savedContacts.Count)
                    {
                        throw new InvalidDataException("The saved contacts are invalid.");
                    }

                    Contacts = savedContacts;
                }

                return null;
            }
            catch (Exception exception) when (
                exception is IOException ||
                exception is UnauthorizedAccessException ||
                exception is InvalidOperationException ||
                exception is InvalidDataException)
            {
                Contacts = new List<Person>();
                return "Saved contacts could not be read. The address book will start empty. Details: " + exception.Message;
            }
        }

        public static void Add(Person contact)
        {
            if (contact == null || contact.Id == Guid.Empty)
            {
                throw new ArgumentException("A contact with a valid identifier is required.", "contact");
            }

            if (Contacts.Any(existingContact => existingContact.Id == contact.Id))
            {
                throw new InvalidOperationException("A contact with this identifier already exists.");
            }

            Contacts.Add(contact);
            try
            {
                Save();
            }
            catch
            {
                Contacts.Remove(contact);
                throw;
            }
        }

        public static void Remove(Person contact)
        {
            int index = Contacts.IndexOf(contact);
            if (index < 0)
            {
                return;
            }

            Contacts.RemoveAt(index);
            try
            {
                Save();
            }
            catch
            {
                Contacts.Insert(index, contact);
                throw;
            }
        }

        public static List<Person> Search(string query)
        {
            return Contacts.Where(contact =>
                Contains(contact.Fname, query) ||
                Contains(contact.LName, query) ||
                Contains(contact.MobilePhone, query) ||
                Contains(contact.WorkPhone, query) ||
                Contains(contact.Address, query)).ToList();
        }

        private static bool Contains(string value, string query)
        {
            return !string.IsNullOrEmpty(value) &&
                value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static void Save()
        {
            string directory = Path.GetDirectoryName(FilePath);
            Directory.CreateDirectory(directory);

            string temporaryPath = FilePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (FileStream stream = File.Create(temporaryPath))
                {
                    new XmlSerializer(typeof(List<Person>)).Serialize(stream, Contacts);
                }

                if (File.Exists(FilePath))
                {
                    File.Replace(temporaryPath, FilePath, null);
                }
                else
                {
                    File.Move(temporaryPath, FilePath);
                }
            }
            finally
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
        }
    }
}
