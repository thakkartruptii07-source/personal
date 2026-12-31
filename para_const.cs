using System;
class program
{
    int id;
    char a;
    public program(int i, char j)
    {
        id = i;
        a = j;
    }
	public void display()
    {
        Console.WriteLine("id = " + id);
        Console.WriteLine("letter = " + a);
    }
    static void Main(string[] args)
    {
        program ps = new program(82, 't');
        ps.display();
    }
}