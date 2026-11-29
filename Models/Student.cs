namespace StudentManagement.Models;

public class Student 
{
    public int Id {get; set;}
    public string LastName {get; private set;}
    public string FirstName {get; private set;}
    public int Age {get; private set;}
    public string Email {get; private set;}
    public string DateOfBirth {get; private set;}
    public string Gender {get; private set;}

    public Student (
        int id,
        string firstName, 
        string lastName, 
        int age, 
        string email, 
        string dateOfBirth, 
        string gender 
    )

    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        DateOfBirth = dateOfBirth;
        Gender = gender;
    }

    public void UpdateEmail(string newEmail)
    {
        Email = newEmail;
    }
}