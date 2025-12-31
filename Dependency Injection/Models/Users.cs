namespace Dependency_Injection.Models;

public class Users
{
    //UserList stores an object with both an Id and a Name
    public List<UserItem> UserList { get; set; } = new List<UserItem>();
    private int _nextId = 1;

    //checks if user exists or empty field, if yes return false. if not save it.
    public void Add(string name)
    {
        if (!string.IsNullOrEmpty(name))
        {
            UserList.Add(new UserItem()
            {
                Id = _nextId++,
                Name = name
            });
        }
    }

    public void Remove(int id)
    { 
        var item = UserList.FirstOrDefault(u => u.Id == id);
        if (item != null)
        {
            UserList.Remove(item);
        }
    }
}