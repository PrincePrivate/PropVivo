class Dragon : Character, IFLYABLE
{
    public Dragon(string name) : base(name) { }

    public override void Attack() =>
        Console.WriteLine($"{Name} breathes fire!");

    public void Fly() =>
        Console.WriteLine($"{Name} soars into the sky!");
}
