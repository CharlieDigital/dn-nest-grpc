using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using ProtoBuf;
using ProtoBuf.Grpc.Configuration;

namespace server.Services;

[ProtoContract]
public class Contact
{
    [ProtoMember(1)]
    public string Id { get; set; } = "";

    [ProtoMember(2)]
    public string Name { get; set; } = "";

    [ProtoMember(3)]
    public string Email { get; set; } = "";

    [ProtoMember(4)]
    public string PhoneNumber { get; set; } = "";

    [JsonIgnore]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public List<Address> Addresses { get; set; } = [];
}

[ProtoContract]
public class Address
{
    [ProtoMember(1)]
    public string Street { get; set; } = "";
}

public class ContactDb
{
    public string Id { get; set; } = "";

    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public string Phone { get; set; } = "";
}

[ProtoContract]
public class ContactDto
{
    public string Id { get; set; } = "";

    public string Name { get; set; } = "";
}

[ProtoContract]
public class ContactIdRequest
{
    [ProtoMember(1)]
    public string Id { get; set; } = "";
}

/// <summary>
/// Does it take comments?
/// </summary>
[Service]
public interface IContactsService
{
    Task<ContactDto> GetContactAsync(ContactIdRequest id);
    Task<IEnumerable<Contact>> GetAllContactsAsync();
    Task AddContactAsync(Contact contact);
    Task UpdateContactAsync(Contact contact);
    Task DeleteContactAsync(ContactIdRequest id);
}

public class ContactService : IContactsService
{
    public async Task AddContactAsync(Contact contact)
    {
        Console.WriteLine($"Added contact: {contact.Name} ({contact.Email})");
        await Task.CompletedTask;
    }

    public async Task DeleteContactAsync(ContactIdRequest id)
    {
        Console.WriteLine($"Deleted contact with ID: {id.Id}");
        await Task.CompletedTask;
    }

    public async Task<IEnumerable<Contact>> GetAllContactsAsync()
    {
        return await Task.FromResult(new List<Contact>());
    }

    public async Task<ContactDto> GetContactAsync(ContactIdRequest id)
    {
        return await Task.FromResult(new ContactDto());
    }

    public async Task UpdateContactAsync(Contact contact)
    {
        Console.WriteLine($"Updated contact: {contact.Name} ({contact.Email})");
        await Task.CompletedTask;
    }
}
