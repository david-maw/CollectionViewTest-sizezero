using CommunityToolkit.Mvvm.ComponentModel;

namespace CollectionViewTest;

public partial class MainViewModel : ObservableObject
{
    #region Sample Data
    private static readonly List<Person> people = [
    new ("First","Person"),
        new ("Bob","Smith"),
        new ("Jim","Brown"),
        new ("Fred","Robinson"),
        new ("Famous","Person"),
        new ("Duplicate","Person1"),
        new ("Duplicate","Person2"),
        new ("Duplicate","Person3"),
        new ("Duplicate","Person4"),
        new ("Duplicate","Person5"),
        new ("Duplicate","Person6"),
        new ("Duplicate","Person7"),
        new ("Duplicate","Person8"),
        new ("Duplicate","Person9"),
        new ("Last","Person"),
    ];
    public List<Person> People => people;
    #endregion
    #region Scrolling
    [ObservableProperty]
    public partial bool IsSwipeUpAllowed { get; set; }

    [ObservableProperty]
    public partial int LastVisibleItemIndex { get; set; }

    partial void OnLastVisibleItemIndexChanged(int value) => IsSwipeUpAllowed = value > 0 && value < People.Count - 1;
    #endregion
}
public class Person(string firstName, string lastName)
{
    public string FirstName => firstName;
    public string LastName => lastName;
}
