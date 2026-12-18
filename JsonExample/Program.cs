using JsonExample;


Service service = new Service();
List<User> users = await service.GetUsersAsync() ?? new List<User>();

foreach (var user in users)
{
    Console.WriteLine($"{user.id}: {user.name}");
}