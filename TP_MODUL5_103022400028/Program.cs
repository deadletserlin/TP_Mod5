class HaloGeneric
{
    public void SapaUser<T>(T user)
    {
        Console.WriteLine("Halo user" + user);
    }
}

class program
{
    static void Main(string[] args)
    {
        HaloGeneric haloGeneric = new HaloGeneric();
        haloGeneric.SapaUser<string>("Nadhifah");
    }
}