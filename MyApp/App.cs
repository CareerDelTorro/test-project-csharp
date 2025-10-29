namespace MyApp;

/*
Imagine you are part of the team that maintains the Atlassian employee directory.
At Atlassian, every employee is part of a group. Multiple groups can exist and 
each group can have one or more groups associated with it.
You are tasked with designing a system that will find the closest 
common parent group given a target set of employees in the organisation, eg

Input Target employees (String) - Lisa, Marley 
Output: FE

Input Target employees (String) - Alice, Marley 
Output: Engg 

Input Target employees (String) - Mona, Lisa, Bob
Output: Company
*/

public class App
{
    static void Main(string[] args)
    {
        int result = AddNumbers(5, 12);
        Console.WriteLine(result);
    }

    static public int AddNumbers(int a, int b)
    {
        return a + b;
    }


}

public class Hierarchy
{
    public Dictionary<string, Employee> Employees = [];
    public Dept company;
    public Dept hr;
    public Dept eng;
    public Dept be;
    public Dept fe;

    public Hierarchy()
    {
        Dept company = new Dept { Name = "COMPANY" };
        Dept hr = new Dept { Name = "HR", ParentDept = company };
        Dept eng = new Dept { Name = "ENGG", ParentDept = company };
        Dept be = new Dept { Name = "BE", ParentDept = eng };
        Dept fe = new Dept { Name = "FE", ParentDept = eng };

        Employees.Add("Alice", new Employee { Name = "Alice", Dept = be });
        Employees.Add("Lisa", new Employee { Name = "Lisa", Dept = fe });

        // foreach (Tuple<string, List<string>> employee in employees)
        // {

        // }
    }

    public string CalculateCommonParent(List<string> employees)
    {
        Dictionary<string, List<Dept>> employeeDepts = [];

        List<Dept> longestList = [];
        foreach (string employee in employees)
        {
            Dept currentDept = Employees[employee].Dept;
            employeeDepts.Add(employee, new List<Dept>());
            while (currentDept.ParentDept != null)
            {
                employeeDepts[employee].Add(currentDept);
                currentDept = currentDept.ParentDept;
            }
            if (employeeDepts[employee].Count > longestList.Count)
            {
                longestList = employeeDepts[employee];
            }
        }

        for (int i = longestList.Count - 1; i >= 0; i--)
        {
            List<List<Dept>> employeesLists = employeeDepts.Values()
            // for loop across all other lists to find the first common dept
        }

        return "";
    }

}

public class Employee
{
    public string Name;
    public Dept Dept;
}

public class Dept
{
    public string Name;
    public Dept? ParentDept;
}
